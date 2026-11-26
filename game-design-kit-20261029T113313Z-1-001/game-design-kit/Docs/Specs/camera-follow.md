# Spec — Side-on camera follow

## Goal

Keep Token and nearby terrain readable as the player moves across Kroskow. The camera supports deliberate traversal and gives the player a stable view for lining up jumps, as part of the traversal and combat loop in [HLD.md](../HLD.md).

## Acceptance criteria

Use the **Tests and Placeholders** scene. These are proposed first-pass tuning targets. Measure Token using the center of the player capsule.

1. Enter Play Mode at the normal spawn. The camera faces the gameplay plane squarely, with a fixed orthographic size of 5. Token starts within 5 percentage points of horizontal center and about 23% of the screen height from the bottom. The floor is about 13% from the bottom.
2. From the normal spawn, hold D for 1 second on the movement runway. The camera pans right and Token stays within the middle 60% of the view horizontally. Repeat from spawn with A and expect the same behavior to the left.
3. While running right on clear ground, switch directly from D to A. Within 0.5 seconds the camera is panning left, with Token still within the middle 60% of the view horizontally.
4. From the normal spawn, tap Space once without horizontal input. During the ordinary jump and landing, camera travel stays within 0.5 Unity units vertically and the full capsule stays visible.
5. Start Token on the upper landing in the rope-climb bay, with the camera settled. Walk off the edge to the shaft floor. The camera pans down far enough to keep the full player capsule in view. Use a temporary starting position for the check and restore the normal spawn afterward.

## Edge cases

- A simultaneous sideways jump uses the same horizontal follow and vertical dead zone as the separate inputs.
- A continued fall below the vertical dead zone moves the camera vertically. A lower framing limit keeps the capsule in view during a drop.
- At the start of Play Mode, the camera frames the player immediately so tests can begin at a different bay without waiting for it to pan across the scene.
- The same composer follows Token across the bays, framing his center at about 23% of screen height from the bottom at spawn. The shaft anchor remains visible from the lower landing.

## Examples

- The 20% vertical dead zone spans 2 units at orthographic size 5. A standing jump rises slightly past the dead zone and produces a small camera adjustment.
- The climb bay's upper landing is 3.7 units above the floor. Walking off it exceeds the initial dead zone and tests vertical follow with the current movement controller.

## Out of scope

Look-ahead, aim-driven framing, zoom changes, level bounds, boss cameras, checkpoint snap behavior, and tuning for swings or climbing once those mechanics are playable.

## Context for the agent

Use Cinemachine 3 with one Cinemachine Camera targeting Token, a Position Composer for follow and framing, and a Cinemachine Brain on the existing rendering camera. Cinemachine owns camera position. The player controller owns player movement. Keep the camera orientation fixed and tune the horizontal and vertical damping in the Inspector. Use the existing [movement and jumping spec](movement-and-jumping.md) for the runway and jump baseline.
