# Spec — Hook-based object pulling

**Review draft.** Controls, targeting, collision response, and numeric values below are proposals awaiting developer approval.

## Goal

Let Token use the hook to drag a marked crate out of the way. Test the designated-object fallback for HA02 in **05 Interior - object pull** in **Tests and Placeholders**. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

Use a pre-equipped hook. For a quick try, use the bay’s **Test start - Token center** at world `(59.8, 1, 0)`. Use the longer approach in check 1 to measure steady pull speed.

1. Start grounded at bay-local X −7, left of the **Marked movable crate placeholder**. Aim at its marker and press and hold right-click. A visible rope attaches and the crate moves horizontally toward Token at about 3 units/s (±0.2), ending at a 0.25-unit gap between crate and capsule (±0.05). The crate stays upright and within 0.01 units of its original depth. Token stays put when movement keys are idle.
2. Release right-click after 0.5 seconds in clear space. The rope disappears and the crate stops at its new position without coasting. Repeat and move the cursor off the crate while holding. The rope stays on the same crate until it stops or detaches.
3. While detached, place the cursor within 10% of the Game view’s shorter dimension from an eligible marker. The closest eligible marker highlights. Test the fixed crate, empty space, and a marked crate over 8 gameplay-plane units away. None attaches or highlights when aimed at in isolation. Hold right-click after a miss and move onto a valid marker. A fresh press is required.
4. From the left of **Wall stop for blocked pull**, aim at the **Second movable crate placeholder** with the wall between Token and its marker. The hook cannot latch through the wall. In a temporary Play Mode fixture, lower the wall so it clears the line to the marker but still intersects the crate’s path. The hook now attaches, the crate stops at the wall, and the rope releases on contact. Over the next second of held input the crate neither penetrates the wall nor resumes pulling.
5. From world X 58.5, temporarily place the marked crate at X 63.8 in Play Mode to give it enough travel for a full jump. Start a pull and jump while holding right-click. The same crate keeps moving along the floor through takeoff and landing, until a normal pull stop or release. Repeat with a fresh cast at the crate while airborne. It still starts a pull. Return to the rooftop and shaft and repeat a swing crossing, W/S climbing, and an A/D + Space rope exit with the current camera setup.

## Edge cases

- **Agreed mechanic selection.** The selected attachment point determines the mechanic. Designated crates pull from ground or air. Swing and climb anchors keep their existing attachment eligibility, including the airborne requirement. Jumping during a pull keeps the hook on the same crate.
- **Controls for review.** Use a fresh right-click to latch and reel immediately, then release to cancel. A separate reel input after latching remains an alternative. An active attachment owns the hook until it ends.
- **Targeting for review.** Highlight the eligible attachment point closest to the cursor. Crates need a clear line from Token to their marker. When distances tie exactly, prefer the swing anchor, then scene list order within each type. Cursor motion after attachment leaves the target locked.
- **Blocked behavior for review.** End the pull at the first solid obstruction or the minimum player gap. The crate stays where it stopped, the rope disappearing signals the stop, and a fresh press is needed to retry from a clear angle. Alternative: keep the rope attached under tension until release or the path clears.

## Examples

- With Token still, a clear 0.5-second pull moves the crate about 1.5 units toward him, provided it has yet to reach the stopping gap.
- The bay’s wall is about 0.94 units tall. For the second part of check 4, try a temporary 0.25-unit-high wall with its base on the floor, leaving the crate’s mid-height marker visible above it.

## Out of scope

General prop physics, lifting and stacking, enemy pulls and guard breaking, pickup progression, and combat integration.

## Context for the agent

Use the existing bay placeholders. The pull state owns the selected crate and its displacement. Coordinate hook input and rope rendering so there is one active attachment, and keep Token under normal `PlayerMovement` during a pull. Preserve `HookSwing` movement and release behavior and the developer’s manually tuned Cinemachine Position Composer. [Hook swinging](hook-swing.md) · [Rope climbing](rope-climbing.md)
