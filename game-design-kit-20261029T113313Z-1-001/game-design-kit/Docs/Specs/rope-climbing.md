# Spec — Rope climbing

**HA02 prototype for playtesting.** W to climb is agreed in the HLD. Descent, travel limits, transition rules, and shaft tuning are first-pass values for this trial.

## Goal

Let Token use the attached hook to reach a higher interior landing, expanding traversal for the Lesson 7 prototype. The same hook still supports the accepted fixed-length rooftop swing. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

Use **04 Interior shaft - rope climb** in **Tests and Placeholders**, with the hook pre-equipped. Start on **Lower landing**, jump toward the shaft, aim at **Climb anchor**, and make a fresh airborne right-click within the existing 8-unit range. Keep holding right-click.

From the west side of the shaft, jump right onto **Lower landing** using Space and D. For a direct Play Mode start, temporarily place Token at the bay’s **Test start - Token center** at world position `(49.1, 2, 0)`. Let the follow camera settle, jump right, let go of D near X 50.8, and click when the climb anchor highlights.

1. While hanging in clear space at least 3.1 units from the anchor, hold W for 1 second. The taut rope shortens by about 2 units (±0.1), Token moves toward the same anchor, and moving the cursor away does not retarget it.
2. From that shortened hang, hold S for 1 second. The rope lengthens by about 2 units (±0.1). Keep holding S for another second and check that the length stays within 0.1 units of the initial attachment length. Partway through another climb, hold W and S together for 1 second. The length stays within 0.1 units of where it was.
3. Hold W at the upper limit for 1 second. The rope stays at 1.0 unit (±0.1) in clear space and Token remains attached below the anchor. Release W while keeping right-click held. The rope stays at its current length within 0.1 units during the next second of clear swing. Repeat after descending with S.
4. Climb to the upper stop. Keep holding right-click, hold D, and tap Space to jump toward **Upper landing**. The rope disappears, and Token launches with at least 4.5 units/s to the right and 3 units/s upward at release. Keep D held to land on the platform. Depth stays within 0.01 units of the starting plane and the full capsule stays visible. Reattach and try A + Space to jump left. Still-held right-click cannot reattach after either jump.
5. In **03 Rooftops - swing and shoot**, complete two ordinary crossings in each direction without a climb input. In clear air the rope holds its attachment length within 0.1 units, and both roofs remain reachable without clipping their leading edges. Check the existing Space boost and streaks in both directions using the accepted scene settings.
6. Tap Space without A or D during active ascent in clear air, then repeat just after releasing W and before a new descent. Token stays attached in both cases. After a fresh descent and a rising swing at 3 units/s or faster, Space gives the usual momentum boost. A/D + Space can instead jump off during a climb or an unqualified swing.
7. Walk right into the lower landing from the shaft floor. It blocks Token at floor level. Jump right with Space to clear the 1-unit rise. The shared follow camera frames the climb anchor from the approach and the lower landing, and follows above Token in the other bays too.

## Edge cases

- **Descent and bounds for review.** S pays out rope up to the initial attachment length. A short initial attachment below 1.0 unit stays valid and uses its initial length as both limits. Solid geometry takes priority over commanded length. Walkable contact ends the attachment as in the existing swing.
- **Transitions for review.** W or S can take effect on the first valid attachment, including when already held. While length changes, preserve tangential motion and allow the existing A/D steering limits. With neither key active, both held, or a length command against a stop, use fixed-length swing at the current length. Reset momentum-boost eligibility after a length change and require a fresh descent and qualifying upswing. An eligible momentum boost takes priority over the directional rope jump. Hold exactly one direction when pressing Space for a directional jump. Right-click release detaches with current movement velocity.

## Examples

- Attach at 4.5 units in clear space. Hold W for 1 second to reach about 2.5 units, then release W to swing at 2.5. Hold S for 2 seconds and stop at 4.5 units.
- The prototype shaft anchor is at Y 7.8, raised from Y 4.6 for exit clearance. At the 1-unit stop directly below the anchor, Token’s center is near Y 6.8 before dropping onto the upper landing surface at Y 3.7.

## Out of scope

Hook pickup or unlock gating, pulling, gun integration, automatic mantling, rope wrapping, climb animation, and global camera or rooftop retuning.

## Context for the agent

`HookSwing` owns the anchor, rope length, attached movement, and release. Reuse `PlayerMovement` for grounded detection and the existing movement handoff. Use the designated shaft anchor and existing targeting and rope rendering. Preserve the Cinemachine follow setup and the Session 13 rooftop baseline. The current rooftop scene serializes a 10% aim radius and a +4 units/s Space boost, while the older swing spec lists 7% and +2 units/s. [Hook swing](hook-swing.md) · [Camera follow](camera-follow.md) · [DevLog](../DevLog.md)
