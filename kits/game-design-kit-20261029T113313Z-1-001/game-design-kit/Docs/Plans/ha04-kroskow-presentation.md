# T09-D/E · [Kroskow presentation](../Specs/ha04-kroskow-presentation.md)

Approved on ha04/t09-de-kroskow-presentation from 048aa61. Requires T09-A through C.

1. D · Fit props to Kroskow scene bounds using Tools/Unity/Kroskow/Presentation.cs. Reuse launcher and checkpoint state. Check 1–3 with staged pickup, retry and cover probes.
2. E · Build three procedural bands and independent landmarks with the same assembly script. Apply absolute camera offsets and tune lighting. Check 4–5 across the route using PresentationReview.cs in Play Mode.
3. Run Edit Mode and repeat TownInteraction, TownReview and FinalePlay checks. Compare timing and Console, present combined views and record approval status for check 6.

Run each script with `unity command script eval --file ../Tools/Unity/Kroskow/<name>.cs --project-path AI_Driven_CaveOfGold`. Assemble in clean Edit Mode. Use fresh Kroskow Play Mode for each probe.

Run PresentationPlay.cs separately for pickup order and checkpoint retry. Wait for advancing frames before capturing to allow on-demand imports to settle. Review the full set together.

For the Cycles revision, run Blender 5.2 in background mode from the checkout with `--python Tools/Blender/kroskow_layers.py -- <new-output-folder> 2400 12`. Use the seven BG_Roof PNGs in Assets/Art/Environments/Kroskow. Run Cycles.cs after Presentation.cs in clean Kroskow Edit Mode. Check the scene before saving. PresentationReview.cs captures the eight views in KroskowCycles/Unity.
