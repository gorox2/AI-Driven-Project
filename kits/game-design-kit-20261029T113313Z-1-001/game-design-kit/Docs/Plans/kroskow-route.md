# Plan — Kroskow route

**HA03 · Approved by the developer.** Implementation is authorized for KR-01. [Route spec](../Specs/kroskow-route.md). The tasks follow stretches of the journey. When an ability is introduced, later stretches combine it with the abilities Token already has. Start each task from the latest merged `assignment-03` and use one branch and PR per task. Include this plan and the spec in KR-01.

## KR-01 · Opening street, car return, and roof access

- **Branch** `feature/kr-01-opening-and-hook`. **Depends on** approval of this spec and plan.
- **Expected changes** New Kroskow scene and metadata, normal spawn and follow camera, opening street with cover and ordinary firearm soldiers, dead-end reminder, reachable car on the return route, and the first rooftop climb. **Approved pickup order:** enable hook collection at the car only after Token reaches the dead end and delivers the reminder. Graybox the connections to the rest of the route so both passes through the opening are readable.
- **Manual check, spec 1** — From spawn, verify the starting weapon and locked abilities. Fight before acquiring the hook. Use cover to break aim, dodge another warned shot by moving, and land a revolver hit.
- **Manual check, spec 2** — Press E within 1.5 Unity units of the car before reaching the dead end. The hook stays uncollected. Reach the blocked roof and verify Token delivers the agreed line. Backtrack to the car and press E again within range to collect the hook. Return to the same wall and verify the reminder stays quiet.
- **Manual check, spec 3** — Climb to the roof. Miss a landing on a repeat attempt, recover, and reach the roof on retry.

## KR-02 · Rooftops and mixed approach to the shield gate

- **Branch** `feature/kr-02-roofs-and-street-approach`. **Depends on** KR-01.
- **Expected changes** Kroskow rooftop anchors, practical landings and fall recovery, the first swing-shot setup, and connected street and interior obstacles with continued combat. Add the street checkpoint location and its safe destination on the post-hook approach. KR-04 finishes the encounter reset assignments.
- **Manual check, spec 4** — Complete two traversal obstacles before the first swing-shot encounter. Verify the first required gap exceeds a normal jump and each swing has a reachable landing.
- **Manual check, spec 5** — From the rooftops, continue through a climb, swing, and grounded fight. Land a confirmed shot while attached to the original anchor, finish the crossing, and reach the shield approach.

## KR-03 · Shield introduction, gate, and SMG reward

- **Branch** `feature/kr-03-shield-tutorial-and-reward`. **Depends on** KR-02.
- **Expected changes** Kroskow shield encounter and passage gate, short cutscene, actionable tutorial pop-up, fixed progression trigger, and SMG pickup immediately beyond the gate. Grant enemy pull through the existing player hook state and keep the teaching presentation local to the route.
- **Manual check, spec 6** — Approach at a run with enemy pull locked. Check that Token slows to a stop, the camera eases toward the shield soldier and holds for about four seconds, and the shot crossfades back to Token. Verify that gameplay input stays locked during the vignette and until it fades out. Confirm with E and test clicking Continue in a fresh run. Verify that enemy pull is usable, the raised shield blocks a frontal shot, and a pull exposes the soldier.
- **Manual check, spec 7** — Try the gate before the soldier is defeated. Open it by defeating the soldier, collect the fixed SMG reward, and verify weapon switching with 1 and 2.

## KR-04 · Mixed route beyond the gate and street retry

- **Branch** `feature/kr-04-upper-route-and-retry`. **Depends on** KR-03.
- **Expected changes** Kroskow route from the SMG reward to the boss checkpoint approach, with more climbs, swings, grounded and airborne shooting, and both enemy types. Graybox the optional secret route and space for its later pickup. Finish street checkpoint reset assignments for the relevant firearm and shield encounters and the passage gate.
- **Manual check, spec 8** — Beyond the SMG reward, climb, swing, hit a target while swinging, fight ordinary soldiers, and use enemy pull against another shield soldier.
- **Manual check, spec 9** — Discover and traverse the secret detour, then repeat the route while skipping it. Both paths lead back to the same required route without bypassing progression.
- **Manual check, spec 10** — Activate the street checkpoint damaged. Clear the gate, equip the SMG, and die before the boss checkpoint. Verify a safe full-health respawn, reset fight and gate, retained unlocks and weapon, and no replay of the tutorial. Also verify the initial-spawn fallback before the street checkpoint.

## KR-05 · Boss arena, second checkpoint, and escape

- **Branch** `feature/kr-05-boss-and-escape`. **Depends on** KR-04.
- **Expected changes** Kroskow arena with cover, usable climb positions and swing anchors, the boss checkpoint and destination, and the boss-linked exit gate and trigger. Reuse the [prototype boss rules](../Specs/minigun-boss-and-escape.md).
- **Manual check, spec 11** — Use cover and movement against the burst, climb into a useful position, and land a shot while swinging. Confirm the boss is immune to enemy pull. Die after a pause, retry, and verify that the boss resets while earlier encounters stay cleared.
- **Manual check, spec 12** — Confirm damage in a burst and a pause. Verify the gate stays closed above zero HP. Finish the boss during a pause, then repeat with a finishing hit during a burst. Use reduced maximum HP to test defeat before the first pause. Cross the unlocked exit and verify one escape confirmation in either case.

## KR-06 · Menu entry and full-route acceptance

- **Branch** `feature/kr-06-route-entry-and-playtest`. **Depends on** KR-05.
- **Expected changes** A minimal menu scene, Unity scene registration, a Play action, and route-only adjustments from the acceptance run. Check the distribution of fights, climbing, swinging, and shots while swinging from the first roof through the finale.
- **Manual check, spec 13** — Start at the menu and finish the route without debug aids. Confirm the normal spawn and camera, record the Play-to-escape time and retry count, and check the result against the 10–25 minute target.

## Edit Mode and static checks

- Run the prototype Token and camera Edit Mode test for every task. In KR-06, add the route smoke check for one active Token, its camera tracking target, and the boss-to-exit reference.
- The current `validate-level` checker expects the prototype's two hook pickups. In KR-03, account for Kroskow's fixed enemy-pull tutorial trigger while preserving the original fixture check. Use the complete wiring audit after KR-05. Confirm in Unity any reference the static scan cannot resolve.
- Record compile results, test counts, and Console errors or warnings before each PR. Use the manual checks for traversal, encounter flow, retry behavior, the optional route, and pacing.
