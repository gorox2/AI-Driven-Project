# HA04 combat, traversal and progression effects

## Goal
Read threats, cover and grapple opportunities while swinging and shooting through Kroskow. [Phase 1](../Phase1Decisions.md) · [VFX production](../AssetProduction.md) · [Style K](../ArtStyle.md)

## Acceptance criteria
1. Fire Python, MP5, rifle and minigun in Kroskow. Each shot has a distinct brief flash and light smoke. Local shadowless light is less frequent on automatic fire. Check one streak per shot for all four weapons. Python and MP5 use gold, rifle uses amber and minigun uses brighter amber. Move and fire while swinging. The streak follows the resolved shot, fades and stops at the first hit.
2. In bays 06–09, shoot cover, a raised shield, an exposed soldier and the Warden. Check temporary dust, metal sparks, restrained blood and armor hits. Shield blocks cost 0 HP. Misses produce no impact. Check the existing health trail and 25 HP pulse.
3. In bay 06, move across the rifle's sight. Crimson intensifies through 0.45 s tracking and 1 s lock. Cover before lock or an eligible interruption cancels it. Cover after lock stops the line and shot. Lethal hits clear it.
4. In bay 09 and Kroskow, watch the thicker crimson warning during 1.5 s spin-up. It ends at first fire. Verify 4 s of committed fire with tracking capped at 32°/s, then 2.5 s recovery. Test both sides at 1.25, 1.5, 2 and 3 m. No backward streak. A contact inside the barrel uses the forward sight-to-hit segment. Confirm 10 HP per unprotected hit and 0 through cover.
5. Cross 300 of 1,000 HP during fire. Sparks and smoke accompany the five armor releases and sound once. Keep firing through death. Verify impact, weapon release, blackout and no remaining attack. Retry restores the threshold and armor.
6. Approach the launcher. A four-point gold glint fades in and out. The MP5 is mounted on the passage wall. E within 1.5 m of either original pickup point removes its model and gives the existing notification and sound. Trigger the Kroskow pull tutorial or collect the bay 07 upgrade with E. Jump near an eligible anchor. The brass marker glows softly and brightens under the cursor. Aim at a pullable enemy. Only the hook symbol appears, with no ring or floating text. Check blocked and out-of-range targets, the 2 s shield exposure, rope, release and retraction. Warden stays immune.
7. Pass each lantern and check warm activation, 0.6 s pulse, notification and sound. Pause mid-effect, resume, die, retry and escape. Check frozen timing, restored encounter state, retained pickups and no stale effects. Inspect 1080p gameplay, frame timing and Console.

8. Compare two identical brass anchor markers. Seed 141 varies tint by up to 4% and smoothness by up to 0.06. Check that the same marker retains its appearance after retry. Replay a metal hit and confirm the existing 0.96–1.04 pitch range.

## Edge cases and ownership
The existing weapon, health, hook, pickup and checkpoint components own all gameplay. Presentation consumes resolved contacts and state changes. A blocked or protected hit never creates a blood burst. A retry clears transient feedback and resets shot counters.

## Examples
A minigun shot into cover ends at the cover. A shot into Token between the sight and muzzle still deals the existing damage.

## Out of scope
Persistent decals, casings, decorative atmosphere, audio changes, animation polish and lighting optimization.
