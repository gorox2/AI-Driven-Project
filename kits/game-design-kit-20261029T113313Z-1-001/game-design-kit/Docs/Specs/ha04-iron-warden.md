# T08-D1 · Iron Warden visual assembly

## Goal
Recognize the heavy bridge boss and read armor loss during sustained fire. Follow Style K, CON-003 A, CON-016 and Q96/223/233.

## Acceptance criteria
1. Check CHR-05 at rest. Boots to helmet measure 2.10 m. Reuse the soldier skeleton, weights, uniform and fictional insignia. Check bent elbows, shoulders and knees in a static brace.
2. At orthographic size 5, compare the same pose with CHR-06 chest, shoulder and thigh assemblies on, each off and all off. The helmet, continuous underlayer and backpack stay fitted. Smooth black armor, minigun and pack retain edge highlights. Label the states Intact and Armor removed. The latter hides the chest, shoulders and both sets of front and rear thigh shells with their straps and buckles. The narrow crimson visor can go dark independently.
3. Check WPN-04/05. Both hands meet their grips. Six exposed barrels turn together around the firing axis while the housing stays fixed. Muzzle centers on the forward end. A curved belt connects the pack to the receiver. Fixed fit is acceptable for the brace.
4. After Blender approval, inspect a separate Humanoid visual prefab in Unity with URP materials, modular attachments and forward +Z muzzle. Repeat checks 1–3 at gameplay distance. Verify ordinary assets unchanged, Edit Mode results and Console delta.

## Edge cases and examples
Hide either shoulder alone, then remove the other shoulder, chest and thigh assemblies. No exposed holes or floating hardware. Restore the entire set without moving the gun. Measure height standing, allowing the braced pose to lower the head.

## Out of scope
Gameplay prefab, [combat](minigun-boss-and-escape.md), runtime armor break, spin, indicators, effects, audio and animation. Choreography is developer-only.

## Unity preview
Instantiate Assets/Art/Characters/Shared/PF_IronWardenVisual.prefab in isolation. It reuses SK_Soldier at uniform scale with the ordinary headgear disabled. The saved prefab is neutral. Apply the static pose from export_iron_warden.py fit.txt and both hand shapes at 100% for the brace comparison. Use the Kroskow key and orthographic size 5 at 1080p. Disable Chest, ShoulderL, ShoulderR, ThighL and ThighR for Armor removed. Retain Underplate, WardenHelmet, Visor, Pack, limb guards and gun. BarrelAssembly spins on local +Z under Minigun. Muzzle stays fixed. The belt only fits this pose. For the future visor blackout, disable the separate Visor renderer to reveal the dark faceplate. The approved material uses crimson base color with emission disabled. The visual contains no death or armor-break behavior.

## T08-D2 · AN-06 animation acceptance
1. At 30 fps play Brace (1–91), SpinUp (1–46), Fire (1–31, four cycles), Recover (1–76) and return to Brace. Only Brace and Fire loop. Use the same planted root, hand poses and inlet contact across transitions. Check both grips, barrel clearance and shoulder, hip, knee and elbow deformation with armor intact and removed.
2. Play Death v02 (1–106) from the firing brace. Raise the gaze, lower the muzzle, soften the knees and lean back and to his left. Hold from 19 to 49. Drop to both knees at 65 and start the forward fall at 68. Release the left grip at 68, roll the gun with the right hand and release the right grip at impact on 89. Black out the visor at impact. Keep the ammunition belt visible from pack to receiver throughout. Keep the helmet on. Preview equipment separately. Later gameplay cancels on lethal damage immediately in any phase, blending from the current pose without waiting for a marker.
3. Verify in-place Humanoid playback at gameplay scale in isolated Unity previews after Blender approval. Confirm the matching avatar, grip shapes, muzzle and independent barrel axis, loops, Edit Mode XML and Console delta. Obtain developer visual approval.
4. Leave configurable 1.5/4/2.5 s timing, 32°/s tracking, damage and release logic to gameplay. No baked tracking, armor-break Action or interruption on nonlethal hits. Defer additive hit feedback.

### Unity playback handoff
Use the five standalone AN_Warden clips in Art/Characters/IronWarden/Animations with the shared Soldier avatar on PF_IronWardenVisual. Disable root motion and foot IK for the reference playback. Use a single mixer. Both Face grip curves hold at 100%. In Death the support and rear shapes open over four frames starting at 68 and 89 respectively (frame 1 is time zero). Death starts in the firing pose. Blend from other phases during later integration.
The isolated review temporarily held the gun at its impact transform, hid the visor and posed a copy of the belt from the Blender link path between BeltOutlet and BeltInlet. These cues are absent from the standalone body clips. The unchanged prefab alone still has a hand-mounted gun, fixed belt and visible visor.

### Deferred after Unity review
- Death v02. The developer observed that a foot stays planted during the collapse. Keep the current clips and imports. In a later animation pass, let the foot roll or lift naturally as weight transfers to the knees, then check the fall in both armor states without sliding or floor penetration.
- Approved [180° replay](../../../../../Tools/Unity/WardenTracking/README.md). Use the isolated stepping and arm IK as a reference when integrating live targets. The preview uses a prescribed crossing time.
- Gameplay integration check. The follow-up isolated preview rotated spine_01 after sampling SpinUp and Fire. Both armor states tracked a moving target at 60 Hz with a simulated 0.75 s sight gap both with the original 32°/s cap and with the new uncapped setting. Repeat with actual gameplay sight and shot resolution. Follow a moving target through both phases, including the first shot, loss of sight and reacquisition. Check capped tracking, both grips, muzzle alignment and belt continuity.

## T08-E2 · Gameplay acceptance

In Kroskow and Tests and Placeholders, use the [boss combat checks](minigun-boss-and-escape.md) with these additions.

1. Inspect the shared 2.10 m Warden at rest. Check Brace, no visible proxy geometry, no root motion and unchanged gameplay collider.
2. Acquire Token on either side and cross overhead in both directions. Check SpinUp, Fire and Recover against 1.5/4/2.5 s gameplay defaults. Track at up to 32°/s, including reacquisition. Keep both grips and belt fitted. Check the muzzle ray, cover and last visible point. Barrels accelerate, run and slow to rest.
3. Hit 300 HP or cross below it. Chest, both shoulders and both thigh assemblies fall once without colliders. Verify further hits leave the attack running.
4. Kill in each phase. Stop fire immediately. Death v02 opens the support grip at frame 68 and releases the gun with visor blackout at 89. Check the inert final pose, locked exit before defeat and escape after crossing.
5. Retry at the boss checkpoint. Verify full health, Brace, fitted gun, stopped barrels, lit visor, all five assemblies, rearmed break and locked exit.

6. Move behind the Warden while idle or recovering. Check a six-step 180° turn over 0.65 s with the gun lowered 16°. Change sides again and verify smooth reversal. On acquisition, finish turning and raise the gun during spin-up. Verify first-shot alignment and unchanged attack timing.

T11-B check 2. In both scenes, test either side at 1.25, 1.5, 2 and 3 m. Every shot traces forward. A contact inside the barrel uses the sight-to-contact segment for its warning and tracer. All 16 first-shot samples dealt 10 HP. The former backward tracer is corrected. [Visual effects checks](ha04-visual-effects.md)

Known visual issue from developer review: the elbow intersects the floor during Death v02. Leave it unchanged with the deferred foot correction.

MinigunBoss owns sight, direction, phases, damage and defeat. WardenVisual samples the five clips, applies the approved stepping and arm solve, and detaches from the disabled gameplay root during death. The 32°/s runtime decision supersedes the uncapped preview handoff. Keep the isolated replay unchanged.
