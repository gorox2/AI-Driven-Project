# Spec — HA04 design alignment

**HA04-02 · Task 1.10b · Local preparation approved with option A.** [Task plan](../Plans/ha04-design-alignment.md)

## Goal

Give the developer one short description of the intended escape and a backlog that shows what a player can already do, what changes for HA04 and what can wait.

## Acceptance criteria

1. **AC-01** — The [one-page HLD](../HLD.md) covers Token, the Windows game, controls, route, retries, victory, presentation and semester exclusions. Its required features and exclusions agree with the [backlog](../Backlog.md).
2. **AC-02** — Each feature has a MoSCoW priority, reason, S/M/L estimate and one approved Status value. A working mechanic and its planned replacement are distinguishable.
3. **AC-03** — Trace the car, street checkpoint, shield gate, SMG, optional tunnel rejoin, second checkpoint, boss and exit against the [route](kroskow-route.md). Preserve shooting while swinging, shield guard and boss pull immunity.
4. **AC-04** — Compare the planned damage, boss, UI and audiovisual changes with [production decisions](../AssetProduction.md) and [art direction](../ArtStyle.md). Keep unresolved tuning explicit.
5. **AC-05** — Map Phases 2–8 to dependencies and observable checks. Retain the Lesson 12 requirements, milestones, [source records](../AssetLog.md), character fallback and hook regression checks.
6. **AC-06** — Include a factual [Session 41 draft](../DevLog.md). Preserve earlier entries, resolve local links, check whitespace and show all five files including additions. Leave unrelated changes untouched.

## Edge cases and examples

- An existing SMG pickup stays implemented even though its presentation needs work. A licensed candidate still needs source and import checks.
- The current boss requires multiple openings. The target uses higher health. Keep earlier specs as baseline evidence until their own revision tasks.
- A pending balance value cannot become a default by example. Leave personal verification and time to the developer.

## Out of scope

No changes to gameplay specs, agent rules, assets, Unity, tooling or repository settings. Publication requires separate approval.
