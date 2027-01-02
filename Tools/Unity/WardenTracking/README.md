# Iron Warden overhead turn

This is the developer-approved T08-D2 reference for the 180° crossing. It runs in a temporary Unity preview scene and writes a new folder beside the checkout. No gameplay component, scene save, prefab edit or Animator Controller is involved.

## Replay on Windows

Open AI_Driven_CaveOfGold in Unity 6000.3.28f1 and leave Play Mode. Run from the repository root with the project Unity CLI, Python 3, NumPy, Pillow and Windows Segoe UI fonts.

```powershell
$project = (Resolve-Path AI_Driven_CaveOfGold).Path
$output = unity command script eval --file ../Tools/Unity/WardenTracking/Preview.cs --project-path "$project"
if ($LASTEXITCODE -ne 0) { throw "$output" }
$folder = ($output | Select-Object -Last 1).Trim()
python Tools/Unity/WardenTracking/render.py "$folder"
if ($LASTEXITCODE -ne 0) { throw "Check the trace in $folder" }
Get-ChildItem -LiteralPath $folder -Filter *.gif
```

Review Intact.gif and Armor-removed.gif. Mint marks the target. Gold follows the measured barrel axis. The CSV contains 331 samples per state at 60 Hz including the endpoint. The GIFs play 5.5 s at 30 fps. Armor 0 is intact. Armor 1 hides the five detachable assemblies. The renderer checks grip and belt socket drift within 0.1 mm and aim within 4 mm on this fixture. CSV miss is in metres, grip and belt in mm, turn in degrees and screen coordinates in cropped image pixels from the lower left.

## Reuse during gameplay integration

- Sample SpinUp for 1.5 s then loop Fire four times. The fixture holds the target in front until 1.05 s, traces a 3.15 m semicircle about a point 1.14 m above the root, and finishes behind at 4.65 s. The crossing is at 2.85 s. These times drive this demonstration only.
- In Preview.cs, ApplyTracking runs once on each newly sampled pose. The pelvis turns through six alternating foot placements from 2.05 to 3.65 s. The spine turns smoothly, leans back up to 36° and the head follows elevation. The root stays fixed. The turn column records the requested spine yaw.
- The solver pivots the bore around BeltInlet, compensates the offset iteratively and solves both arms with the same rotation. The right hand carries the gun. Measure the actual ray from BarrelAssembly through Muzzle. Keep barrel spin independent. See reach for the two-bone solve.
- The approved path assumes one direction, continuous sight and a known crossing time. For live targets derive facing and step progress from gameplay state. Test reverse crossings, hesitation overhead, range, cover and reacquisition. Keep the last visible point while hidden. Remove the old 32°/s cap in the separate gameplay task and update its tests. Keep combat timing, shot resolution and lethal cancellation authoritative.
- Cache references for runtime. Apply the adjustment to fresh animation data without accumulating offsets. Stop it at death so the authored hand releases can play. The temporary baked meshes, camera and capture loop are for review only.
