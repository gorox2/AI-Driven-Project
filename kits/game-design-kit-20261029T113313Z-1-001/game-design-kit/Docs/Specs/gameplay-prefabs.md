# Gameplay prefabs · Acceptance checklist

## Goal

Share reusable gameplay objects between the route and prototype while preserving level placement, interactions and retry behavior. [Plan](../Plans/gameplay-prefabs.md)

## Acceptance criteria

1. Reopen both scenes. In Kroskow and Tests and Placeholders respectively, verify prefab instances for 6/3 rifle soldiers, 2/1 shield soldiers, 1/1 Warden, 10/4 anchors, 1/2 hook pickups, 1/1 SMG pickups and 6/3 retry triggers. Compare names, transforms, active states, colliders, visuals and settings with the baseline.
2. Inspect all serialized references. Verify the same Token, gate, reminder, boss exit, checkpoint and recovery links. Check ordered anchor points, highlights, pull targets, gameplay controls and encounter lists. Confirm no missing references or duplicate objects.
3. In prototype bays 06–07 and the Kroskow street fights, verify rifle tracking for 0.45 s, a 1 s lock, 15 HP damage, cover, interruption and the 1.5 s interval. Pull a guard and verify its 2 s opening and gate behavior.
4. In both scenes, highlight, attach, climb, swing and fire while attached. Verify the nearest eligible anchor and the original range. In the boss arena, verify pull immunity, the attack cycle and the exit after defeat.
5. Collect the hook and SMG in both scenes. Verify the Kroskow reminder and prototype pull upgrade, marker visibility, pickup feedback and weapon selection.
6. Trigger a nonlethal fall and a checkpoint retry. Verify the original safe locations, 15 HP fall damage, full retry health, retained unlocks and only the assigned encounter resetting. Repeat at the boss checkpoint.

## Edge cases

Preserve scene-specific guard collision, prototype labels, pickup visibility and checkpoint lists. Keep Token bindings and destinations on instances.

## Examples

The Kroskow street checkpoint resets its two rifle soldiers and two guards. The boss checkpoint resets the Warden.

## Out of scope

Combat tuning, new art, route changes and gameplay redesign.
