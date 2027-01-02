# Spec — Revolver aim and shoot

**HA02 prototype · Session 21.** Developer playtest pending.

## Goal

Give Token his starting revolver so he can hit targets from the ground, in the air, and during a hook swing. This establishes player combat for the HA02 route. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

For quick access, use the existing **Test start - Token center** marker in the revolver bay to temporarily position Token. For the rooftop check, use the rooftop start marker and enable **Start With Hook** on Token.

1. Start a fresh run without collecting the hook. In **06 Revolver - soldiers - SMG unlock**, hold Left Ctrl and aim at **Clear revolver target**. The aim indicator tracks the mouse on the gameplay plane. Make one fresh left-click from within 20 Unity units. One shot appears and the target flashes once.
2. Hold left-click for 1 second. The revolver fires only once. Release and click again after at least 0.25 seconds while still aiming. A second shot fires. Release Left Ctrl and click again. No shot fires and the indicator clears.
3. Shoot toward **Firearm soldier behind cover** from a position where **Solid cover for blocked shots** intersects the shot. The shot ends at the cover and the soldier placeholder does not flash. Move until the shot has a clear line and click again. The placeholder flashes. Clicking into open space produces shot feedback without a target flash.
4. Jump, hold Left Ctrl, and fire at an unobstructed target during the jump. The target flashes and Token continues the same jump. Aim and fire while holding a movement key on the ground. Token continues moving in that direction.
5. In **03 Rooftops - swing and shoot**, attach to **A - Main swing anchor** and keep right-click held. Hold Left Ctrl, move the mouse toward **High swing aim target** or **Low swing aim target**, and fire when the line is clear. The target flashes. The rope stays on A while the aim changes and the shot fires. Release right-click and verify the usual detach.

## Edge cases

- Hold Left Ctrl to aim. Pressing and holding left-click before aiming requires a fresh click to fire.
- Each fresh click can fire one shot, with a 0.25-second minimum interval and unlimited ammo. Clicks during the interval are dropped.
- The trace lasts 0.10 seconds and a hit target flashes for 0.15 seconds. The shot stops at the nearest valid target or solid obstruction within 20 units. A miss or blocked shot still produces a trace.

## Examples

- An unobstructed target 8 units away flashes on one aimed click. Add cover at 4 units along the same line and the trace stops at the cover.

## Out of scope

Ammo and magazine system, SMG unlock and switching, enemy attacks or AI, health and damage tuning, shield guard behavior, enemy pulling, and final weapon art, sound, or animation.

## Context for the agent

`PlayerWeapons` owns aim and firing state and reads the mouse independently of `HookSwing`. `ShotTarget` provides placeholder hit feedback. The practice target colliders register hits without blocking Token's movement. [Hook pickup](hook-pickup.md) · [Hook swing](hook-swing.md) · [SMG unlock and switching](smg-unlock-and-switching.md)
