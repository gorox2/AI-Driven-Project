# T08-E1 · Soldier gameplay integration

Developer approved integration and visual-only death playback. Follow-up requested muzzle-driven firing and shield floor correction. Developer approved the revised gameplay-distance captures. Full route playtest pending.

Branch `ha04/t08-e1-soldier-gameplay` from assignment-04 at 756e52d. Requires T07-B combat and T08-B/C variants.

1. Nest the approved variants in both gameplay prefabs. Assign controllers and SoldierVisual. Verify all instances against [criterion 1](../Specs/ha04-soldier-gameplay.md).
2. Sample RifleGrip and GuardBreak from combat state. Check both scenes in Play Mode against criteria 2–4.
3. Play Death on a temporary visual copy and clear it on reset. Check criteria 5–6 and run the existing Edit Mode suite.
4. Present gameplay captures and Console results for approval before finalizing documentation and local review.
5. Recheck criterion 2 after the close-range correction. Test both sides at 1.25, 1.5, 2 and 4 m. Confirm 15 HP damage, a miss after dodging and a blocked shot behind cover.
