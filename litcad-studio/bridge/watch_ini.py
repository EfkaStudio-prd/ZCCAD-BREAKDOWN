#!/usr/bin/env python3
"""LitCAD Studio Bridge — jembatan live antara ZCCAD asli dan LitCAD Studio.

ZCCAD (LitCAD.exe, terproteksi Virbox + dongle) menulis parameternya ke
GcodePara.ini di folder S528 setiap kamu klik "get path" / Save.
Bridge ini membaca file itu dan menyajikannya sebagai JSON di
http://127.0.0.1:8766/api/params — Studio mem-poll tiap 0.8 detik dan
memperbarui slider + preview 3D-nya secara live.

Arah sebaliknya (opsional, dari Studio): POST /api/params dengan body
JSON {"sections": {...}} memperbarui kunci yang dikirim di file INI
(backup .bridge-backup dibuat sebelum penulisan pertama).

Hanya memakai standard library Python 3.  Encoding file diperlakukan
latin-1 (byte-preserving) agar nama file GBK di INI tidak rusak.

Pakai:  python watch_ini.py [--ini PATH] [--port 8766] [--readonly]
Default INI: folder S528/GcodePara.ini di Downloads (auto-detect).
"""
import argparse
import json
import os
import shutil
import sys
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

DEFAULT_CANDIDATES = [
    r"C:\Users\Pongo\Downloads\3D Print Software S528\3D Print Software S528\S528\GcodePara.ini",
    "/mnt/c/Users/Pongo/Downloads/3D Print Software S528/3D Print Software S528/S528/GcodePara.ini",
]

state = {"ini_path": None, "readonly": False, "lock": threading.Lock()}


def find_ini(explicit):
    if explicit:
        return explicit
    for cand in DEFAULT_CANDIDATES:
        if os.path.exists(cand):
            return cand
    return DEFAULT_CANDIDATES[0]


def read_bytes(path):
    with open(path, "rb") as f:
        return f.read()


def parse_ini_bytes(data):
    """Parse INI bytes (latin-1) -> ordered sections {name: {key: value}}."""
    text = data.decode("latin-1")
    sections = {}
    cur = None
    for raw in text.replace("\r\n", "\n").split("\n"):
        line = raw.strip()
        if not line or line.startswith(";") or line.startswith("#"):
            continue
        if line.startswith("[") and line.endswith("]"):
            cur = line[1:-1].strip()
            sections.setdefault(cur, {})
        elif "=" in line and cur is not None:
            k, v = line.split("=", 1)
            sections[cur][k.strip()] = v.strip()
    return sections


def update_ini_bytes(data, updates):
    """Merge updates {section: {key: value}} into INI text, preserving
    all other lines byte-for-byte (latin-1 round-trip)."""
    text = data.decode("latin-1")
    crlf = "\r\n" in text
    lines = text.replace("\r\n", "\n").split("\n")
    # index sections: name -> (header_line_idx, {lowerkey: line_idx})
    sec_header = {}
    sec_keys = {}
    cur = None
    for i, raw in enumerate(lines):
        s = raw.strip()
        if s.startswith("[") and s.endswith("]"):
            cur = s[1:-1].strip()
            sec_header[cur] = i
            sec_keys.setdefault(cur, {})
        elif "=" in s and cur is not None:
            k = s.split("=", 1)[0].strip()
            sec_keys[cur][k.lower()] = i
    for sec, kv in (updates or {}).items():
        if sec not in sec_header:
            if lines and lines[-1] != "":
                lines.append("")
            sec_header[sec] = len(lines)
            lines.append("[%s]" % sec)
            sec_keys[sec] = {}
        for k, v in kv.items():
            idx = sec_keys[sec].get(k.lower())
            if idx is not None:
                lines[idx] = "%s=%s" % (k, v)
            else:
                # insert at end of section (before next header)
                insert_at = len(lines)
                for j in range(sec_header[sec] + 1, len(lines)):
                    sj = lines[j].strip()
                    if sj.startswith("[") and sj.endswith("]"):
                        insert_at = j
                        break
                lines.insert(insert_at, "%s=%s" % (k, v))
                # refresh indexes after insert (simple approach)
                return update_ini_bytes(("\r\n" if crlf else "\n").join(lines).encode("latin-1"),
                                        {sec: {k2: v2 for k2, v2 in kv.items() if k2 != k}})
    out = ("\r\n" if crlf else "\n").join(lines)
    return out.encode("latin-1")


class Handler(BaseHTTPRequestHandler):
    def log_message(self, fmt, *args):
        pass  # quiet

    def _cors(self):
        self.send_header("Access-Control-Allow-Origin", "*")
        self.send_header("Access-Control-Allow-Methods", "GET, POST, OPTIONS")
        self.send_header("Access-Control-Allow-Headers", "Content-Type")

    def _send_json(self, code, obj):
        body = json.dumps(obj, ensure_ascii=False).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self._cors()
        self.end_headers()
        self.wfile.write(body)

    def do_OPTIONS(self):
        self.send_response(204)
        self._cors()
        self.send_header("Content-Length", "0")
        self.end_headers()

    def do_GET(self):
        ini = state["ini_path"]
        if self.path.startswith("/api/health"):
            self._send_json(200, {"ok": True, "ini_path": ini,
                                  "exists": os.path.exists(ini),
                                  "readonly": state["readonly"]})
            return
        if self.path.startswith("/api/params"):
            if not os.path.exists(ini):
                self._send_json(404, {"ok": False, "error": "INI tidak ditemukan: " + str(ini)})
                return
            try:
                data = read_bytes(ini)
                st = os.stat(ini)
                self._send_json(200, {"ok": True, "ini_path": ini,
                                      "mtime": st.st_mtime, "size": st.st_size,
                                      "sections": parse_ini_bytes(data)})
            except Exception as e:  # noqa: BLE001
                self._send_json(500, {"ok": False, "error": str(e)})
            return
        self._send_json(404, {"ok": False, "error": "endpoint tidak dikenal"})

    def do_POST(self):
        if not self.path.startswith("/api/params"):
            self._send_json(404, {"ok": False, "error": "endpoint tidak dikenal"})
            return
        if state["readonly"]:
            self._send_json(403, {"ok": False, "error": "bridge readonly"})
            return
        ini = state["ini_path"]
        try:
            length = int(self.headers.get("Content-Length") or 0)
            payload = json.loads(self.rfile.read(length).decode("utf-8") or "{}")
            updates = payload.get("sections") or {}
            if not os.path.exists(ini):
                self._send_json(404, {"ok": False, "error": "INI tidak ditemukan"})
                return
            with state["lock"]:
                backup = ini + ".bridge-backup"
                if not os.path.exists(backup):
                    shutil.copyfile(ini, backup)
                data = read_bytes(ini)
                new_data = update_ini_bytes(data, updates)
                with open(ini, "wb") as f:
                    f.write(new_data)
                st = os.stat(ini)
            self._send_json(200, {"ok": True, "mtime": st.st_mtime,
                                  "sections": parse_ini_bytes(new_data)})
        except Exception as e:  # noqa: BLE001
            self._send_json(500, {"ok": False, "error": str(e)})


def main():
    ap = argparse.ArgumentParser(description="LitCAD Studio Bridge (ZCCAD INI live sync)")
    ap.add_argument("--ini", default=None, help="path GcodePara.ini (auto-detect default)")
    ap.add_argument("--port", type=int, default=8766)
    ap.add_argument("--host", default="127.0.0.1")
    ap.add_argument("--readonly", action="store_true", help="tolak POST (hanya baca)")
    args = ap.parse_args()
    ini = find_ini(args.ini)
    state["ini_path"] = ini
    state["readonly"] = args.readonly
    print("=" * 60)
    print("LitCAD Studio Bridge")
    print("INI  :", ini)
    print("Ada  :", os.path.exists(ini))
    print("Mode :", "READONLY" if args.readonly else "baca + tulis (POST)")
    print("URL  : http://%s:%d/api/params" % (args.host, args.port))
    print("Studio: buka litcad-studio/index.html lalu klik 'Sync ZCCAD'.")
    print("Ubah angka di ZCCAD lalu klik get path/Save di sana —")
    print("preview Studio mengikuti dalam ~1 detik. Ctrl+C untuk berhenti.")
    print("=" * 60)
    sys.stdout.flush()
    server = ThreadingHTTPServer((args.host, args.port), Handler)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        print("\nBridge berhenti.")
        time.sleep(0.1)


if __name__ == "__main__":
    main()
