# Token’s grappling equipment in Kroskow

HA04-09 · Phase 2 · T02 approved · [Spec](../Specs/ha04-token-grapple.md)

## Dependencies

Approved T02 and the current Token integration on `art/ha04-token-cleanup`. Finish its review and merge into `assignment-04` before branching. Reuse the imported EQP-01 models and shared material. Paths below start at `AI_Driven_CaveOfGold/Assets/`.

## T03 · Forearm fit and rope visuals

One PR from `art/ha04-token-grapple` to `assignment-04`, including both documents. Keep the scene edits together.

1. Through Unity CLI, fit `Art/Equipment/Grapple/SM_Launcher.fbx` and `SM_Hook.fbx` on Token in `Scenes/Kroskow.unity`. Inspect both profiles and wrist clearance. Bind visibility to possession.
2. Reuse the existing LineRenderer for EQP-02. In `_Game/Scripts/Movement/TokenAnimation.cs`, replace the hand endpoint with post-pose sampling of RopeExit and the hook pivot. Read state from `_Game/Scripts/Hook/HookSwing.cs`. Handle launch, tracking, return, interruption and reset. Guard target access after detachment.
3. Save affected prefabs and scene through Unity CLI. Check the saved scene and show gameplay captures of the docked fit and simultaneous swing and aim.

## Verification

**Edit Mode** — Compile and run registered tests. Expect a clean compile and passing tests. Inspect the saved references for one launcher and one hook, valid sockets and no added gameplay colliders.

**Manual Play Mode** — Run spec checks 1–9 in order, repeating 6 after SMG acquisition.

| Spec | Check and expected result |
|---|---|
| 1–3 | Compare spawn, pickup and both facing directions. Gear appears once, stays seated and clears the hand. |
| 4–5 | Step through launch, swing and climb. Both endpoints coincide with their sockets after posing. The target stays fixed. |
| 6 | Turn and fire each weapon while attached. Shots follow aim and the original anchor holds. |
| 7–8 | Release, boost, reattach and pull. One hook tracks the current target or returns to dock. |
| 9 | Retry and restart. Possession matches the run and no stale line remains. |

Repeat the rooftop swing and shoot check in Tests and Placeholders. Expect existing traversal and firing behavior. Check Console for errors and warnings. Record results, asset changes and developer verification through the project workflow before review.
