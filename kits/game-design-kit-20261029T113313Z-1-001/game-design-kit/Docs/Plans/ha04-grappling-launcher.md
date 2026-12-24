# Plan — Procedural grappling launcher

[HA04-06 spec](../Specs/ha04-grappling-launcher.md) · Approved for local production in Session 45. One branch `art/ha04-grappling-launcher` from `assignment-04` at `5aa7c6f`. One PR. Depends on 2.1, 2.1a and the approved CON-001 B design.

| Step | Scope and dependency | Criteria | Evidence before advancing |
|---|---|---|---|
| 1 | Record the nine decisions in this spec and plan | 1–4 | Compare against the archive and Session 45. Keep the original private. |
| 2 | After 1, Tools/Blender/generate_launcher.py and README.md | 1–2 | Run in a clean background process. Measure bounds, inspect temporary arm, markers, separate hook and side views. Stop for developer blockout review. |
| 3 | After silhouette approval, detail geometry and test wrist poses | 2–3 | Inspect clearance and topology, detach and reseat hook, compare against B. Stop for model approval before cleanup. |
| 4 | After geometry approval, refine materials, UVs and normals | 4 | Compare checker, wireframe, material and distance views. Review finish before export. |
| 5 | After finish approval, Tools/Blender/validate_launcher.py and approved ArtSource/Equipment/Grapple milestones | 5 | Run separate FBX round trips using the shared pipeline. Report measured errors and file sizes. |
| 5a | Developer-approved texture bake after 5, Tools/Blender/bake_launcher.py and versioned maps | 4–6 | Test combined UVs for overlaps, match the FBX layouts, bake the approved material graphs and inspect the saved PNGs on the reimported meshes. |
| 5b | Approved one-time Unity import of five files under Assets/Art/Equipment/Grapple and shared M_Grapple.mat | 1–6 | Inspect URP appearance, settings, scale and orientation. Move and reseat the independent hook in an isolated Editor preview. |
| 6 | Throughout and after 5, Docs/DevLog.md, AssetLog.md and any agreed ArtStyle.md or AssetProduction.md updates | 6 | Log each retained asset when added. Verify rights, source mapping, developer verification and time, full diff, unchanged URP hash and empty index. |

Use Blender checks for the model. Report Unity compile, tests and Console separately at task handoff. No new Unity fixtures or Play Mode changes here. Actual rig and gameplay checks belong to integration. Run local review before requesting separate commit and push approvals. Developer merges.
