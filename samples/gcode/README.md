# samples/gcode/

Captured G-code output from the vendor app. These are **observations**,
not a canonical test corpus: the three files were produced with
different `printf3D_base` profiles (different idle/Z feed rates).

| File | Size | Notes |
|---|---:|---|
| `IM3TEST.gcode` | 4.4 MB | Large multi-colour job. |
| `KKFXTEST.gcode` | 3.3 MB | 3.3 MB. |
| `temp.gcode` | 573 KB | Simple rectangle test. |

All three share the same header/footer structure:

```gcode
;This G_Code provided by DongGuan ZhenCai Lmt
;G code start
M104 S220 T0
M109 S220 T0
...
;G code end
...
G0 X750 Y750 F...
;End of Gcode
```

`X750 Y750` reflects `printf3D_base.iMachineSel=1`; it is
profile-derived, not a universal constant.

The extrusion model is volume-based:

```
E_per_mm = bead_width^3 / (2.4010421189752496 * filament_diameter^3)
```

At 1.2 mm bead / 1.75 mm filament this is `0.1342857142857` E/mm, which
matches the captured moves.

See [`../docs/03-gcode-engine.md`](../docs/03-gcode-engine.md) for the
full header, footer, and derivation.

> Do not assume one sample is canonical. Varying one INI key and
> diffing the output is the reliable way to prove behaviour.
