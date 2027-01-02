# T09-A · Kroskow kit

Approved representative trial · 2026-12-29

## Goal

Make the street and first landing legible at gameplay distance. Follow Style K, CON-020 A and CON-004 A+C.

## Acceptance

1. Snap 1 m modules at unit scale using lower-left pivots. Fit the 8.8 × 3 m terrace with a 0.8 m end. Check continuous surfaces at y=0 and y=3.7 m. Keep pitched tiles and parapet behind the playable depth.
2. Compare the preview to Kroskow. Preserve the 0.75 × 1.28 × 3 m opening cover, the first climb anchor at (32.6, 7.8, 0), the other nine anchors and all sightlines. Use visual meshes only.
3. Review dry, subtly worn plaster, brick, stone, cobbles, painted trim and terracotta with shared URP materials. Check warm windows, shutters and door scale against 1.8 m Token and soldiers and the 2.1 m Warden at orthographic size 5.
4. Check imports, normals, pivots, material bindings and seams. Run all tests and check Console for new errors and warnings. Obtain developer approval of both views before further families.

## Scope

Preserve the route, gameplay, lighting and regression scene. Defer dressing, interiors, tunnel, bridge, backgrounds and final lighting. The residential trial is the baseline for the expansion.

## Trial status

The procedural preview uses the original opening cover and first anchor with a local origin at x=32 for the roof. The scene camera supplies the lens and orientation. The preview uses a separate key light and posed character prefabs. The trial demonstrates scale and alignment. Imported prefab checks, live traversal and developer approval remain pending.

## v03 review criteria

5. Orbit both sections in Blender. Inspect the perpendicular side walls, masonry returns, 220 mm window reveals, roof end caps and terrace thickness. Compare the visible sides from the gameplay camera. The building backs are open for inspection.
6. Check six shared albedo and normal pairs on plaster, exposed brick, stone, cobbles, timber and terracotta. Inspect dry highlights, texture repeat and legibility against the attached Eastern European reference. The six-metre plaster tile uses 1024 px maps. The other pairs use 512 px. Check irregular brick exposure across wall seams and curved clay tiles in eight overlapping courses. Use the approved residential trial as the visual baseline.

## Imported review

The developer approved v03 and delegated the imports. Saved prefabs passed the alignment, material, collider and camera checks. Play Mode review covered spawn and a staged rooftop position. The developer approved the residential trial and authorized expansion. Full traversal belongs to town assembly.

## Expansion · approved for production

7. In an isolated Kroskow Play Mode preview, pan past the car. Fit PF_Facade_B to the 7.2 × 5.2 m car-side building with a recessed shopfront and a clear path to the pickup. Verify the 6.5 m opposite building can use the same parts with a different opening layout.
8. Pan past the street fight at x=90. Fit PF_Facade_C to the 11 × 4.6 m façade. Check the arched stone surrounds and masonry against the residential family. Keep the street floor at y=0.6 m and the cover at 1.28 m high.
9. Frame the service climb. Fit PF_Facade_D to the 19.5 × 4.5 m rear wall. Check the flat 12.5 × 3 m roof at y=3.85 m. The service opening and trim must leave the climb, landing and anchor clear.
10. Check each assembly on the 1 m grid with adjustable ends and a maximum 1 mm seam error. Verify shared materials, dry surfaces, no new gameplay colliders, ten unchanged anchor positions and clear firing lanes. Capture one gameplay-camera view per family at orthographic size 5. Run the full suite and check the Console.

## Expansion review

The three saved prefabs were placed temporarily in Kroskow. Camera checks used staged positions at the car, the street fight and the service climb. The 6.5 m variant was fitted in memory. The 12.5 m roof used twelve full pieces and one half-width end. The façade spans and landing met the 1 mm seam limit. Three cover checks blocked the low ray and cleared the high ray in both configurations. All ten anchor positions matched. The developer approved all four façade families after the v02 roof correction. The kit is ready for town assembly.
