# T06-B · Weapon fitting and animation

Approved after T04 and T06-A on `ha04/t06-b-weapon-integration`. [Checks](../Specs/ha04-weapon-fitting.md)

1. Fit the imported weapons in Kroskow using grip references, configurable offsets and procedural arms. Check 1 and 5 in Play Mode.
2. Connect the Token controller switch clip to T06-A readiness. Add recoil, muzzle alignment and visual turns in TokenAnimation and the weapon pose component. Check 2–4 and 6.
3. Run Edit Mode wiring and switch regressions. Check Play Mode traversal, retry and clearance. Present gameplay captures for developer approval before commit.
4. Developer revision after first captures. Align the hit ray and trace in PlayerWeapons, support the Python grip and blend full-arm aiming over locomotion. Repeat checks 1, 3, 5 and 7 with the tilted camera.
5. Replace the close-range shot origin exception with the approved 1 m crosshair lock. Test check 8 in Edit Mode and Kroskow, including Ctrl re-entry, steep angles, weapon switching and swinging with both guns.
