# Spec - Reference preservation

**HA04-05 / Task 2.1a / Option B approved for local work.** [Plan](../Plans/ha04-reference-preservation.md)

## Goal

Keep each design decision traceable to its original comparison sheet across sessions. A developer without the external drive can still identify the approved panel and its limits.

## Acceptance criteria

1. **AC-01** - Inspect 14 Codex comparison sheets, one full-size type study and the 12 named handoff records. Record source, availability and uncertainties for each.
2. **AC-02** - Copy available PNGs into the private external archive without overwriting files. Compare source and destination bytes, SHA-256, filename and dimensions. Preserve any differences between Library titles and delivered filenames.
3. **AC-03** - Give every sheet a unique CON identifier, a separate creative and recovery status, a panel decision, guidance and valid inventory IDs. Compare decisions with [ArtStyle](../ArtStyle.md) and the handoff.
4. **AC-04** - Verify local previews and relative paths. Make the text catalog, hashes and [asset log](../AssetLog.md) usable without that drive. Keep images and private Library URLs out of Git.
5. **AC-05** - Add a permanent preservation rule, preserve production source requirements, append [Session 44](../DevLog.md) and present the full scoped patch with an empty index and the original URP change intact.

## Edge cases and examples

If a source is unavailable, mark it Linked or Missing. Never substitute a different panel or invent its history. An archived study can be superseded. The approved launcher is CON-001 B. CON-016 is a character reference, not the future production anchor.

## Out of scope

No regeneration, design changes, modeling, production imports, Unity changes, LFS setup or publication.
