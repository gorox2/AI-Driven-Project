# Token’s grappling equipment in Kroskow

HA04-09 · Phase 2 · T02 approved · [Task plan](../Plans/ha04-token-grapple.md)

## Goal

Show where Token’s rope comes from and where it catches so players can track a swing while aiming elsewhere. Use the approved [launcher](ha04-grappling-launcher.md) in the [Kroskow route](kroskow-route.md).

## Acceptance criteria

Use Kroskow Play Mode with the gameplay camera and lighting. Inspect moving endpoints frame by frame after LateUpdate.

1. Start at the normal spawn. Jump and press right-click toward an anchor before pickup. Token wears no launcher or hook. No rope appears.
2. Return to the car. Press E within 1.5 m. One launcher appears on the left forearm with the hook seated at HookDock. The pickup disappears.
3. With the hook acquired, run both ways, jump and aim high and low on each side. The straps follow the forearm without sliding. The housing clears the wrist and hand. The hook stays seated and the right wristwatch stays visible when facing the camera.
4. Jump within 8 m of an eligible rooftop anchor and press right-click while airborne. Attachment begins immediately. The hook leaves the dock and reaches the selected anchor. The rope runs from RopeExit to the hook pivot throughout extension. Once deployed, the pivot coincides with the anchor.
5. Hold right-click and swing. Move the cursor across another anchor. The original hook stays fixed and the line stays taut. Hold W then S on a clear rope. Token rises then descends with both ends connected.
6. Repeat the swing with the revolver, then with the SMG after its pickup. Hold Left Ctrl, aim across Token’s facing direction at an unobstructed target and fire. The revolver fires once per click and the SMG repeats while held. The hook stays on the original anchor through the turn and shots.
7. Release right-click during a swing. Repeat using Space for directional release. Each time the hook returns to the moving dock and the rope disappears. A fresh valid attachment during return immediately redirects the same hook.
8. Pull an eligible object, then yank an eligible enemy after unlock. The hook tracks the moving pull point and returns when the pull ends or the target becomes unavailable.
9. Die while attached after a checkpoint and retry. The old rope clears. The equipped launcher shows one docked hook if possession is restored. Restart from the menu and repeat check 1.

## Edge cases

Holding right-click through pickup or takeoff requires a fresh airborne press. Pause freezes visual travel. Reset clears any unfinished travel. During rapid reattachment, the latest valid target takes priority.

## Examples

At 6 m from a highlighted rooftop anchor, jump and press right-click. Keep holding it, turn toward a soldier and fire. The shot follows the cursor while the rope stays on the rooftop.

## Out of scope

Gun models, holster, pickup displays, new traversal clips, audio and combat tuning.

## Context for the agent

HookSwing owns possession, attachment, pull targets and rope physics. PlayerWeapons owns aim and firing. Retain root-based gameplay origins and existing colliders. TokenAnimation poses the chest and left arm before visual endpoint sampling. Use Mount on LeftLowerArm and the separate hook pivot. Keep Tests and Placeholders available for regression.

**Approved timing for checks 4 and 7.** Extension and return each take 0.10 seconds in scaled time. Gameplay attachment and release take effect immediately.
