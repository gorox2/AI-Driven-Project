# T08-E1 · Ordinary soldier gameplay visuals

## Goal

Show when to dodge, interrupt or yank an enemy on the Kroskow route. FirearmSoldier, ShieldSoldier and HookPullTarget retain control of combat and movement.

## Acceptance criteria

1. Inspect six rifles and two guards in Kroskow and three rifles and one guard in Tests and Placeholders. Check both directions, feet, equipment and grips at gameplay scale. Verify original collision geometry and disabled root motion.
2. Approach a rifle within 12 m. Watch it raise from low ready, track for 0.45 s and hold its aim for 1 s. Move after lock. The shot follows the committed point, stops at cover and deals 15 HP on a confirmed hit. Check recoil and recovery at the 1.5 s interval.
   Repeat at 2 m on either side with Token standing still. The soldier draws the rifle in, aims at Token and deals 15 HP. Dodge after lock and check that the shot misses. At muzzle contact the shot hits immediately when the firing timer expires.
3. Take cover or hit the rifle before lock. Verify cancellation and return to low ready. Repeat a hit during the 1.5 s interruption immunity and after lock. A surviving soldier completes the committed shot.
4. In bay 07 shoot the raised shield, then use the unlocked enemy pull. Verify blocking, movement toward Token, torso exposure for 2 s and recovery. Repeat the pull and check the renewed window.
5. Defeat a preparing or locked rifle and an exposed guard. Verify immediate loss of collision and attacks, one visual death and the original gate progression. Check three revolver or five SMG hits against a fresh soldier.
6. Retry at the street checkpoint and bay 08. Verify only assigned enemies return with 100 HP, original positions, initial poses and no stale attacks, guard breaks or death copies.

## Edge cases

The next warning may begin during recovery. Detection uses the original torso sight point. The rifle's fixed muzzle marker supplies the warning and shot origin and local +Z direction. At lock and firing, check that the rendered line starts at the muzzle and follows the barrel. Cover can intercept the muzzle ray.

## Examples

At 0.5 s into a warning, moving behind cover leaves the locked aim point in place. The intervening cover takes the shot.

## Out of scope

Warden integration, new assets, final indicators, audio, VFX, environment work and balance changes.

## Context for the agent

See [variants](ha04-soldier-variants.md), [rifle](firearm-soldier.md), [guard](shield-guard.md) and [retry](health-death-and-checkpoint-retry.md).
