#!/usr/bin/env python3
"""Decrypt Dotfuscator string literals in the decompiled vendor assemblies.

Every obfuscated assembly in this tree carries a static string decoder with the
same shape:

    static string b(string s, int key) {
        char[] a = s.ToCharArray();
        int n = <SEED> + key;
        for (int i = 0; i < a.Length; i++) {
            byte lo = (byte)((a[i] & 0xff) ^ n++);
            byte hi = (byte)((a[i] >> 8)  ^ n++);
            a[i] = (char)((lo << 8) | hi);
        }
        return string.Intern(new string(a));
    }

The seeds differ per assembly.  The call sites in the decompiled C# are
class-qualified, so each call can be resolved to its owning decoder without
guessing:

    Selections.b(...)           -> 1037016161  (3D Print Software S528.exe)
    IniFile.b(...)              ->  232796093  (ParaMeter.dll)
    Vector3FloatEx.b(...)       -> 1902820814  (MatterLib.dll)
    Individual.b(...)           ->  465059797  (NestingLibPort.dll)
    TextReaderExtensions.c(...) ->  786560533  (DXFLib.dll)

Outputs:
  symbols/decrypted-strings.csv   file, line, decoder, key, cipher, plaintext
  symbols/decrypted-strings.txt   grouped plaintext -> owning assemblies
  symbols/decryption-report.txt   per-decoder hit counts and skipped rows
"""
import bisect
import csv
import re
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "symbols"

DECODERS = {
    ("Selections", "b"): (1037016161, "3D Print Software S528.exe"),
    ("IniFile", "b"): (232796093, "ParaMeter.dll"),
    ("Vector3FloatEx", "b"): (1902820814, "MatterLib.dll"),
    ("Individual", "b"): (465059797, "NestingLibPort.dll"),
    ("TextReaderExtensions", "c"): (786560533, "DXFLib.dll"),
}

LITERAL_RE = re.compile(
    r"(?P<owner>[A-Za-z_][A-Za-z0-9_.]*)\.(?P<method>[A-Za-z_][A-Za-z0-9_]*)\("
    r'\s*"((?:[^"\\]|\\.)*)"\s*,\s*([A-Za-z_][A-Za-z0-9_]*|\d+)\s*\)'
)
ASSIGN_RE = re.compile(r"\bint\s+(\w+)\s*=\s*(-?\d+)\s*;")

ESCAPES = {
    "0": "\0", "a": "\a", "b": "\b", "f": "\f", "n": "\n",
    "r": "\r", "t": "\t", "v": "\v", "\\": "\\", '"': '"', "'": "'",
}


def decode_csharp(body: str) -> str:
    out, i = [], 0
    while i < len(body):
        ch = body[i]
        if ch != "\\":
            out.append(ch)
            i += 1
            continue
        i += 1
        if i >= len(body):
            break
        esc = body[i]
        if esc in ESCAPES:
            out.append(ESCAPES[esc])
            i += 1
        elif esc == "u":
            out.append(chr(int(body[i + 1:i + 5], 16)))
            i += 5
        elif esc == "U":
            out.append(chr(int(body[i + 1:i + 9], 16)))
            i += 9
        elif esc == "x":
            j = i + 1
            while j < len(body) and j < i + 5 and body[j] in "0123456789abcdefABCDEF":
                j += 1
            out.append(chr(int(body[i + 1:j], 16)))
            i = j
        else:
            out.append(esc)
            i += 1
    return "".join(out)


def decrypt(cipher: str, seed0: int, key: int) -> str:
    seed = (seed0 + key) & 0xFFFFFFFF
    out = []
    for ch in cipher:
        value = ord(ch)
        low = (value & 0xFF) ^ (seed & 0xFF)
        seed = (seed + 1) & 0xFFFFFFFF
        high = ((value >> 8) & 0xFF) ^ (seed & 0xFF)
        seed = (seed + 1) & 0xFFFFFFFF
        out.append(chr((low << 8) | high))
    return "".join(out)


def printable_ratio(text: str) -> float:
    if not text:
        return 0.0
    good = 0
    for ch in text:
        code = ord(ch)
        if 0x20 <= code <= 0x7E or 0x4E00 <= code <= 0x9FFF or code in (0x3001, 0x3002):
            good += 1
        elif code in (0x09, 0x0A, 0x0D):
            good += 0.5
    return good / len(text)


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    rows, per_decoder, skipped = [], Counter(), []

    for path in sorted((ROOT / "decompiled").rglob("*.cs")):
        text = path.read_text(encoding="utf-8", errors="replace")
        relative = path.relative_to(ROOT).as_posix()
        line_starts = [0]
        for i, ch in enumerate(text):
            if ch == "\n":
                line_starts.append(i + 1)

        for match in LITERAL_RE.finditer(text):
            decoder = (match.group("owner"), match.group("method"))
            if decoder not in DECODERS:
                continue
            seed0, assembly = DECODERS[decoder]
            cipher = decode_csharp(match.group(3))
            key_token = match.group(4)
            if key_token.isdigit():
                key = int(key_token)
            else:
                assignments = [a for a in ASSIGN_RE.finditer(text, 0, match.start()) if a.group(1) == key_token]
                if not assignments:
                    skipped.append((relative, match.group(0)[:120], "unresolved key"))
                    continue
                key = int(assignments[-1].group(2))
            cipher_for_csv = "".join(
                f"\\u{ord(ch):04x}" if 0xD800 <= ord(ch) <= 0xDFFF else ch for ch in cipher
            )
            if len(cipher) < 2:
                continue
            plain = decrypt(cipher, seed0, key)
            if any(0xD800 <= ord(ch) <= 0xDFFF or ord(ch) == 0 for ch in plain):
                skipped.append((relative, match.group(0)[:120], "surrogate/NUL"))
                continue
            if printable_ratio(plain) < 0.80:
                skipped.append((relative, match.group(0)[:120], f"low printability {printable_ratio(plain):.2f}"))
                continue
            rows.append(
                {
                    "file": relative,
                    "line": bisect.bisect_right(line_starts, match.start()),
                    "decoder": f"{decoder[0]}.{decoder[1]}",
                    "owning_assembly": assembly,
                    "seed": seed0,
                    "key": key,
                    "cipher": cipher_for_csv,
                    "plaintext": plain,
                }
            )
            per_decoder[(decoder, assembly)] += 1

    seen, unique = set(), []
    for row in rows:
        marker = (row["file"], row["line"], row["plaintext"])
        if marker in seen:
            continue
        seen.add(marker)
        unique.append(row)

    with (OUT / "decrypted-strings.csv").open("w", newline="", encoding="utf-8") as fh:
        writer = csv.DictWriter(fh, fieldnames=list(unique[0]))
        writer.writeheader()
        writer.writerows(unique)

    grouped = {}
    for row in unique:
        grouped.setdefault(row["plaintext"], set()).add(row["owning_assembly"])
    with (OUT / "decrypted-strings.txt").open("w", encoding="utf-8") as fh:
        for plain in sorted(grouped):
            fh.write(f"{plain}\t{','.join(sorted(grouped[plain]))}\n")

    with (OUT / "decryption-report.txt").open("w", encoding="utf-8") as fh:
        fh.write("decoder\tseed\towning_assembly\thits\n")
        for (decoder, assembly), count in sorted(per_decoder.items()):
            fh.write(f"{decoder[0]}.{decoder[1]}\t{DECODERS[decoder][0]}\t{assembly}\t{count}\n")
        fh.write(f"\nskipped: {len(skipped)}\n")
        for rel, snippet, reason in skipped[:300]:
            fh.write(f"{reason}\t{rel}\t{snippet!r}\n")
    print(f"decrypted {len(unique)} literals from {len(per_decoder)} decoders; skipped {len(skipped)}")


if __name__ == "__main__":
    main()
