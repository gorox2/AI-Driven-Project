# T09-B · Kroskow streets and rooftops

Approved for implementation · 2026-12-29

## Goal

Make the playable town readable at the existing camera scale. Use [the approved kit](ha04-kroskow-kit.md) and preserve the [route](kroskow-route.md). The scene owns collision and progression. Architecture supplies visuals only.

## Acceptance in Kroskow

1. Start a fresh run. Walk to the dead end and return to the car. Check continuous cobbles at y=0 m, visible cover and hook pickup, and a clear view of Token between residential and commercial fronts.
2. Climb from the lower landing using the anchor at (32.6, 7.8, 0). Cross the two gaps. Check the 3 m deep decks at y=3.7 m and retry a missed swing from the catch floor. Compare each deck edge and seam to collision within 1 mm.
3. Fight along the historic street at y=0.6 m. Check that cover blocks low shots and permits clear shots above it. Climb through the interior and shoot while swinging. The rope stays attached when aiming away.
4. Retry from the street checkpoint. Defeat the shield soldier, pass the gate and collect the SMG. Climb the service court to y=3.85 m and swing to the upper street. Check the optional tunnel and rejoin.
5. Retry from the second checkpoint and reach the arena. Compare all ten anchor positions and approach clearance with the baseline, including both arena anchors. Check the camera at both ends of each crossing for blocked actors or misleading edges.
6. Review the four families together in the orthographic size 5 gameplay camera. Check for overlapping surfaces, missing materials, new colliders and new Console errors or warnings. Obtain developer visual approval.

## Scope

Street and roof assembly through the boss approach. Defer tunnel and bridge construction, props, skyline, lighting and gameplay changes.

## Staged checks · 2026-12-29

1. Opening walk and car interaction passed after the dead-end reminder. Reviewed the opening and car frames.
2. All 269 surface probes matched collision. Maximum strip error was 0.008 mm. The first missed swing triggered recovery.
3. Three street covers blocked the low ray and cleared the high ray. The interior and rooftop walks passed.
4. The street trigger, SMG interaction, service roof walk and tunnel clearance passed.
5. The boss checkpoint trigger passed. All ten anchors accepted attachment and release from staged airborne positions.
6. The assembly added no colliders. All 27 Edit Mode tests passed. No new Console errors or warnings.

## Developer review

The developer approved the town visuals for the current pass and confirmed through playtesting that gameplay is preserved.

Criteria 3–5 passed in developer playtesting. The developer checked shooting while swinging, the shield encounter, the tunnel rejoin, full crossings and retries at both checkpoints.
