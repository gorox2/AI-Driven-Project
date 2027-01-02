# Spec — Hook swinging

## Goal

Let Token cross a rooftop gap by attaching to a marked anchor, building a swing, and choosing when to release. This supports the resourceful traversal in [HLD.md](../HLD.md) and tests the riskiest Must in the [Backlog](../Backlog.md).

## Acceptance criteria

Use **03 Rooftops - swing and shoot** in **Tests and Placeholders**, with the hook pre-equipped. Use an 8-unit hook range. The highlight radius and boost values below are proposed tuning targets.

To start directly at the rooftop, temporarily place Token at **Test start - Token center** at `(27.95, 1, 0)` for the rightward crossing, or **Return start - Token center** at `(39.65, 1, 0)` for the leftward crossing. For the range check, use **Out-of-range start - Token center**. Restore the normal spawn after testing.

1. Stand on the launch roof, aim at A, and hold right-click. No rope appears and A stays unhighlighted. Jump while still holding the button, then release and press right-click again while airborne with A highlighted. The fresh airborne press attaches a visible rope to A.
2. While airborne and detached, move the cursor near an eligible anchor. The nearest eligible anchor highlights within a radius of 7% of the Game view's shorter dimension (about 50 pixels at 720p), including when the pointer is beside the marker. Moving away clears the highlight. Repeat from the out-of-range start with a vertical jump. A stays unhighlighted and right-click fails while A is more than 8 units away.
3. Attach to A in midair and keep holding right-click. Move the cursor from A to B and then to an aim target. The rope stays on A. During a clear swing, Token stays within 0.1 units of the distance at attachment in either direction. The drawn rope stays taut throughout the swing.
4. While traveling right on the rope, hold A. Reverse input may slow the swing, but cannot drive Token uphill in the other direction. Repeat near a turning point with almost no speed. Token falls back under gravity and cannot use A/D to climb around or complete a full orbit of the anchor.
5. From each rooftop's test start, jump toward the gap, attach to A, and release right-click on the rising part of the arc. Token keeps his release momentum and lands on top of the opposite rooftop without hitting its leading wall. Repeat twice from each side. Depth stays within 0.01 units of the starting plane.
6. On a rising swing toward the landing roof at 3 units/s or more, let go of D and tap Space while still holding right-click. Token detaches and gains about 2 units/s along his current direction of travel. Brief white-gray wind streaks trail behind him, aligned with his travel direction. Repeat leftward and check that the boost and traces follow that direction too.
7. In midair, hold right-click while aiming at empty space, then move onto a highlighted anchor. The hook stays detached until a fresh press. An early release over the gap lets Token land on the catch floor, use normal movement and jump again, and reattach with a fresh airborne press.
8. Start nearly at rest directly below A, then repeat slightly off-center. Attach and alternate A/D for 3 seconds. Token gains no meaningful height above the attachment point from steering alone. In a separate test with enough upward momentum to reach A's height, keep holding right-click. Token stops rising at that height, remains attached, and swings back down.

## Edge cases

- A/D can help recover speed lost during the swing, within the energy available from Token's height and speed at attachment. A/D can also brake an upswing. Gravity carries Token back down after a turn.
- Anchors are eligible above Token. While attached, the anchor's height is a hard ceiling. At the ceiling, cancel upward motion and keep the rope attached. The limit ends when Token releases the rope.
- Releasing right-click gives an ordinary release. The momentum boost requires a rising swing with enough speed after a descent. When the boost is unavailable, Space with exactly one direction held uses the [directional rope jump](rope-climbing.md). Early Space with neither direction or both held keeps the rope attached. Held right-click after either Space release cannot reattach.
- The rope holds the length set at attachment, including when Token initially moves toward the anchor. Solid geometry still blocks Token. Landing on a walkable surface ends the attachment and restores ordinary movement.

## Examples

- Jump right from the test start and click near A when it highlights. Let go of D on the rising arc and tap Space. The boost follows Token's upward-right motion even though D is released.
- For an unboosted crossing, attach near X 29.1–29.4 going right or X 37.0–37.4 going left. The tested releases were near X 36.6–36.9 going right and X 30.5 going left.

## Out of scope

Car pickup and unlock gating, climbing and rope-length controls, object and enemy pulling, gun aim and firing, rope wrapping, and the optional launch toward an anchor.

## Context for the agent

The hook owns targeting, attachment, rope length, and swing state. Reuse grounded detection from [movement and jumping](movement-and-jumping.md). Route a Space press to either the swing release or the ordinary jump so one press cannot trigger both. Preserve release velocity during the movement handoff. Keep the existing [camera](camera-follow.md) and tune the rooftop fixture for readable clearance at the landing edge.

The developer is studying the feel and timing of the whip in *Castlevania: Belmont's Curse* as inspiration. Cave of Gold's swing should follow the behavior defined here.
