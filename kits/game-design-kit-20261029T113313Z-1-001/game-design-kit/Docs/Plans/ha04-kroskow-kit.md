# T09-A · [Kroskow kit](../Specs/ha04-kroskow-kit.md)

Approved 2026-12-29 · ha04/t09-a-kroskow-kit from assignment-04 at 6d57a6c

1. ENV-01/03 · Generate metre-scale FBX parts using Tools/Blender and retain editable sources under ArtSource/Environments/Kroskow. Check bounds, pivots, topology and reimport. Assemble one residential street and terrace with an adjustable end (1–2).
2. Developer copies the selected files into Assets/Art/Environments/Shared and applies the handbook settings. Verify imports, bind shared URP materials and assemble PF_Facade_A for isolated review using Unity CLI (1–4).
3. Run Edit Mode and Play Mode suites and compare Console output. Manually review street and roof with the actual gameplay camera and character prefabs. Stop for developer approval (3–4).

No external assets or paid generation. Record files in AssetLog and checks in DevLog.

## Review · 2026-12-29

- Blender 5.2.2 validated 11 modules. Unity 6000.3.28f1 saved nine URP materials and rendered Street.png and Roof.png from temporary meshes using the Kroskow camera. Source and images are in ArtSource/Environments/Kroskow/Trial/v01.

## v03 · Square returns and weathering

Developer approved v03 for Unity review. The production source is ArtSource/Environments/Kroskow/Trial/v03. Kroskow-Assembly.blend contains both editable sections and packed maps. Compare the two oblique views with Street.png and Roof.png. The Unity preview loads six temporary mapped materials and uses the original camera settings.

1. Regenerate into a fresh directory. Run `python Tools/Blender/kroskow_textures.py ../KroskowNew/Textures`, then `D:/Blender/blender.exe -b --factory-startup --python-exit-code 1 -P Tools/Blender/build_kroskow.py -- ../KroskowNew`.
2. With developer authorization, the agent imported the 20 SM_*.fbx and 12 Textures/*.png files into Assets/Art/Environments/Shared. Use metre scale, imported normals, tangents, readable meshes for review, named slots and no generated colliders or animation. Use sRGB albedo and Normal Map import type for normals, repeat wrapping, mipmaps and bilinear filtering.
3. Run `unity command script eval --file ../Tools/Unity/Kroskow/Materials.cs --project-path AI_Driven_CaveOfGold` to bind maps, then run the same command with Preview.cs to verify imports, save PF_Facade_A and PF_FirstRoof with shared UV-offset mesh subassets and capture FBX views. Compare against the trial and rerun tests.

## Play Mode comparison

The live Main Camera rendered the approved street at spawn and the rooftop at x=36, using the original camera offset from Token. The camera and Token were temporarily translated together for the rooftop frame. Both sections used temporary meshes and six texture pairs. The start boundary, car-side building, floor and first roof placeholder renderers were hidden for the comparison. Their colliders stayed active.

The second pass used a cooler key, soft shadows, warm emission, a muted roof and a temporary URP volume with mild contrast and bloom. The window highlights competed with Token and his outline blended with the tiles. Keep both issues open for the lighting pass. The captures are in KroskowGameReview beside the checkout.

## Imported prefab checks

The approved v03 import is complete. The FBX roots require a half-turn around Unity Y in addition to the authored rotation. Both saved prefabs use the nine shared URP materials, including six texture pairs. The street spans 24 m at y=0. The first landing spans 8.8 m at y=3.7. Both have seam errors below 0.001 mm and zero added colliders.

The live Main Camera replay used PF_Facade_A at the origin and PF_FirstRoof at x=32. KroskowImportedReview beside the checkout contains the comparisons. The main scene returned to a clean state. Developer approved the remaining three families.

## Expansion · approved 2026-12-29

T09-A continues on ha04/t09-a-kroskow-kit. Dependency is the imported v03 residential kit. Reuse its 20 modules, nine URP materials and six texture pairs. Keep the new inventory to four reusable parts.

| Task | Target | Additions | Review |
|---|---|---|---|
| T09-A.1 | PF_Facade_B | One 3 m shopfront bay with a recessed door and divided display glazing. Reuse the upper floor, roof and side walls. | Check 7 at the car. |
| T09-A.2 | PF_Facade_C | One arched stone surround over the existing window. Reuse stone blocks, cornices and a stone-facing material assignment. | Check 8 at the street fight. |
| T09-A.3 | PF_Facade_D | One 3 m industrial opening with steel framing and a 1 m flat roof edge. Reuse brick, pipe, stone, landing and trim. | Check 9 at the service court. |
| T09-A.4 | Shared validation | Fit fractional ends to the measured spans. Save the three prefabs separately. Compare against the original route through temporary placements. | Check 10, then developer visual review. |

Keep new editable source versions under ArtSource/Environments/Kroskow and use the existing Blender and Unity tools. Store new modules in Assets/Art/Environments/Shared and prefabs in Assets/Art/Environments/Kroskow. Record actual files in AssetLog and the session in DevLog. The developer reviews the three views before town assembly.

### Batch review

The four modules and three prefabs are in Unity. Editable sources and placements are in ArtSource/Environments/Kroskow/Expansion/v02. Build the four modules in a fresh directory with `D:/Blender/blender.exe -b --factory-startup --python-exit-code 1 -P Tools/Blender/build_kroskow.py -- --expansion ../KroskowExpansionNew`. The generator uses the v03 maps. Run Expansion.cs in Edit Mode to assemble the imported modules. Run ExpansionReview.cs in Kroskow Play Mode to capture the three views into KroskowFamilyReview beside the checkout. The review hides the corresponding placeholder renderers and restores them after capture. The developer approved the façades after reviewing the corrected roof.

The v02 cap correction separates the top trim from the stone and seats the coping on the rear wall. The 12.5 × 3 m landing stays at y=3.85 m. The overhead inspection is in KroskowFamilyReview/Industrial-Roof-Check.png beside the checkout.

## T09-A closeout · 2026-12-29

The approved kit contains 24 FBX modules, nine shared URP materials, twelve texture maps, two UV assets and five prefabs. The saved Kroskow scene matches the baseline. The three expansion views are staged checks. Town assembly and full traversal remain separate work.
