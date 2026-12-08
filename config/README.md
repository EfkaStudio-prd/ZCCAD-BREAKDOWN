# config/

Live configuration, decoded machine data, and vendor logs copied from
`S528/`. These are **observed values from one capture**, not vendor
defaults.

| File | Contents |
|---|---|
| `GcodePara.ini` | Process parameters: 14 sections, 230 keys. |
| `Serial.ini` | Machine parameters (`[MachineP]`, 33 fields). |
| `ParaData.dat` | Raw .NET `BinaryFormatter` `LitCAD.MachinePara`. |
| `ParaData.decoded.tsv` | Decoded `MachinePara` (tab-separated). |
| `ParaData.decoded.json` | Decoded `MachinePara` (JSON). |
| `LitCAD.exe.config` | .NET app config. |
| `LitCAD.exe.ssp` | Virbox Protector 3 project config. |
| `MatterLib.deps.json` | NuGet dependency manifest. |
| `vendor-log.txt` | `log.txt`: serial check + start/exit. |
| `log-runtime.txt` | `log` (2.9 MB runtime log). |
| `languages/EnglishL.txt` | English UI strings. |
| `languages/ChineL.txt` | Chinese UI strings. |
| `maps/Map.xml`, `Map.0.xml`, `Map.1.xml` | Dotfuscator rename maps (older build). |

## Key observed values

```ini
[MachineP]  (Serial.ini)
MachineSizeX=800
MachineSizeY=800
mLanguage=1

[printf3D_base]  (GcodePara.ini)
iSpeedWork=3000
iSpeedIdle=18000
iT0=220
iT1=220
iMachineSel=1        ; → park X750 Y750
dbDisIdle=1200

[gluePara]
dbStuffWidth=1.75    ; filament diameter
dbDisColorBack=85    ; prime/retract
iSpeedColorBack=1200
```

## Related

- Full key table: [`../inventory/ini-all-keys.csv`](../inventory/ini-all-keys.csv)
- Code mapping: [`../inventory/ini-schema.csv`](../inventory/ini-schema.csv)
- Formats: [`../docs/04-file-formats.md`](../docs/04-file-formats.md)
- Protection: [`../docs/05-protection-and-licensing.md`](../docs/05-protection-and-licensing.md)
