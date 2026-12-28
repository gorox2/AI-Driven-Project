# T07-B · Rifle soldier combat

Approved for implementation after T07-A on assignment-04. [Spec](../Specs/firearm-soldier.md) · [Retry](../Specs/health-death-and-checkpoint-retry.md)

Use ha04/t07-b-rifle-combat. Update FirearmSoldier.cs, the nine rifle soldiers in both scenes and the linked acceptance checks. Keep the existing bay 06, bay 08 and Kroskow fixtures.

1. **Checks 1–3** — Run a clear attack, move during 0.45 s of tracking and dodge during the 1 s lock. Verify 15 HP damage on a hit and 1.5 s between shots. Place cover before and after lock to distinguish cancellation from a blocked shot.
2. **Checks 4–6** — Use both weapons. Confirm 3/5 hits to defeat, a fresh warning after interruption, continued damage and flashes during immunity, renewed interruption after expiry and commitment after lock until lethal damage.
3. **Check 7** — Interrupt one of two soldiers and verify independent firing. Retry with a locked or immune soldier and check full health, cleared state and a fresh interruptible warning.

Run Edit Mode tests and controlled combat checks. In Play Mode repeat the numbered checks, aim and fire both guns while swinging, and verify checkpoint protection and weapon retention.
