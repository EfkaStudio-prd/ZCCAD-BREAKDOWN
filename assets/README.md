# assets/

Vendor UI assets and special-shape DXF/JPG sets.

## Contents

```
icons/            app icons and images (from S528/*.ico, *.jpg)
special_shape/    custom outline DXF/JPG pairs used by the
                  letterShell.iSideLineSel == 2 special-shape path
```

## `icons/`

| File | Source |
|---|---|
| `Main.ico`, `exe1.ico` | App/executable icons. |
| `logox1.jpg`, `StartP.jpg`, `Robin.jpg` | Splash/branding images. |

`Main.ico` is ~1.9 MB and is also embedded in the main WinForms
resources.

## `special_shape/`

The vendor ships numbered custom-outline pairs. Each set has a `.dxf`
(geometry) and `.jpg` (reference image), read by `OutKF.getSpecialShape`
/ `GetVectorDXF`:

```csharp
string text = strJpgDirectory + "\\" + mWorkD.cal.let.sCurFileName;
...
mWorkSpecial.pageVectorNOW = GetVectorDXF(text);
```

The point count is validated (`< 2` or `> 100` → "dxf point number
error").

### Encoding note

The folder was captured twice with different encodings, so the same
logical set appears as:

- `ÒìÐÍ±ß1.dxf` … (GBK bytes read as Latin-1), and
- `异型边1.dxf` … (UTF-8/GBK proper).

They are the same numbered files. The `special_shape` feature selects
one by index/name at runtime.

## Caveats

- Do not treat the JPGs as ground truth for the DXF geometry.
- The DXFs are vendor data, not necessarily valid for any other tool.
- These are proprietary assets; see [`../NOTICE`](../NOTICE).
