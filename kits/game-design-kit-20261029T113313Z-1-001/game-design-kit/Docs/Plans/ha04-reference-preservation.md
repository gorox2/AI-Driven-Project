# Plan - Reference preservation

**HA04-05 / Task 2.1a / Approved for local preparation.** [Spec](../Specs/ha04-reference-preservation.md)

One branch `art/ha04-reference-preservation` from `assignment-04` at `0c7a412` after PR #13. One eventual PR. Follow these steps in order.

| Step | Scope | Checks | Expected evidence |
|---|---|---|---|
| 1 | Docs/Specs and Docs/Plans for this task | AC-01 | Inspect the local studies and check each named Library entry against the private handoff. Resolve the full-size typography copy. |
| 2 | External ReferenceArchive | AC-02 | Copy originals into new version folders. Compare filenames, sizes, dimensions, hashes and original bytes. Report unavailable references. |
| 3 | External README.md, index.html and manifest.json | AC-03, AC-04 | Open each named sheet for inspection. Match each visual link to a verified file. Check selected panel labels, overrides and historical alternatives. |
| 4 | ArtSource/README.md, ArtSource/References/README.md, Docs/ArtStyle.md and Docs/AssetLog.md | AC-03, AC-04 | Resolve links and inventory IDs. Reconcile the portable catalog and per-file provenance rows with the external manifest. |
| 5 | AGENTS.md and Docs/DevLog.md | AC-05 | Check the archive rule, previous session text, untracked files, whitespace, private data exclusions, URP hash and empty index. Show the entire diff before staging. |

This task uses file and documentation checks. There are no Unity scene, Edit Mode or Play Mode changes. Developer verification and time precede commit approval. Push requires separate approval and the developer merges.
