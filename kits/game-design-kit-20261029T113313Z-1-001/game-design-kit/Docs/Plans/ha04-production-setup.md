# Plan — Blender production setup

**HA04-04 · Task 2.1 · Approved for local validation.** [Spec](../Specs/ha04-production-setup.md)

One branch `workflow/ha04-production-setup` from `assignment-04` at `d96aad3` after PR #12. One eventual PR. Use the existing external-drive installation. Each step depends on the previous step.

| Step | Files | Criteria | Check and expected result |
|---|---|---|---|
| 1 | Docs/Specs/ha04-production-setup.md and Docs/Plans/ha04-production-setup.md | AC-01 | Verify base, launch Blender in background and identify Python and FBX support. |
| 2 | ArtSource/README.md and Tools/Blender/blender_common.py | AC-02, AC-05 | Separate immutable sources from working copies. Inspect scale, topology and transforms of the temporary fixture. |
| 3 | Tools/Blender/validate_pipeline.py | AC-02 through AC-04 | Run the documented command in a fresh output location. Expect a passing report, six views and matching geometry after clean import. Check failure handling. |
| 4 | Tools/Blender/README.md and Docs/DevLog.md | AC-04, AC-05 | Compare previews, record evidence and review the full patch including additions. Leave personal verification and duration to the developer. |

No scene or package changes. Unity Edit Mode and Play Mode coverage belongs to the integration task. Review before staging. Commit and push require separate approvals.
