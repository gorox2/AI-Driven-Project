# Token v08 cleanup and Kroskow integration

HA04-09 · CHR-01, CHR-02 hair and basic animation · Approved v08 revision · [Plan](../Plans/ha04-token-cleanup.md)

## Goal

Keep Token recognizable from either side as he runs, aims and swings through [Kroskow](kroskow-route.md). Use the approved v08 character and preserve the existing player controls and collision shape.

## Acceptance criteria

1. Compare the original GLB hash with [AssetLog](../AssetLog.md#chr-01-source-inspection). Inspect the v08 Humanoid import at scale 1 and the assembled character at 1.80 m. Check the separate hair, five digits per hand, right watch and clear left forearm against REF-01 v02.
2. Inspect the approved 82,980-triangle model, restored skin weights and body and hair materials in PF_Token. Check the hairline, shoulder, wrist and knee through movement under gameplay lighting. Look for gaps, collapsed joints and inverted surfaces.
3. Start Kroskow. Run in both directions, aim opposite travel, jump and land. Expect one visible Token with forward running, backpedal, takeoff, airborne and landing poses. Movement stays driven by the player body.
4. Hold Left Ctrl, aim high then low and fire. The upper body follows aim, the fire pose returns to aim and the visible trace starts near the right hand. The original player origin determines the hit.
5. Collect the hook and attach to a rooftop anchor in midair. Hold right-click, climb, aim elsewhere and fire. The left arm reaches toward the rope and its visible start follows the hand after posing. The anchor stays fixed. Release with Space and check directional movement.
6. Die and retry. The defeat pose gives way to normal control on reset. Check the saved Kroskow and prototype scene wiring and the Console.

## Edge cases

Aim can reverse facing during a swing. Death takes priority over handling. Pause holds the current pose.

## Examples

Run right while aiming left. Token backpedals to the right. On an attached swing, turning toward a soldier leaves the rope on its original anchor.

## Out of scope

Launcher and gun props, holster, additional traversal clips, combat changes and full-route acceptance. See [grapple integration](ha04-token-grapple.md).

## Context for the agent

The developer’s QuadriFlow, Mixamo and UV work superseded the temporary unrigged topology trials. Session 49 records those trials separately. Session 50 records the accepted v08 bake and integration. TokenAnimation drives the visual child. PlayerWeapons and HookSwing own gameplay.
