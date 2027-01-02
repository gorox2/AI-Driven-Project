# HA04 · Gameplay prefab conversion

Approved scope. [Acceptance checklist](../Specs/gameplay-prefabs.md) · [Kroskow route](kroskow-route.md)

Use ha04/gameplay-prefabs with the T07-B timing baseline. Keep the conversion separate from combat tuning. Save prefabs under Assets/_Game/Prefabs and update Kroskow and Tests and Placeholders through the Unity Editor.

1. **Checks 1–2** — Capture both scenes before conversion. Record component settings, transforms, references and ordered arrays. Convert actors and anchors in place. Preserve scene-specific geometry and labels as instance overrides.
2. **Checks 1–2, 5** — Extract pickup components and markers from their scene containers. Reconnect Token's gameplay controls and the car reminder. Convert checkpoint and recovery triggers. Retain each destination, encounter and gate assignment.
3. **Checks 1–6** — Save and reopen both scenes. Compare with the baseline, inspect the prefab assets and run Edit Mode tests. Exercise the numbered gameplay checks in Play Mode. Record results and remaining playtests in DevLog.

Keep route geometry, tutorial fixtures and the exit scene-owned. No gameplay script changes or new art.
