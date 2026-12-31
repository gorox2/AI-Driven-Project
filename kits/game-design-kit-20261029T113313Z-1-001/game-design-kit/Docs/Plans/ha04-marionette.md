# Draft — [Marionette agent support](../Specs/ha04-marionette.md)

## M01 — Verify and document the installed workflow

Requires developer approval, Blender with licensed Marionette and a readable local soldier fixture. Use a separate worktree on `ha04/marionette-skill` from updated `assignment-04`. Leave the military branch and its uncommitted work intact. Keep disposable files outside Git and Unity.

Deliver the spec and plan, `.agents/skills/marionette/SKILL.md` and reference, a short AGENTS.md pointer and a DevLog draft. Mirror the skill into the parent workspace discovery directory if required. Keep a Blender helper only for repeatable, verified checks.

1. **AC1** Validate metadata and links, inspect fresh skill discovery and try posing and Choreography requests. Expect correct routing and no generation.
2. **AC2–3** Probe registered RNA offline with only Marionette enabled. Compare with installed definitions and vendor docs. On independent copies inspect joints before and after detection, test keying and an applicable pose operation, then compare saved Action data after reopening. Record failures, context and native fallback separately.
3. **AC4** Export one scratch Action and reimport into an empty Blender session. Check armature, no mesh, clip count, frame rate, duration and sampled motion. Compare existing Unity test import settings. Mark manual Avatar preview and gameplay-distance review pending unless observed.
4. **AC5** Compare before and after hashes and Git status. Expect only planned deliverables. Review the scoped diff locally before publication.

No Unity runtime code or production setup changes. Blender checks and skill discovery are the functional tests. Unity Edit Mode and Play Mode do not exercise the skill.
