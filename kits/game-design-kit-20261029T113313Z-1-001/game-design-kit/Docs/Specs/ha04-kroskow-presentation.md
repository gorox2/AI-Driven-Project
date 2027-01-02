# Kroskow presentation

Approved T09-D/E. Give Token's return to the car, checkpoint approach and escape distinct visual cues. [Route](kroskow-route.md) · [Phase 1](../Phase1Decisions.md)

## Acceptance criteria

1. Walk to the sedan and press E within 1.5 m of the marker. Collect the launcher once. After the dead-end reminder the case is empty and the roof remains reachable.
2. Cross each checkpoint at reduced health. See the brass lantern pulse and stay lit without healing. Retry and check the same destination, restored health and retained equipment.
3. Pass the truck, shield gate and bridge cover. Check clear shots over cover, blocked shots through it, SMG access and all ten anchors. No new colliders.
4. Pan 10 m in either direction across streets, roofs and ravine. Near, middle and far layers move 6, 3 and 1 m respectively across the screen opposite the pan. Repeat at both retries. Equal camera positions give equal layer positions. No seams or jumps.
5. Review the size 5 gameplay camera at the car, street, roof, tunnel and bridge. See the clock tower early, both landmarks from above and the fortress near escape. Keep actors, weapons, ledges and anchors clear in dry blue hour with warm tunnel accents.
6. Compare frame timing and Console with baseline. Run the 27 Edit Mode tests and staged Play Mode checks. Obtain combined developer visual approval.

## boundaries

The existing pickup and health components own progression. Cinemachine owns framing. Render the procedural town and ravine in Cycles for the approved layered backgrounds. Defer gameplay, audio, UI, combat effects and animation changes.

## Agent checks · 2026-12-30

1. Staged E before and after the reminder. The marker and launcher disappeared on collection, leaving the case.
2. Both triggers lit their lanterns at 70 HP. Forced retry restored 100 HP at x=143.2 and 248.6 with the hook retained.
3. Matched 269 surface probes, three cover checks, four access checks, SMG collection and ten grapple attachments and releases. Crossed both routes, climbed, swung, checked boss cover and escaped.
4. Ten rendered camera positions matched the three offsets within 1 mm, including returns to both checkpoint positions.
5. Captured eight Main Camera views. Static town meshes lack UV2. Baked distant vertex colors, ambient lighting and selective local lights used for this pass. Lightmaps and probes pending.
6. Edit Mode 27/27. Opening samples 4.76 to 4.99 ms and 737 to 745 draw calls. Final Console zero errors and warnings. Developer review pending.

## Cycles revision

The developer rejected the flat silhouettes and first painted study, then approved the Cycles direction for Unity testing. Recheck 1–6 with the new layers. The first crossing should show both landmarks, the supported anchor and the valley through the gap. Check the bridge for clear silhouettes against the mist.

The revised scene passed the 27 Edit Mode tests, staged pickup and retry, ten camera offsets, 269 surface checks, ten anchor selections and attachments, three cover checks, four access checks and the finale route. Opening samples were about 10 ms and 760 draws in the Editor. The existing UDP messaging warning remained. Combined visual approval and performance review are pending.
