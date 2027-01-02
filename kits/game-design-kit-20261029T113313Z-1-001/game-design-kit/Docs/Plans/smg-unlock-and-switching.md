# T06-A · Player weapon mechanics

Approved for implementation on `ha04/t06-a-player-weapons` after T04. [Spec and numbered checks](../Specs/smg-unlock-and-switching.md). Q185 and Q187–192 apply. The developer confirmed animation-event readiness.

1. PlayerWeapons owns selection, switch state, trigger and notifications. TokenAnimation relays the clip event. Use the configured clip duration only as fallback without a clip. Edit Mode checks cover selection, held inputs, event and fallback paths (1, 4, 6–7, 9).
2. Play Mode in Tests and Placeholders and Kroskow covers pickup, cadence, traversal, retry and facing (1–6, 8–10). Check actual event timing with the later clip (7).
3. Record the shoulder holster as Should in production scope. Preserve assets, physics, HUD and existing unlocks.
