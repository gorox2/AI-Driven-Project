# Static equipment pipeline check

Run from the repository root in PowerShell with the existing Blender 5.2 installation connected. Set `BLENDER_EXE` in the current shell to the full executable path if Blender is absent from PATH. The scripts use Blender's bundled Python and no third-party dependencies.

```powershell
$blender = if ($env:BLENDER_EXE) { $env:BLENDER_EXE } else { (Get-Command blender -ErrorAction Stop).Source }
$out = Join-Path ([IO.Path]::GetTempPath()) ("ha04-" + [guid]::NewGuid())
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/validate_pipeline.py -- $out
if ($LASTEXITCODE -ne 0) { throw "Validation failed. Review Blender output and $out" }
Get-Content (Join-Path $out report.json) -Raw
```

Use a dedicated background process with no input file. The script resets its scene twice. Use a new folder outside the checkout for each run. Existing folders and in-repository destinations are rejected. Keep the temporary output separate from [archived sources](../../ArtSource/README.md).

## Inspect the result

- Expect `PASS`, exit 0, `Fixture.fbx`, `report.json` and six PNGs. The report includes versions, export path, geometry, material slots, transforms and measured errors. A failed run can leave partial files.
- Compare `three-quarter.png` with `reimport.png` at the same camera angle. Look for a left recess, a right brass cylinder and matching edge highlights. Check `front.png`, `side.png`, `material.png` and `wireframe.png` for scale, bevels and triangulation. The reference cube and attachment marker are intentionally hidden from renders.
- The grip is the housing origin. The child marker points along +X in Blender. Export selected objects as triangulated FBX with metre units, -Z forward and Y up. Reimport with Blender's native importer. Reject dimension changes over 0.1% per axis, origin drift over 1 mm, rotation changes over 0.1 degrees, missing objects and changes to parent, type, triangle count or material slot names.

## Trial 2.1 · 2026-12-23

Blender 5.2.2 LTS and bundled Python 3.13.13 ran on the existing external installation. The host reported 15.3 GiB usable RAM, a 4 GiB RTX 3050 Laptop GPU and approximately 30 GiB free on the system drive during setup. This is a small Cycles test, not a GPU benchmark.

| Object | Dimensions in metres | Triangles before / after | Material |
|---|---|---|---|
| Housing | 0.32 × 0.12 × 0.16 | 380 / 380 | Navy |
| Roller | 0.108 × 0.158 × 0.108 | 764 / 764 | Brass |
| Metre | 1 × 1 × 1 | 12 / 12 | Navy |

The final run preserved dimensions and rotation at reported precision. Maximum origin drift was below 0.00002 mm. The grip and marker survived. The validator rejected simulated scale, pivot, orientation, missing marker and missing material errors.

A beveled cutter failed the first topology check. Use a simple cutter with the receiving material and bevel the result. The cylinder shows some faceting up close. Inspect the launcher at gameplay distance before increasing subdivisions. Separate closed parts can overlap by design. These checks do not certify self-intersection freedom, textured assets, rigging or Unity import. Verify pivots, materials and scale again in Unity during integration.
