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
