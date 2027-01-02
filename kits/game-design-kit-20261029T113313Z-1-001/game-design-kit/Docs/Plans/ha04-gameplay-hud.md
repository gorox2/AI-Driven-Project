# T10-A · Gameplay HUD and contextual tutorials

Approved on `ha04/t10-a-gameplay-hud` from `assignment-04` at `f96ac11`. Depends on the completed combat and Kroskow route. [Acceptance criteria](../Specs/ha04-gameplay-hud.md)

| Checks | Implementation | Verification |
|---|---|---|
| 1–2 | Create UI-02/03/06/07/10/12 assets, PF_PlayerHUD, shared HealthBar and player feedback. | Use the actual Kroskow camera at all three aspect ratios. Probe 26, 25 and 0 HP and trail samples at 0.24, 0.425 and 0.61 s. |
| 3–4 | Read PlayerWeapons, HookSwing and health events. Bind PF_EnemyHealth and Warden panel. | Check aim lock, switching and shooting on a rope. Hit both soldier types. Check expiry, cover, boss defeat and reset. |
| 5–7 | Connect movement, unlocks, pickups and checkpoint events. Remove the forced pull sequence. | Exercise successful actions and missed interactions, pickup fades, initial and checkpoint retries. Verify first-use state in a new run. |

Use Unity CLI to assemble and save Kroskow. Run the existing Edit Mode suite and targeted Play Mode probes in Tools/Unity/Hud. Review Console and protected files. Record sources and results in AssetLog, Backlog and DevLog. Obtain developer visual approval before acceptance.
