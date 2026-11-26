# Spec — Minigun boss and escape

**HA02 · Graybox test.** Combat values are provisional. Revisit mechanics alongside character assets and animation.

## Goal

End the prototype with a readable cover-and-counterattack fight. Token can shoot during a burst while staying ahead of the slowly turning minigun, use each pause to attack safely, and exit Kroskow after defeating the boss. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. Enter **Tests and Placeholders → 09 Boss and town exit**. The boss starts at 6 HP. On engagement, it shows a 0.75-second warning, fires for 1.5 seconds, then pauses for 2.5 seconds. The warning, burst and pause durations are starting values. If it survives, it starts a fresh warning before the next burst. The cues distinguish warning, firing and the damage window.
2. Stay behind **Player cover block** throughout a burst. Blocked traces cost Token 0 HP. Repeat standing in the shot line and verify confirmed hits use the existing health, damage feedback and death behavior. During the burst, move across the aim line and verify it turns toward Token gradually. A lower Inspector tracking speed makes it take longer to catch up. The minigun fires along its current direction. During the 2.5-second pause, the boss fires no shots.
3. Confirm that shots to the damageable target reduce boss HP during both the burst and the pause. Damage carries between phases. Land enough shots to reach 1 HP before the second pause. Additional hits at that floor show protected-hit feedback. The boss keeps firing and the exit stays locked. As soon as the second pause begins, the next confirmed hit can reduce HP to 0, defeat the boss, and stop the attack.
4. With enemy pull unlocked, aim at the boss and try a fresh right-click in both firing and pause. The boss stays in place, its phase continues, and the hook does not open a damage window.
5. Activate the checkpoint at world X 128.70 before the arena and die after damaging the boss. Token retries with 6/6 HP while keeping collected unlocks and the equipped weapon. The boss returns to full HP and its initial state. Its warning and shots start fresh when the player re-engages.
6. Approach the **Escape ending marker** before defeat. The route stays locked and completion does not trigger. After defeat, cross the same marker to show a clear escape confirmation once.

## Edge cases and tuning

- At the start of a burst, use the warned direction. Turn toward Token at an adjustable maximum angular speed. Sample the gun's current direction for each shot.
- Cover breaks the shot path. Movement in the open can put Token ahead of the turning aim. The firing pause gives the player time to shoot without return fire. Initial burst tuning is 1 damage per hit, 0.45 seconds between shots, and 32 degrees per second of tracking.
- The second opening is a strict minimum for bay 09. Keep a 1 HP floor until the second pause begins. After that, the floor is removed for the rest of the fight, so a later burst can also contain the finishing hit. Checkpoint retry clears the opening count. Boss HP, damage and final timing remain playtest settings.
- Crossing the exit after victory shows an escape confirmation in the test scene.

## Examples

- Move out of the warned line as the burst starts. Land a shot while the gun is still turning, then use cover if it catches up. Step out and shoot during the pause, then repeat for the second opening.

## Out of scope

Final presentation, extra boss phases, ammo and magazines, and assembly of the full HA02 route and menu.

## Context for the agent

Bay 09 already has the boss armor and minigun silhouettes, a cover block, a timing sign and an escape frame and marker. Preserve existing bays. Reuse current projectile hit resolution and Token health. The boss owns attack timing and vulnerability. Scope checkpoint reset to the boss encounter and restore the exit to locked on retry.
