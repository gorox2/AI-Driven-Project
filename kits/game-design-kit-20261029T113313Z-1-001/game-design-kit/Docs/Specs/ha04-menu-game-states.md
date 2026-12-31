# T10-B/C · Menus and game states

Approved. Connect the [Kroskow run](kroskow-route.md) from launch to escape using [Phase 1](../Phase1Decisions.md) and the [HUD](ha04-gameplay-hud.md).

## Acceptance criteria

1. Launch Windows. Check left title and actions, stationary Token on the right, ivory text, brass compass selection and scrollable Credits with all required notices. Play twice rapidly and check one fresh Kroskow run. Quit exits the build.
2. Press Escape while moving, aiming, firing and swinging. Check translucent navy, frozen simulation, visible pointer and menu-only input. Escape or Resume restores the run. Main Menu asks for confirmation. Continue Playing resumes. Confirming returns to title.
3. From either menu adjust master, music and SFX. Restart and check saved values. Apply a supported size and fullscreen mode. Keep persists. Revert or 15 real-time seconds without confirmation restores the preceding mode even while paused.
4. Die at spawn and after a checkpoint. Check one death pose and one-second fade to black, then Retry and Main Menu. Retry restores full health, grace, encounter, HUD and earned unlocks. Completed prompts stay dismissed. Tests and Placeholders retains automatic retry.
5. Cross the exit before defeating the Warden, then defeat him without crossing. Neither wins. Cross alive after defeat to see one victory fade, Escape from Kroskow — Mission Complete and Return to Main Menu.
6. Check all screens at 1920×1080, 1728×1080 and 2520×1080. Check keyboard and mouse navigation, readable text, no clipped actions, no overlapping states or new Console issues.

## Edge cases and examples

A lethal hit blocks pause and escape. A held menu click cannot fire or attach on resume. A pending display change rolls back on cancellation or leaving the screen. At zero time scale the display countdown still advances.

## Out of scope

Rebinding, audio production, effects, new illustrations and gameplay tuning. T11 consumes volume, pause and outcome signals.
