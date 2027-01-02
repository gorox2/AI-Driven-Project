# Plan — Token base mesh

[HA04-08 spec](../Specs/ha04-token-meshy.md) · Approved · One PR from `art/ha04-token-meshy` to `assignment-04` at `22bf653`. Depends on HA04-07 and [REF-01 v02](../AssetLog.md#ref-01-submission).

## Free plan checks

Public rules checked 2026-12-24. The developer reported 110 available credits and received Meshy’s [training opt-out](https://help.meshy.ai/en/articles/15724182-is-meshy-safe-and-private-data-and-training-faq) confirmation effective 2026-12-24. The developer confirmed 10 downloads remaining this month. Check the live generation quote before spending credits. The developer runs one attempt and reviews it before any retry.

- [Web pricing](https://docs.meshy.ai/en/webapp/pricing) lists 10 credits per Meshy 6 Lite Image to 3D generation. [Free allowance](https://help.meshy.ai/en/articles/15696428-what-is-included-on-the-free-plan) is 100 credits and 10 untextured Lite downloads monthly, reset on the first at 00:00 UTC. Textured models require payment to download.
- At the reported balance and published rate, one attempt leaves 100 credits. Four total cost 40 and leave 70, including 60 reserved for emergencies and 10 unallocated. Keep the four-attempt cap. Even if each attempt requires one download, six downloads remain for emergencies. Recheck counters before each run. Stop on an upgrade prompt.
- [Meshy terms](https://www.meshy.ai/terms-of-use) assign Free output ownership to Meshy. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) allows editing, redistribution of source and commercial use with attribution. Credit Meshy, retain notices, link source and license, and identify edits in the register and shipped credits. Avoid community publication, which changes licensing.

## Steps after plan approval

| Step | Dependency and work | Criteria | Evidence |
|---|---|---|---|
| 1 | Verify account and license with developer. Record approved settings in Docs/ArtStyle.md. | 1–2 | Check opt-out, counters, model, untextured download eligibility and live quote. |
| 2 | After 1 and explicit approval, developer runs one generation. | 2–3 | Compare before and after credit counts. Inspect the rotating preview against the anchor and report defects before any retry. |
| 3 | After selection, download the original, preferably GLB if offered free. Inspect a copy in Blender. | 3–4 | Verify import, geometry and download count. Save original under `ArtSource/Characters/Token/Meshy/Originals/v01/` and compare hashes. Obtain developer model approval. |
| 4 | After 3, update Docs/AssetLog.md, ArtStyle.md and DevLog.md. | 1–4 | Reconcile attempts, actual charges, every retained file and attribution. Check diff and routine Unity tests separately. Developer adds verification and time before local review. |

No Unity asset edits, new Edit Mode fixtures or gameplay tests. Developer commits, pushes and merges. Open the PR only when authorized.
