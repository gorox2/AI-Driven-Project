# Spec — Enemy pull and skill unlock

**HA02 · Reviewed mechanic.** Numeric values are initial playtest settings.

## Goal

Give Token a fixed-point hook upgrade that lets him pull designated enemies out of position. Prove the pull in bay 07 before connecting its result to shield guard. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. Collect the hook first. In **Tests and Placeholders → 07 Enemy pull - shield guard**, the enemy-pull marker is at world X 97. Before collecting the enemy-pull upgrade, aim at the bay's enemy fixture and right-click. It stays put. Use E within 1.5 units of **Fixed enemy-pull skill unlock marker**. The marker clears and an unlock confirmation appears. Pressing E outside range leaves it locked.
2. From 4 units away with clear sight and solid floor between Token and the marked enemy, aim at its attachment point and press right-click. The enemy moves up to 2 units toward Token over 0.25 seconds and stays upright on the gameplay plane. Token stays put with movement input idle. The rope visibly connects for the pull. The enemy then staggers for 0.5 seconds with visible feedback.
3. Aim at a noneligible target, an enemy more than 8 units away, or a marked enemy behind solid cover. No pull starts. For a low obstruction with sight to the marker but an obstructed movement path, the enemy stops before contact. The pull ends at a gap or ledge rather than carrying the enemy off the floor.
4. Hold right-click after a successful pull. The enemy moves once. A fresh press can pull again after the previous pull ends, provided the target is still eligible. A cast from the air still moves the enemy along its floor. An existing rope attachment keeps ownership of the hook until it ends.
5. After collecting the enemy-pull upgrade, die and retry at bay 08. Return to bay 07 and confirm the skill is available and the pickup marker remains collected. If Token moved the bay 08 retry soldier before dying, verify it also returns to its authored spawn with its stagger cleared. On a fresh Play Mode run, the skill starts locked again.
6. With the upgrade acquired, complete a rooftop swing, climb in the shaft, and fire at a practice target while swinging. Aim and fire remain independent of the hook. Check an existing crate still uses held right-click and stops on release.

7. After collecting the upgrade, return to bay 06 and yank an ordinary firearm soldier during its warning. Verify it moves toward Token, the warning is canceled, and it cannot fire or start another warning during the stagger. After the stagger, it must give a fresh full warning before firing. The pull and stagger cause no HP loss, and the soldier still takes three confirmed weapon hits to defeat.

## Edge cases and tuning

- Each fresh right-click produces one quick yank. Use the same targeting rules from ground or air. After the yank and stagger end, a new press can pull the enemy again if it remains eligible.
- Start with up to 2 units of displacement over 0.25 seconds and a 0.5-second stagger afterward. An enemy that moves only part of the distance before reaching an obstruction still staggers.
- Ordinary firearm soldiers are eligible after the upgrade. Keep the boss and shield guard behavior in their own specs.

## Examples

- With the skill unlocked and a marked enemy 4 units away, one clean cast brings it about 2 units closer. Keeping the button down produces no second cast.

## Out of scope

Shield guard, guard-break timing and damage windows, boss behavior, changes to the Could items, and final presentation.

## Context for the agent

Bay 07 has the fixed unlock marker and two shield-pose placeholders. Use the guard-up placeholder as the bay 07 movement fixture. Apply the same hook response to ordinary firearm soldiers in bay 06. Keep unlock state on Token and keep at most one active hook attachment in HookSwing. Reuse the existing attachment selection and rope visuals where practical. Ship shield guard under its own spec.
