# T11-A · Audio production and integration

Approved 2026-12-31. Make traversal, threats and progress audible from the title through escape. Music, UI, ambience, gameplay cues and heartbeat are required. The T11-A approval replaces the earlier ambient-only title and single-loop score.

## Acceptance criteria and consolidated listening test

Use the Windows player with all three sliders at 100%. Follow the [Kroskow route](kroskow-route.md). Check each sound against the action, listening for clicks at loops, masking and continued playback after a reset.

1. **Title and settings.** Listen through the 30.4 s title loop. Move the pointer rapidly across buttons, select Settings, adjust each slider and cancel. Hear short, bounded brass cues. Master controls everything, Music controls score and endings, SFX controls UI, ambience and action. Set values, restart and confirm persistence. Restore the initial mix.
2. **Street.** Start a run. Hear the quieter town and 27.52 s exploration loop. Run, jump and land. Listen for contacts, effort and a distinct landing. Aim and fire the Python. The rifle's preparation should precede the shot. Interrupt it during tracking, then let another shot fire. Combat music should rise during the encounter and settle after it.
3. **Traversal.** Press E at the car. Hear one pickup cue. Jump and hold right mouse on an anchor, climb with W and release. Hear launch, contact, moving rope and retraction. Miss a swing and check recovery. Pause during another swing. The rope and gameplay stop, music falls to 30% of its current setting, and UI remains audible. Resume without a new music start.
4. **Progression.** Pass the first lantern and pull unlock. Hear a single cue for each. Shoot the raised shield, pull the guard and shoot the exposed body. Check metallic block, guard break, pain, death and gate. Collect the MP5 with E, equip with 2 and hold fire. Check the switch and shorter reports with at most two simultaneous copies.
5. **Health and retry.** Take hits down to 25 HP or below. Hear the quiet heartbeat. Die and check the heartbeat, weapon and rope stop. Listen for the descending cue within the one-second fade. Select Retry. Confirm full health, a single retry cue, no repeated unlock and no old loops.
6. **Environment.** Compare street, roofs, service tunnel and the forested ravine. Hear more wind above street level, quieter enclosed air inside the tunnel and stronger wind on the bridge. The ambience should change smoothly on both paths and after checkpoint retry.
7. **Warden.** Cross the second lantern, enter range and step into sight. Hear the distinct boss score, 1.5 s spin-up, sustained reports at 0.45 s intervals during the four-second burst, then spin-down. Break armor at 30% HP. The attack continues. Kill the Warden mid-burst and check firing ends, death and gate sound once, and exploration returns.
8. **Escape.** Cross the exit alive. Hear one ascending cue within three seconds. Return to title. Check a single menu loop and no lingering combat, ambience or victory audio. Confirm dialogue-free feedback and readable weapon, traversal and threat cues throughout.

## Edge cases and examples

Listening revision. Jump once and listen for a short male grunt followed by a quieter exhale. Fire into empty sky and listen for the report and its brief reflections. A metallic ring belongs only to a separate impact. Check the hook for a mechanical launch, click at contact, cable friction under tension and a ratcheting return. Further surface sound work is outside this pass.

At 26 HP the heartbeat is silent. At 25 HP it runs until recovery, defeat or reset. Rapid fire caps repetitions per clip. A shared music motif links the four states. A three-second combat hold prevents switching between consecutive attacks. The Warden takes priority in range. Pausing preserves the active track and suspends environmental playback.

## Scope and ownership

GameAudio owns playback and reads gameplay events and states. MenuSettings owns stored values. GameMenu owns pause and outcomes. The audio pass includes restoring the disabled car pickup for its existing interaction. Gameplay tuning, effects, animation changes and extra variations are outside scope.
