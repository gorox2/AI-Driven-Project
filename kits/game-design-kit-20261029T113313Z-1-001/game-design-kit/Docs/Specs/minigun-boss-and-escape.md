# Spec — Minigun boss and escape

**HA04 · T07-C** · Q19–20 and Q199–206. Apply to Kroskow and Tests and Placeholders. Presentation remains provisional.

## Goal

End the prototype with a readable cover-and-counterattack fight. Token can shoot during a burst while staying ahead of the slowly turning minigun, use each pause to attack safely, and exit Kroskow after defeating the boss. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. Enter **Tests and Placeholders → 09 Boss and town exit** or the Kroskow arena. Approach within 9 m behind cover. The 1,000 HP Warden waits until Token is visible, then spins up for 1.5 s, fires for 4 s and recovers for 2.5 s. Verify each Inspector duration within one frame. The warning ends at first fire. Recovery deals no shots.
2. Stay behind **Player cover block** throughout a burst. Blocked traces cost Token 0 HP. Repeat standing in the shot line and verify confirmed hits use the existing health, damage feedback and death behavior. During the burst, move across the aim line and verify it turns toward Token gradually. A lower Inspector tracking speed makes it take longer to catch up. The minigun fires along its current direction. During the 2.5-second pause, the boss fires no shots.
3. Confirm that shots to the damageable target reduce boss HP during both the burst and the pause. Damage carries between phases. From full HP, verify defeat on the 25th revolver or 50th MP5 hit. The last hit stops the attack at zero in any phase. Test an early defeat with reduced maximum HP. Verify ArmorThresholdReached fires once at 300 HP or when crossing from 320 to 280, then rearms on retry.
4. With enemy pull unlocked, aim at the boss and try a fresh right-click in both firing and pause. The boss stays in place, its phase continues, and the hook does not open a damage window.
5. Activate the boss checkpoint (prototype X 128.70, Kroskow X 248.60) and die after damaging the boss. Token retries with 100/100 HP while keeping collected unlocks and the equipped weapon. The boss returns to full HP and its initial state. Its warning and shots start fresh when the player re-engages.
6. Approach the **Escape ending marker** before defeat. The route stays locked and completion does not trigger. After defeat, cross the same marker to show a clear escape confirmation once.
7. Move during spin-up and take cover before first fire. The gun turns at most 32°/s toward the last visible world point and completes the burst. Move unseen, then emerge elsewhere during fire. The gun resumes turning at the same cap without jumping. Stay hidden through recovery and verify it waits for sight again.
8. Damage the Warden during spin-up, fire and recovery. Nonlethal hits including armor break leave timing and damage unchanged. Repeat with lethal hits in idle and each active phase. The gun stops immediately and the warning or trace clears.

## Edge cases and tuning

- Track from initial sight through spin-up and firing. Sample the gun's current direction for each shot. MinigunBoss owns AttackPhase, IsFiring, AimDirection and the cosmetic ArmorThresholdReached event. IsFiring covers the full burst including intervals between shots.
- Cover breaks the shot path. Movement in the open can put Token ahead of the turning aim. The firing pause gives the player time to shoot without return fire. Initial burst tuning is 10 damage per hit, 0.45 seconds between shots, and 32 degrees per second of tracking.
- The Warden takes fixed damage throughout the fight. The configurable 30% threshold signals later cosmetic feedback. HP and damage remain playtest settings.
- Move out of the warned line as the burst starts. Land a shot while the gun is still turning, then use cover if it catches up. Step out and shoot during the pause, then repeat until defeat.

## Out of scope

Final presentation, extra boss phases, ammo and magazines, and assembly of the full HA02 route and menu.

## Context for the agent

Bay 09 already has the boss armor and minigun silhouettes, a cover block, a timing sign and an escape frame and marker. Preserve existing bays. Reuse current projectile hit resolution and Token health. The boss owns attack timing and vulnerability. Scope checkpoint reset to the boss encounter and restore the exit to locked on retry.
