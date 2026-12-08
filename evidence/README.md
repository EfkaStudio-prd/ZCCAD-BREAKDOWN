# evidence/

Raw evidence extracted from the vendor binaries.

| File | Contents |
|---|---|
| `pdb-source-files.txt` | 228 original source-file paths from the vendor PDBs. |
| `svgreader-strings.txt` | Printable strings from the custom `SVGReader.cp38-win_amd64.pyd` (1,667 lines). |

Per-file PE summaries, type lists, and the hash manifest live in
[`../inventory/`](../inventory/):

- [`../inventory/pe/`](../inventory/pe/) — PE summaries (native + managed).
- [`../inventory/type-lists/`](../inventory/type-lists/) — types per managed assembly.
- [`../inventory/hashes.sha256`](../inventory/hashes.sha256) — SHA-256 manifest.

## SVGSReader highlights

From `svgreader-strings.txt`:

```
http://zzzzzz.qicp.vip:6680/CuraStatus/2/indexSecurity.php
https://gitee.com/gggiiitt/ad_soft/raw/master/License.log
-----BEGIN RSA PUBLIC KEY-----
Win32_Processor / Win32_ComputerSystem / Win32_baseboard
Win32_DiskDrive / Win32_OperatingSystem
Software\Microsoft\Windows\CurrentVersion\AppHost
AuthorizeCertification
UploadMeachineInfo
Something error in certification.
can not connect web certification.
```

The RSA block is a **public** key; it is evidence, not a secret.

## PDB source list

`pdb-source-files.txt` confirms the project tree:

```
lcdb/database.cs
lcdb/entity/line.cs
lcdb/filer/xmlfiler.cs
outputg/outkf.cs
outputg/workdata.cs
nestinglibport/nest.cs
nestinglibport/util/nfputil.cs
clipper_library/clipper.cs
```

## Note

These files are generated/copied, not hand-written. See
[`../docs/07-cura-preview.md`](../docs/07-cura-preview.md),
[`../docs/08-build-provenance.md`](../docs/08-build-provenance.md), and
[`../docs/05-protection-and-licensing.md`](../docs/05-protection-and-licensing.md).
