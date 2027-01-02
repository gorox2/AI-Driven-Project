# Spec — Shield guard and guard break

**HA02 · Reviewed test behavior.** Guard recovery is tunable after playtesting.

## Goal

Let Token use the enemy-pull upgrade to open a shield soldier to firearm damage. Prove the loop in **Tests and Placeholders → 07 Enemy pull - shield guard** with the existing guard-up and guard-broken poses. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. Start with the soldier visibly guarding. From the front, land three revolver hits and then a burst from the SMG against the raised shield. Each hit stops at the soldier and shows a distinct block cue. The soldier stays at 100 HP. Before the enemy-pull upgrade is collected, right-click leaves the guard up.
2. With the skill unlocked, land one valid quick yank. The shield moves into its broken-guard pose as the enemy staggers. The yank leaves HP at 100. A cast outside hook range or through cover leaves the shield up.
3. During the initial 2-second opening, land one revolver hit and observe damage feedback. Let the guard return. A frontal shot into the raised shield is blocked and the soldier stays at 60 HP. Break guard again and land two more revolver hits to defeat it. Repeat from full HP with the MP5. Five exposed hits defeat the soldier.
4. Try pulling again while the guard is already broken. Once the existing yank and stagger finish, a valid pull refreshes the opening without restoring HP. The soldier returns to guard up if the timer expires while it is still alive.
5. Verify an ordinary firearm soldier in bay 06 still takes three confirmed shots with no guard step. Its quick yank still cancels a warning and gives the existing brief stagger.

6. With the shield up, move behind the soldier and shoot its exposed back. Each confirmed back hit costs 40 HP with the revolver or 20 with the MP5 and shows normal damage feedback. Repeat from the front and confirm shots into the raised shield are blocked. Keep the test soldier's facing fixed so the front and back are clear.
7. Stand within reach of the soldier for 5 seconds while it guards. Break its guard and wait for it to recover. It stays in place except for the yank and never attacks in either state.

## Edge cases and tuning

- Start with a 2-second guard-break window. Keep the duration tunable and revisit recovery after playtesting the revolver and SMG.
- Shots that hit the raised shield stop there and show a distinct block cue. A shot that reaches the unshielded back deals damage even while guard is up.
- A valid yank opens the shield even if an obstacle cuts its displacement short. A rejected cast leaves the shield closed.

## Examples

- Break guard, land one shot, wait until the shield is up, then shoot it again from the front. The second shot shows the block cue and HP stays at 60 after the first revolver hit. On the next opening, two more revolver hits finish the encounter.

## Out of scope

Boss behavior, optional object-pull improvements, ammo and magazines, and final art, sound or animation.

## Context for the agent

Use the guard-up fixture as the playable soldier and the guard-broken pose as a visual reference. Shield guard owns vulnerability and HP. Route confirmed shots through its guard check before emitting normal damage feedback. Reuse the enemy-yank result without changing ordinary firearm soldier HP or attack behavior. Preserve the existing pickup, traversal, weapon and checkpoint behavior.
