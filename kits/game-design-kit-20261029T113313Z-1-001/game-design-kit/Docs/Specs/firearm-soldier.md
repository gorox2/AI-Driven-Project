# Spec — Firearm soldier

**HA02 prototype · Sessions 23–24.** Developer playtest pending.

## Goal

Turn the firearm soldier placeholders into opposition Token can defeat with the revolver or SMG. Give the player time to react to incoming shots by moving into cover. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. In **Tests and Placeholders → 06 Revolver - soldiers - SMG unlock**, approach **Exposed firearm soldier**. With clear line of sight from within 12 Unity units, the soldier shows a visible warning for 0.6 seconds, then fires one shot. Stay exposed and verify that a hit produces distinct feedback on Token. Walk beyond 12 units and verify that the soldier stops starting attacks.
2. In the same bay, use **Player cover block** or **Solid cover for blocked shots**. Start outside the soldier's line of sight, step out to trigger a warning, then step behind solid cover before it finishes. There is no hit feedback on Token. Stay behind cover for 2 seconds and check that no new warning starts while the line stays blocked.
3. Leave cover and let one soldier fire twice. The second shot happens at least 1.5 seconds after the first. The warning is visible before each shot. Move after the warning begins and verify that the trace follows the direction shown when the warning began.
4. With clear aim at the soldier, land 2 revolver hits. The soldier remains active. Land a third and verify that the placeholder disappears and stops warning and firing, including if defeated mid-warning. Repeat with the MP5 after collecting it. The first four hits leave the soldier active and the fifth defeats it. Misses and shots stopped by cover do not count.
5. Restart Play Mode. The defeated soldier is active again and both soldiers start with 100 hit points. The bay's existing revolver practice target still gives hit feedback.

## Edge cases

- Soldiers stay stationary and fire one placeholder shot per attack. The final firearm type remains open.
- A thin orange warning shows the shot direction captured at its start. A brighter trace travels along that direction and stops at the first solid object. Losing sight of Token before firing cancels the attack.
- Soldiers start with 100 hit points and lose 40 per revolver hit or 20 per MP5 hit. Rifle hits cost Token 15 HP. Token flashes red for 0.25 seconds on an incoming hit. Player health, death, and checkpoint retries have their own Must.

## Examples

- At 8 units in clear view, the soldier warns for 0.6 seconds. Duck behind cover during the warning to avoid a hit. Step out and land the third revolver hit before the next shot to end the encounter.

## Out of scope

Patrol and pursuit, player health and death, checkpoint resets, shield guard and enemy pulling, boss behavior, ammo and magazines, and final art, audio, or animation.

## Context for the agent

Use **Exposed firearm soldier** and **Firearm soldier behind cover** in the existing bay. Preserve the cover geometry and the practice targets. The soldier owns its hit points and attack state. Reuse the existing player shot resolution and target feedback so damage follows the same cover and aiming rules. [Revolver aim and shoot](revolver-aim-and-shoot.md) · [SMG unlock and switching](smg-unlock-and-switching.md)
