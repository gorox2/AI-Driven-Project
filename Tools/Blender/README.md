# Static equipment pipeline check

## HA04-06 launcher material review

Run from the repository root with the same Blender installation as the fixture below.

```powershell
$blender = if ($env:BLENDER_EXE) { $env:BLENDER_EXE } else { (Get-Command blender -ErrorAction Stop).Source }
$out = Join-Path ([IO.Path]::GetTempPath()) ("launcher-" + [guid]::NewGuid())
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/generate_launcher.py -- $out
if ($LASTEXITCODE -ne 0) { throw "Launcher review failed. Inspect $out" }
Get-Content (Join-Path $out report.json) -Raw
```

Expect Launcher-Finish.blend, ten PNGs and report.json. Compare the detail, profile, reverse, front and three-quarter views with CON-001 B. The distance crop uses 108 px/m. Use housing_mm for the assembled shell dimensions. The 100 mm travel check moves the rigid head only.

Open the new file in Material Preview. The [finish helper](launcher_finish.py) mixes Style K swatches and adds procedural patina, grain and stitching for Blender review. These nodes require baking or reproduction in shared URP materials before Unity acceptance. Keep the proxy, lights and review outputs outside production exports.

The cleanup pass triangulates before UV projection to avoid collapsed bevel UVs, smooths normals and checks UV triangle area and range. Inspect checker.png for stretching and wireframe.png for silhouette density. The cleanup count excludes the proxy. Summed UV area alone does not prove that islands are disjoint.

Inspect wrist-15 and wrist-40 alongside the poses in the report. The rigid hand rotates about the wrist at −10° and from 0° to 40° in 1° steps. Each pose lists equipment surfaces intersecting the hand. Contacts are reported for review even if geometry checks pass. Neutral gap compares vertical bounds. Retest the real SMG grip and animation on Token before accepting fit.

## HA04-06 FBX export and validation

Use the approved [v01 source](../../ArtSource/Equipment/Grapple/Originals/v01/Launcher-Finish.blend) and the Blender executable above. The validator pins the source checksum. Generating a fresh review file does not replace this milestone.

```powershell
$out = Join-Path ([IO.Path]::GetTempPath()) ("grapple-fbx-" + [guid]::NewGuid())
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/validate_launcher.py -- $out
if ($LASTEXITCODE -ne 0) { throw "Export failed. Inspect $out" }
Get-Content (Join-Path $out report.json) -Raw
```

The validator appends only named equipment parts into disposable scenes. It groups loose parts under Housing, centers each export on its functional pivot, and supplies simple material values. It checks each file in a new scene against the prepared hierarchy, including the fixture tolerances below, UV corner counts, noncollapsed UV triangles and face counts per material. Inspect reimport.png for the docked result. The 100 mm motion check verifies that the hook parts follow the head and the launcher stays still.

Retained [v01 exports](../../ArtSource/Equipment/Grapple/Exports/v01/) use metres, -Z forward, Y up. In Blender, Mount is at the Housing origin. RopeExit is (100, 0, 30) mm and HookDock is (137, 0, 30) mm relative to Mount. The Hook pivot coincides with RopeAttachment. Marker local +Z points along Blender +X. Match the two socket positions and align the model axes when seating the hook. Hide SeatedLine_0 to SeatedLine_2 during deployment when EQP-02 takes over.

For later developer import, use Assets/Art/Equipment/Grapple/ with external shared URP materials, imported normals, metre scale and no automatic colliders or animation. Verify actual pivots and scale in Unity. The source keeps the procedural finish. The FBXs contain material slots and basic values only. Check stitching, leather grain and patina against the approved file after baking or recreating them.

## HA04-06 shared texture bake

Use the pinned original and both retained FBXs above. Run with the same Blender executable from the repository root.

```powershell
$out = Join-Path ([IO.Path]::GetTempPath()) ("grapple-bake-" + [guid]::NewGuid())
& $blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/bake_launcher.py -- $out
if ($LASTEXITCODE -ne 0) { throw "Bake failed. Inspect $out" }
Get-Content (Join-Path $out report.json) -Raw
```

The script checks the combined UV triangles on the source and both imports. Shared edges are allowed. A mismatch, collapsed triangle, overlap or out-of-range UV stops the bake. Cycles samples the original objects separately on a common 2048² canvas to preserve object-space grain and generated stitching. The script averages covered samples to 1024², renormalizes tangent normals and extends colors by up to eight pixels into unused space. Inspect baked.png against the approved source before retaining new versions.

For later developer import, place all three [maps](../../ArtSource/Equipment/Grapple/Textures/v01/) alongside both models. Use mipmaps, bilinear filtering and 1024 max size. Assign one shared opaque URP Lit material to every equipment slot on both models. Use the original UVs, unit tiling, zero offset and imported normals with MikkTSpace tangents.

| Map | Import | URP Lit assignment |
|---|---|---|
| T_Grapple_BaseColor | Default, sRGB on | Base Map, white tint |
| T_Grapple_Normal | Normal map, +Y, no green flip | Normal Map, strength 1 |
| T_Grapple_Mask | Default, sRGB off, preserve input alpha, Alpha Is Transparency off | Metallic workflow, Metallic Map, smoothness from metallic alpha, multiplier 1 |

Green and blue in the mask are unused. Keep the mask out of the occlusion slot. Inspect seams, stitching, mipmaps, compression and specular response in the actual Unity camera before accepting integration.

## Task 2.1 fixture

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

## HA04-09 Token shape review

Run from the repository root. The script is specific to the approved Meshy GLB and Blender 5.2.2 LTS vertex order. It checks the source hash before importing. Use an empty temporary location outside Git.

```powershell
$work = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
New-Item -ItemType Directory -Path $work | Out-Null
$source = 'ArtSource/Characters/Token/Meshy/Originals/v01/Meshy_AI_Rugged_Veteran_20261224_generate.glb'
Copy-Item -LiteralPath $source -Destination "$work/source.glb"
& 'D:/Blender/blender.exe' -b --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/clean_token.py -- "$work/source.glb" "$work/review"
```

Open `Token-review.blend` in the review directory. The matched front, portrait and profile renders put the original on the left. Both use the same display scale. The original head and fused hair are retained. The script verifies normalized vertex positions and triangle connectivity above the shoulder transition against the source. Only the 11 body cycles are repaired. No rig, retopology or export is produced.

### Stage C hair separation

Run after the shape review command above in a fresh Blender background process. Use a new output directory. The script reads the working GLB and restored preview. The approved 141-edge path and twelve diagnostic cycles use the GLB vertex order.

```powershell
& 'D:/Blender/blender.exe' -b --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/separate_token_hair.py -- "$work/source.glb" "$work/review/Token-review.blend" "$work/stage-c"
```

Open `Token-Stage-C.blend` and toggle Token_Hair. The Approved hairline group identifies the coincident rims on both objects. Hidden interior selects only newly added vertices. The script reopens the output to check unchanged exterior positions and triangles, six surviving cycles per object and no detected contacts away from the rim. Require exit code 0 and checks.json before using the preview. No rig or retopology.

### HA04-09 retopology review

Use a saved copy of the reviewed sculpt as the comparison source. The later working model has a shared 141-point hairline, reduced interior surfaces and separate closed meshes. The body uses triangular surfaces with quad bands sampled from cross-sections at both shoulders, elbows, wrists, digit bases, hips and knees. The sculpt and topology work are separate authoring steps. The following check reads the resulting blend in a fresh background process. Set `$candidate` to its path and `$checks` to a new directory outside the repository.

```powershell
& 'D:/Blender/blender.exe' -b $candidate --disable-autoexec --python-exit-code 1 -P Tools/Blender/check_token.py -- $checks
```

Require exit code 0. Inspect the three quad overlays and four temporary left-side pose renders. Review shoulder volume and pocket distortion in particular. The intersection test excludes triangle pairs sharing vertices and allows contacts at the shared rim. The synthetic bends use positional falloffs in millimetres. They cannot verify rig weights, launcher clearance or final animation.
