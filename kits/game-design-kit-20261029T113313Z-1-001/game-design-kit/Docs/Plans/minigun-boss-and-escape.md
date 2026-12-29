# T07-C · Iron Warden combat

Approved after T07-A/B on assignment-04. Branch `ha04/t07-c-iron-warden-combat`. [Boss checks](../Specs/minigun-boss-and-escape.md) · [Route checks 11–12](../Specs/kroskow-route.md)

1. Checks 1, 2 and 7. Update MinigunBoss and PF_IronWarden. Verify 1.5/4/2.5 s, sight, blocked shots, remembered position and reacquisition in Edit Mode and both Play Mode arenas. After the T08-D2 preview, remove the original 32°/s runtime cap and update the tracking tests at gameplay integration.
2. Checks 3–6 and 8. Exercise armor events, damage, death, retry and state in Edit Mode. Check pull immunity and the gated exit in Play Mode.
3. Editor tooling requested with approval. In Play Mode open Tools → Cave of Gold → Development Menu. Toggle SMG, hook and enemy pull. Verify locking the equipped SMG returns to revolver and removing the hook also removes pull. Choose each checkpoint, verify spawn, health, retained unlocks and retry location. Stop Play Mode and check no scene changes. Exclude tools and accessors from builds.
