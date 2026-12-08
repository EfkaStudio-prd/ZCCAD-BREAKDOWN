# 05 — Protection and licensing

This document describes **what protection exists and how it is built**.
It deliberately does **not** provide bypasses, keygens, or patch
instructions. No licence mechanism was bypassed during this work. The
vendor `log.txt` records an ordinary failed serial check on the capture
machine; the app still shows a start/exit sequence (see §5).

## 1. Layers

The main app is protected by three independent layers:

| Layer | Component | Effect |
|---|---|---|
| .NET obfuscation | PreEmptive Dotfuscator (runtime in `341060266.cs`) | Renames types/methods to numeric/Unicode names, encrypts string literals, injects control-flow junk. |
| Native shell / licence | **Virbox Protector 3 (LM) Standard** | Wraps `protected\LitCAD.exe`, licence/cloud login, anti-debug options. |
| Dongle runtime | **Thales/SafeNet SuperDog** (`dog*.dll`, `dogdnert*.dll`) | Optional hardware dongle + .NET envelope runtime. |

The Cura preview has a **separate** remote licence/identity mechanism
(§6).

## 2. Dotfuscator

### 2.1 Runtime

`decompiled/3D Print Software S528/341060266.cs` is the injected
Dotfuscator runtime. It contains:

- the string-decryption helpers (`Selections.b`, `IniFile.b`,
  `Vector3FloatEx.b`, `TextReaderExtensions.c`, `Individual.b`);
- control-flow state machines used throughout the assembly;
- `haspdnert_dispatch_ctx` P/Invokes into `dogdnert[_x64].dll`;
- `_52341825` / `_52341826` init/cleanup called from the entry point.

`-.protect` is a 5,506-byte `ProtectDataV...` blob consumed by the
Dotfuscator runtime. `protected/` in the decompiled tree is empty; the
real Virbox-wrapped executable is produced by the vendor's build.

### 2.2 String encryption

Most user-visible strings are not plaintext. They are decoded by a
per-assembly routine. The algorithm and seeds were fully recovered:

```
seed = seed0 + key
for each output char:
    low  = cipher[i]   ^ seed; seed += 1
    high = cipher[i+1] ^ seed; seed += 1
    char = (low << 8) | high
```

Five seeds, one per assembly:

| Assembly | Seed | Literals recovered |
|---|---|---:|
| `Selections.b` | (see report) | 757 |
| `IniFile.b` | (see report) | 656 |
| `Vector3FloatEx.b` | (see report) | 116 |
| `Individual.b` | (see report) | 83 |
| `TextReaderExtensions.c` | (see report) | 7 |

**1,612 literals** recovered; 13 skipped (non-UTF8/edge cases).
Full output and seeds:

- [`../symbols/decrypted-strings.csv`](../symbols/decrypted-strings.csv)
- [`../symbols/decrypted-strings.txt`](../symbols/decrypted-strings.txt)
- [`../symbols/decryption-report.txt`](../symbols/decryption-report.txt)

Algorithm details and the reconstruction method are in
[`06-symbol-recovery.md`](06-symbol-recovery.md).

### 2.3 Rename maps

`Map.xml`, `Map.0.xml`, `Map.1.xml` are Dotfuscator rename maps. They
use **Unicode identifiers** (e.g. `ᜀ`, `ᜁ`) from an **older build** and
do not match the shipped numeric names (`341060266`, `ᜀ` in this build
is a different namespace). They remain a useful cross-reference but are
**not** a direct rename map for this binary. See
[`../symbols/symbols-merged.csv`](../symbols/symbols-merged.csv).

## 3. Virbox Protector

`LitCAD.exe.ssp` is the Virbox Protector project config. Captured fields:

| Field | Value |
|---|---|
| Tool | `Virbox Protector 3 (LM) Standard` |
| Version | `3.1.0.18367` |
| Developer id | `08000000000022B4` |
| SenseShield SDK path | `C:\Program Files (x86)\senseshield\sdk` |
| Protected file | `protected\LitCAD.exe` |
| License mode | `1` |
| License id | `123456` |
| Serial | `533152484307e30a1e0002010030000c` |
| JIT encrypt | `1` |
| Anti-debugging | `0` |
| Debug / outside | `0` / `0` |

The `.ssp` also contains the localised Virbox login/error messages
(cloud login at `auth.senseyun.com`). This is configuration evidence:
the serial and license id are **build metadata**, not a working licence
on this machine.

The shipped `3D Print Software S528.exe` (assembly `LitCAD 1.0.0.0`)
is the **unprotected managed assembly** used for decompilation. The
vendor's release path runs it through Virbox to produce
`protected\LitCAD.exe`; that wrapped file is **not** in the captured
folder.

## 4. SuperDog

Native runtime:

| File | Arch | Version | Role |
|---|---|---|---|
| `dog_windows_3155242.dll` | x86 | 2.52.1.128338 | SuperDog API |
| `dog_windows_x64_3155242.dll` | x64 | 2.52.1.128338 | SuperDog API |
| `dogdnert.dll` | x86 | 4.10 | .NET envelope runtime |
| `dogdnert_x64.dll` | x64 | 4.10 | .NET envelope runtime |

The managed wrapper is `haspdnert_dispatch_ctx` inside
`341060266.cs`. This is the standard Thales/SafeNet .NET envelope: it
loads the dongle runtime, checks a feature/licence context, and exposes
a dispatch pointer to the protected code.

No dongle was present during capture, and no dongle emulation was
attempted. The SuperDog binaries are documented only by version/hash in
[`09-native-binaries.md`](09-native-binaries.md).

## 5. Vendor runtime log

`config/vendor-log.txt` (from the vendor `log.txt`):

```
2024-06-17 14:07:59: 开始验证序列号          (start serial verification)
2024-06-17 14:08:01: 本地序列号不存在        (local serial does not exist)
2024-06-17 14:08:01: 即将销毁verif           (destroying verif)
2024-06-17 14:08:01: 程序启动                (program start)
2024-06-17 14:08:16: 用户关闭窗口            (user closed window)
2024-06-17 14:08:16: 即将退出                (exiting)
```

Interpretation: a serial/feature check ran, found no local serial, and
the app continued to the main window. This is consistent with a
partially licensed / trial / dongle-optional build, but the exact gating
logic is inside the Virbox-wrapped executable, which is **not** in the
capture. We cannot prove whether output generation is limited without
the wrapped binary and a dongle.

## 6. Cura preview licensing

The preview app has no Virbox/SuperDog. Its custom gate lives in
`SVGReader.cp38-win_amd64.pyd` (Cython-compiled):

- class `AuthorizeCertification` — remote licence check;
- class `UploadMeachineInfo` — uploads machine identity;
- endpoint `http://zzzzzz.qicp.vip:6680/CuraStatus/2/indexSecurity.php`;
- fallback/update log
  `https://gitee.com/gggiiitt/ad_soft/raw/master/License.log`;
- embedded **RSA public key**;
- registry reads: `Win32_Processor`, `Win32_ComputerSystem`,
  `Win32_baseboard`, `Win32_DiskDrive`, `Win32_OperatingSystem`,
  `Software\Microsoft\Windows\CurrentVersion\AppHost`;
- error strings `Something error in certification.`,
  `can not connect web certification.`.

`CuraApplication.py` additionally enforces that the **parent process**
version-info `Comments` contains `ThumbPrint`, otherwise it exits. This
ties the preview to the main app's launcher. There is also test-mode
kill logic (2706 s, expiry `2022-08-30 23:41:20`).

The embedded RSA **public** key is not a secret. It is reproduced as
evidence of the vendor's signature scheme.

Full detail: [`07-cura-preview.md`](07-cura-preview.md).

## 7. What is / is not proven

| Claim | Status |
|---|---|
| Dotfuscator string encryption algorithm and seeds | **Proven** (decoder reproduces UI strings). |
| Virbox Protector 3 config and serial | **Read from `.ssp`** (config, not a working licence). |
| SuperDog runtime is present and P/Invoked | **Proven** from imports. |
| Exact licence gate in the shipped release | **Unproven** (wrapped EXE absent). |
| Output is unlimited without a licence | **Unproven**. |
| Cura remote check is functional | **Static evidence only** (endpoint may be dead). |

## 8. Ethics / scope

This repository documents protection for **interoperability and
security review**. It is not a cracking guide. If you need to run the
vendor software, obtain a valid licence/dongle from the vendor. If you
need to read its data formats, use the format documentation and the
decompiled code here to write independent parsers.
