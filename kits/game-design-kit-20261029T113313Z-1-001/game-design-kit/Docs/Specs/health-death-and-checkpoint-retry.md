# Spec — Health, death and checkpoint retry

**HA02 · Session 25 · Design reviewed.** Numeric values are initial playtest settings.

## Goal

Let Token survive a few mistakes in combat and retry from a safe point with full health and a fresh encounter. Keep the hook and SMG he earned on the route. See [HLD](../HLD.md) and [Backlog](../Backlog.md).

## Acceptance criteria

1. **Damage.** Start at 6/6 HP on the health display. Take two confirmed firearm-soldier shots and see 5/6, then 4/6. Each hit flashes Token red for 0.25 seconds and briefly flashes the screen edges. Break line of sight during a warning or dodge the locked shot line while staying visible. Either case leaves HP unchanged.
2. **Death.** At 1/6 HP, take one more confirmed hit. HP reaches 0/6 and death feedback appears once. During the retry delay, movement, jump, hook, shooting, weapon switching and pickup input have no effect. Further hits cannot start another retry.
3. **Checkpoint and respawn.** Before activating a checkpoint, die and return to the initial test spawn. Then enter the checkpoint trigger at the bay 08 marker. Activate it at 4/6 HP and verify activation leaves HP at 4/6. On a lethal hit, automatically respawn at the active marker after 1 second with 6/6 HP, zero carried momentum, the hook detached and no stale aim or shot trace. Resume control with Token in frame. A confirmed soldier shot during the first second after respawn leaves HP at 6/6 and produces no damage feedback. The first confirmed shot after that window reduces HP to 5/6.
4. **Encounter reset.** In bay 08, shoot the retry soldier twice, then take lethal damage. After retry it again takes 3 hits to defeat. Defeat it, then enter the pit at 1 HP and verify it returns active at its start with 3 HP, no leftover warning or tracer, and a fresh 0.6-second warning before its next shot. Enter the bay with a bay 06 soldier already defeated and verify that soldier stays defeated after a bay 08 retry.
5. **Unlock retention.** Activate the bay 08 checkpoint, collect the real hook and SMG pickups with E, then return without reactivating the marker and die. Use controlled repositioning in Play Mode if needed to test pickup order. Equip the SMG before dying. After retry, the SMG is still equipped, both markers stay collected, 2 selects the SMG, 1 selects the revolver and a fresh airborne right-click on an eligible anchor still attaches. Repeat with neither pickup collected and verify both remain locked and collectible.
6. **Control recovery.** In a controlled lethal-hit test while swinging and firing the SMG, verify death clears the rope and firing state. Hold both mouse buttons through respawn and verify neither starts until pressed again. Then check normal movement and jump, rooftop swinging with independent aim/fire, shaft climb and exit, and manual weapon switching using the current Cinemachine framing.

7. **Nonlethal pit recovery.** Enter the bay 08 pit at 4/6 HP. Take exactly 1 damage with the normal damage feedback and return to the designated safe ground beside the pit at 3/6 HP. Stop the fall and clear any rope attachment. The active checkpoint and soldier state stay as they were. Enter at 1/6 HP and verify the full death and checkpoint retry instead.

## Edge cases and tuning

- Use 6 max HP and 1 damage per confirmed soldier shot or pit entry for the first playtest so the encounter is easy to get through. Count the pit once per fall. During the respawn grace period, a pit entry still returns Token to safe ground, and soldier shots and pit entry cost no HP.
- Death triggers one automatic retry after a short pause. If lethal events coincide, run one death transition and one reset.
- Reset only the encounter assigned to the active checkpoint. Bay 08 uses a dedicated soldier and a safe spawn outside its initial line of sight. Keep the collected hook and SMG, including pickups collected after checkpoint activation, and keep the weapon equipped at death. Final route checkpoint placement remains open.

## Examples

- At 1/6 HP, fall into the pit after defeating the retry soldier. One second later Token is at the checkpoint with 6/6 HP, the soldier is back at 3 HP, and any collected unlocks are usable.

## Out of scope

Object pulling and ammo/magazines remain Could items. Enemy pulling, shield guard, boss integration, final checkpoint placement and final presentation are separate work.

## Context for the agent

In **Tests and Placeholders**, bay 08 has **Checkpoint approach**, **Checkpoint and respawn marker**, **Death hazard pit landing** and **Checkpoint exit**. The marker and pit are graybox fixtures. The working firearm soldiers are in bay 06.

A confirmed FirearmSoldier raycast calls Token's ShotTarget.ReceiveHit, which flashes the renderer and emits Hit. Check whether Token can take damage before triggering ShotTarget feedback so hits during grace leave both feedback and HP unchanged. Keep health and the death transition on Token, checkpoint selection and the retry on a coordinator, and soldier health and attack reset on the soldier. Soldier HP initializes in Awake, so re-enabling a defeated soldier alone will leave its HP depleted. Reset both HP and transient attack state explicitly. Reuse the same Token instance so HookSwing.HasHook and PlayerWeapons.HasSmg survive, and keep the pickup state and current Cinemachine tuning.
