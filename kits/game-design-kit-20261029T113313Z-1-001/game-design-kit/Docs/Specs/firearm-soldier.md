# Spec — Firearm soldier

**HA04 · T07-B.** Developer playtest pending. [Plan](../Plans/firearm-soldier.md)

## Goal

Turn the firearm soldier placeholders into opposition Token can defeat with the revolver or SMG. Give the player time to react to incoming shots by moving into cover. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. In **Tests and Placeholders → 06 Revolver - soldiers - SMG unlock**, approach **Exposed firearm soldier**. With clear line of sight from within 12 Unity units, the soldier shows a visible warning for 1.45 seconds, then fires one shot. Stay exposed and verify that a hit produces distinct feedback on Token. Walk beyond 12 units and verify that the soldier stops starting attacks.
2. In bay 06, move in clear view. The warning follows Token for about 0.45 s, then holds the last target point for 1 second. Dodge after lock and verify the trace follows that point and misses if Token clears the ray.
3. Use Player cover block or Solid cover for blocked shots. Break sight before lock and verify the warning ends without a shot. Stay hidden for 2 s. Repeat after lock and verify the shot fires into cover with no HP loss. Leave cover and verify successive uninterrupted shots are at least 1.5 s apart. Check that the warning and shot follow the muzzle's local +Z axis while detection uses the torso sight point.
4. With clear aim at the soldier, land 2 revolver hits. The soldier remains active. Land a third and verify that the placeholder disappears and stops warning and firing, including if defeated mid-warning. Repeat with the MP5 after collecting it. The first four hits leave the soldier active and the fifth defeats it. Misses and shots stopped by cover do not count.
5. Hit a preparing soldier before lock. Verify the warning ends and the soldier can start again immediately with clear sight. Hit again during the next warning within 1.5 s. Verify damage and flash continue while the warning proceeds. Hit before lock after immunity expires and verify interruption resumes.
6. Land a nonlethal hit after lock. Verify the shot fires. Repeat with a lethal hit before and after lock. Verify the soldier stops firing in both cases.
7. In Kroskow, interrupt one of two preparing soldiers. Verify the other keeps tracking and fires independently. In bay 08, retry during immunity or lock. Verify the reset soldier has 100 HP, no trace, a fresh warning and immediate susceptibility to interruption. Check the practice target still flashes in bay 06.

## Edge cases

- Soldiers stay stationary and fire one semi-automatic rifle shot per attack. The existing grapple reaction cancels preparation.
- The placeholder warning ends at cover after lock. The shot uses the current muzzle and locked world point, stopping at the first solid collider within 12 m. Tune lock duration and interruption immunity per soldier in the Inspector. Only damage interruptions start immunity.
- Soldiers start with 100 hit points and lose 40 per revolver hit or 20 per MP5 hit. Rifle hits cost Token 15 HP. Token flashes red for 0.25 seconds on an incoming hit. Player health, death, and checkpoint retries have their own Must.

## Examples

- At 8 m, move behind cover 0.3 s into the warning to cancel. At 1 s, the rifle still fires and the cover blocks the shot.

## Out of scope

Patrol and pursuit, player health and death, shield guard and enemy pulling, boss behavior, ammo and magazines, and final targeting visuals, art, audio, or animation.

## Context for the agent

Use **Exposed firearm soldier** and **Firearm soldier behind cover** in the existing bay. Preserve the cover geometry and the practice targets. The soldier owns its hit points and attack state. Reuse the existing player shot resolution and target feedback so damage follows the same cover and aiming rules. [Revolver aim and shoot](revolver-aim-and-shoot.md) · [SMG unlock and switching](smg-unlock-and-switching.md) FirearmSoldier exposes IsPreparing, PreparationProgress, AimPoint, IsAimLocked, IsInterruptionImmune and the Fired and Interrupted events. Read AimPoint during preparation.
