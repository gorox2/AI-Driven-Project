# Soldier variants

## Goal
Read rifle aim and shield exposure at side-on gameplay scale using the shared 1.80 m soldier.

## Acceptance criteria
1. Inspect the WPN-03 source and texture. Verify CC0, wood stock and original hashes. The developer approved 15,282 equipped triangles for the rifle against the original 15,000 target. The shield assembly uses 16,862 against the 18,000 target.
2. Sample low ready, aim and return. Both hands stay on the rifle, the stock meets the shoulder and the muzzle follows the bore.
3. Sample guard, exposure and return. The 0.85 × 1.45 m shield covers the torso from the front, the free arm stays behind it and the tinted half visor leaves the lower face exposed. The opening reveals the torso for two seconds. Check floor and body clearance throughout.
4. After model approval, play the standalone clips on both visual prefabs in an isolated Unity preview. Verify the shared Humanoid, URP surfaces, equipment offsets and both facing directions at orthographic size 5. Check the Console, Edit Mode tests and developer visual approval.

## Edge cases
Check both hands during the raise, the lower shield corner during recovery and visor attachment during head motion. Use Soldier Jogging for locomotion.

## Examples
At 30 fps the shield study reaches full exposure at frame 21 and begins recovering after frame 81. The rifle study reaches aim at frame 23.

## Integration
Use PF_RifleSoldier with AN_Soldier_RifleGrip and PF_ShieldSoldier with AN_Soldier_GuardBreak. Both use SK_Soldier. The shield variant overrides the Face mesh with SK_ShieldFace to add ShieldGrip. Keep the clips on one animation mixer when switching to shared motions so grip weights reset. Tune RifleOffset, ShieldOffset and VisorOffset on their parent bones. Muzzle points along local +Z.

## Out of scope
Gameplay prefabs, controllers, combat changes, targeting, sound, VFX, Warden and minigun. Choreography is developer-only.
