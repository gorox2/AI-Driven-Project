# T09-C · [Tunnel and bridge](../Specs/ha04-kroskow-tunnel-bridge.md)

Approved 2026-12-29 · ha04/t09-c-kroskow-tunnel-bridge from assignment-04 at 19df873. Requires T09-A kit and T09-B placement.

1. Use Tools/Unity/Kroskow/Finale.cs in clean Kroskow Edit Mode. Fit reusable sections to live bounds, hide replaced renderers and save via Unity CLI. Check 1–5.
2. Run the Edit Mode suite, then check traversal, sightlines, retry and exit in fresh Play Mode. Compare gameplay views and Console with baseline. Check 1–5.
3. Record results, request visual approval and review the local diff. Update AssetLog, backlog and main DevLog.

## Reproduction

From the project root use `unity command script eval --file ../Tools/Unity/Kroskow/Finale.cs --project-path AI_Driven_CaveOfGold` in clean Kroskow Edit Mode. The script rebuilds the three prefabs from named scene bounds. The tunnel uses staggered courses with a curved rear vault. Bridge spans divide the deck into bays up to 4.5 m. Keep the section pivots at the floor start, deck start and shutter center. Review before saving.

Run `unity command test run --mode editor --project-path AI_Driven_CaveOfGold`. In fresh Play Mode use the same eval command with FinaleReview.cs for Main Camera captures and FinalePlay.cs for staged traversal and encounter checks. Exit Play Mode after the probes. See the spec for results.

Developer approved both sections visually for this pass.
