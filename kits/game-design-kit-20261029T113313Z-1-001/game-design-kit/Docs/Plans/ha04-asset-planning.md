# Plan — HA04 asset planning

**HA04-01 · 1.10a · Approved for local preparation and review only.** [Spec](../Specs/ha04-asset-planning.md)

One task and one PR. Branch `docs/ha04-asset-planning` from verified `assignment-04` at `3f88d72`. Depends on Phase 0, consolidated review, sourcing decisions and the asset kit. No scene objects.

## Sequence and checks

Work in order. Each row depends on the preceding row. Paths are relative to this Docs directory.

| Step | Files | Spec checks | Reproduce and expect |
|---|---|---|---|
| 1 | Specs/ha04-asset-planning.md, Plans/ha04-asset-planning.md | AC-12 | Follow the reciprocal links. Confirm one branch, one task and all thirteen criteria mapped. |
| 2 | ArtStyle.md | AC-01–03 | Compare with ART-STYLE-template.md. Count six sections, check HEX roles, dimensions and exclusions, then find both versioned blocks and the prompt record format. |
| 3 | ArtStyle.md | AC-04–06 | Trace MainMenu through both paths in [Kroskow](../Specs/kroskow-route.md). Expand each filename group. Check priorities, paths, methods, sizes, dependencies and checks. Sum 4+2+6+2+3 images and 4+6 geometry attempts at 10 credits. |
| 4 | AssetProduction.md | AC-07, AC-09–10 | Walk through a new tool, a failed rig, a missing clip and a large source. Expect approval, rights, automation, recovery and no-cost checks before use. |
| 5 | AssetLog.md | AC-08–09, AC-11 | Compare with ASSET-LOG-template.md. Match each selected source to inventory IDs. Verify credit obligations and no invented acquisitions, dates or prompts. |
| 6 | DevLog.md | AC-12 | Compare with the session template. Confirm Session 39 unchanged, draft 40 appended, personal verification and time reserved for developer. |
| 7 | All six files | AC-11, AC-13 | Check relative links, tables, asset IDs and references. Compare selected models, deferred vehicles, launcher test and budget across documents. Inspect Git status and full diff including untracked files. Expect only the listed task changes, no whitespace errors and the original unstaged URP edit intact. |

## Verification boundaries

- **Static checks** — Run Git status, branch comparison, tracked whitespace check and new-file comparisons against an empty file. Include additions in full even before staging.
- **Manual review** — Developer reviews the complete diff, corrects the session record and supplies verification and time before publication.
- **Edit Mode and Play Mode** — No executable change, new test or fixture. Production checks in the handbook are future acceptance targets. Never carry forward historical test passes as current results.
- **Publication** — Review the complete task again after corrections. Commit and push each require explicit separate approval. The developer merges the PR into `assignment-04`.
