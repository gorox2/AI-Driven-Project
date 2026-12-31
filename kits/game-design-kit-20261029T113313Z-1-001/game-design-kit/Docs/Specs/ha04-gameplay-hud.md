# Gameplay HUD and contextual teaching

**T10-A · Approved implementation plan. Visuals approved for this pass.** Help players read danger and learn controls while moving through [Kroskow](kroskow-route.md). [Phase 1](../Phase1Decisions.md) governs presentation.

## Acceptance criteria

1. Start Kroskow at 1920×1080, 1728×1080 and 2520×1080. Verify one Scale With Screen Size Canvas, 3% minimum edge margins, ivory Source Sans 3 text, brass compass and continuous crimson health above one weapon icon. No HP digits.
2. Take a 15 HP hit from full health. Check immediate 85% fill, amber at 100% for 0.25 s then a smooth catch-up by 0.60 s. A second hit restarts the delay from the visible trail. Apply this rule to every bar. At 26 HP the vignette is absent. At 25 HP it pulses. Death and recovery clear it.
3. Hold Ctrl and move within 1 m of Token. Check the ivory ring, dot and dark outline stay at the locked aim point. Fire through it while swinging. Release Ctrl to hide. Eligible anchors and enemy pull use the unrestricted pointer. The anchor itself brightens on selection. A plain hook icon appears only on the selected pullable enemy. Switch with 1 or 2 after acquisition. Check the immediate icon change and 40% reticle opacity until readiness at about 0.25 s.
4. Damage each soldier type. Check the overhead bar clears the helmet, remains for 3 s from the latest damaging hit and disappears on death or encounter reset. Enter the Warden’s attack range or damage him. Check his name, emblem and bar at bottom center through cover and recovery. Defeat hides it.
5. Move, jump, aim and fire. Follow the car reminder. Enter pickup range and leave to clear the E prompt. Acquire the launcher, jump and attach with right mouse, then change rope length with W/S. Enter the shield passage, pull the soldier, collect the SMG and switch. Each successful action clears its lesson. Check uninterrupted input and no camera sequence. Boss UI takes priority.
6. Acquire the launcher, enemy pull and SMG, and activate a lantern. Check a top-center icon and name for 2 s including fades. Repeat the interaction without reacquiring. No second notice.
7. Die before the first checkpoint and after each lantern. Check full player health, cleared feedback, retained equipment and completed lessons, and clean assigned encounter bars. Start a fresh run to restore the opening lesson.

## Edge cases and examples

At 25 HP, a lethal hit hides the vignette immediately. A retry restores both fills to full. A missed pull or blocked climb leaves its lesson eligible. The current interaction takes priority over a lesson. A fresh notification replaces an earlier one.

## Ownership and scope

Gameplay owners supply health, successful actions, eligibility, selection and unlocks. The HUD owns display timers and run-local teaching progress. Menu, pause, endings, audio, effects and environment work are outside T10-A.
