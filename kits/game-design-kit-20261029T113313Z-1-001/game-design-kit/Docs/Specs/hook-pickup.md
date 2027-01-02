# Spec — Early hook pickup

**HA02 prototype · Session 20.** Approved for implementation. Developer playtest pending.

## Goal

Start Token without the hook. Collect it at his car in **02 Street - hook pickup** in **Tests and Placeholders**, making swing and rope climb available for the rest of the run. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

For the direct traversal checks, select **Token** and enable **Start With Hook** on **Hook Swing** before entering Play Mode. Use the existing **Test start - Token center** marker in the rooftop or shaft bay as Token's temporary position. Restore the normal position and switch **Start With Hook** off for the pickup checks.

1. Start a fresh Play Mode run with the normal spawn configuration. Before collecting the hook, jump and aim at **Practice anchor - pre/post pickup** from within the existing 8-unit range, with the anchor above Token and on screen. Press right-click while airborne. The anchor has no eligibility highlight and no rope appears. Ordinary movement and jumping still work.
2. Press E from more than 1.5 units away. The pickup stays available and the hook remains locked. Walk within 1.5 units of the pickup marker. The pickup becomes eligible. Walk out and eligibility clears. Re-enter and make one fresh E press. The pickup marker disappears and the launcher unlocks. In Kroskow, the prompt clears and the launcher notice lasts 2 seconds.
3. Repeat the jump and aim from check 1. The same eligible anchor highlights. A fresh airborne right-click attaches the visible rope. Holding right-click maintains attachment, and releasing it detaches. Grounded right-click still cannot attach to the anchor.
4. Leave the car and return during the same run. Token can still attach, and pressing E at the car again gives no second pickup or confirmation. Stop and restart Play Mode with normal spawn settings. The pickup returns and Token starts without the hook.
5. With the hook collected, or using the direct test setup, complete an ordinary rooftop crossing and a qualifying Space release with wind streaks. In the shaft, hold W to shorten the rope and S to lengthen it, then use D + Space to jump toward the upper landing while holding right-click. Repeat the exit with A + Space to confirm the leftward launch. The shared camera keeps its current Position Composer settings.
6. Use **Start With Hook** with the existing rooftop or shaft test-start marker. Each bay is ready for its first valid airborne attachment without visiting the car. Restore the normal spawn and switch the setting off before repeating check 1.

## Edge cases

- The existing Interact action (E) checks distance in the gameplay plane from Token's center to the pickup marker. Holding E on approach requires a new press inside range.
- Right-click while locked is silent. Holding right-click through pickup still requires a fresh airborne press to attach to an anchor.
- The possession check gates all hook targeting, including the optional crate prototype. Enemy pulling is a separate later unlock.

## Examples

- At 2 units from the pickup marker, E does nothing. At 1 unit, a fresh E press collects it. A subsequent fresh airborne right-click on the practice anchor within 8 units attaches.

## Out of scope

Checkpoint implementation and save persistence, enemy-pull unlock, object-pull improvements, combat integration, traversal retuning, camera retuning, and unrelated scene changes. Future checkpoint retries must preserve unlocks as specified in the HLD.

## Context for the agent

`HookSwing` owns possession and checks it before targeting or attachment. `HookPickup` on the street bay uses the existing marker and Interact action to grant possession once. The practice anchor is in the same anchor list as the rooftop and shaft fixtures. **Start With Hook** initializes the same possession state and defaults off for normal progression. [Hook swing](hook-swing.md) · [Rope climbing](rope-climbing.md) · [DevLog](../DevLog.md)
