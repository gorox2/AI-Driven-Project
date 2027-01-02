# T09-B · [Kroskow town](../Specs/ha04-kroskow-town.md)

Approved 2026-12-29 · ha04/t09-b-kroskow-town from assignment-04 at e1e563a

1. Use the T09-A prefabs and live Kroskow bounds in Tools/Unity/Kroskow. Place street, façade and roof visuals in a separate root. Hide replaced renderers. Check surface extents, seam tolerance and unchanged collision before saving through Unity CLI (1–5).
2. Run the Edit Mode suite and compare Console output. Check landmarks and clearance in Play Mode and capture representative gameplay views. Review the route with the developer for traversal, combat and visual approval (1–6).
3. Record actual results and pending checks in the spec, backlog, AssetLog and DevLog. Review locally.

Developer review complete for this pass. The developer approved the visuals and confirmed gameplay preservation after playtesting.

## Assembly and checks

From the repository root, use `unity command script eval --file ../Tools/Unity/Kroskow/Town.cs --project-path AI_Driven_CaveOfGold` in clean Kroskow Edit Mode. The script rebuilds the Kroskow Town root. Verify the placement before saving. For the saved scene run `unity command test run --mode editor --project-path AI_Driven_CaveOfGold`.

In fresh Kroskow Play Mode use the same eval command with TownReview.cs for ten camera views and collision probes. Run TownTraversal.cs for controlled physics steps and TownInteraction.cs for staged pickups and grappling. Exit Play Mode after each state-changing check. Review the camera views and play the route before acceptance.
