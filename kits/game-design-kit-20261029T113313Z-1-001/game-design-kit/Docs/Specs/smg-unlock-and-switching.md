# Spec — SMG unlock and weapon switching

**HA04 T06-A** · [Plan](../Plans/smg-unlock-and-switching.md) · [Phase 1](../Phase1Decisions.md)

## Goal

Give Token a second weapon at the fixed SMG progression point. The revolver fires one shot per click, and the SMG offers sustained fire while Token moves or swings. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. Start a fresh Play Mode run in **Tests and Placeholders**. In **06 Revolver - soldiers - SMG unlock**, press **2** before visiting the unlock marker. The equipped weapon stays the revolver. Hold Left Ctrl and left-click to confirm that it still fires once per fresh click.
2. Approach **Fixed SMG unlock marker**. Within 1.5 Unity units of the marker, an **E — Pick up SMG** prompt appears. Walk out and press E. The pickup stays available. Return and press E again. The marker disappears and **SMG unlocked · 2 to equip** appears briefly. Repeat E at the same position and check that the pickup cannot trigger twice.
3. After pickup, press **2** and check that the weapon label reads **SMG**. Hold Left Ctrl and left-click on **Clear revolver target** for 1 second. Shots repeat at a nominal interval of 0.125 seconds and stop when either input is released. Aim through **Solid cover for blocked shots** to verify that cover still stops the trace.
4. Hold aim and fire. Select **1**. Fire stops immediately. After readiness the aim pose returns, but only a new click fires. Keep holding that click and select **2**. Automatic fire resumes on readiness subject to the existing cooldown. Restart the run to verify the revolver and available pickup.
5. Equip the SMG and use the rooftop swing bay. With right-click held on **A - Main swing anchor**, hold Left Ctrl and left-click to fire toward an unobstructed rooftop target. The shot follows the cursor and the rope stays on A. Release right-click to detach normally. For a direct rooftop test, use **Start With Hook** and collect the SMG in the same run before moving Token to the rooftop start.

6. Select **2** while unlocked. The label changes immediately. Press **1** and release a brief click during the transition. No shot or queued switch occurs. With no clip, expect readiness after 0.25 s of gameplay time (within one frame). Change the duration and repeat.
7. In animation mode delay the completion event beyond the intended 0.25 s clip duration. Fire stays blocked until TokenAnimation.OnWeaponSwitchReady. One accepted selection and one completion produce one start and one ready notification. A duplicate completion does nothing.
8. Start a switch and attach immediately. Climb, swing and aim elsewhere. The switch finishes in the background. Releasing aim before completion prevents automatic fire. Repeat while holding aim and fire to resume SMG fire on the rope.
9. Retry during switching. Keep the selected weapon and unlock, clear transient inputs and require a fresh press after respawn. See [retry checks 5–6](health-death-and-checkpoint-retry.md).
10. In Kroskow run both ways, then aim opposite travel. Face travel normally and the cursor while aiming. RunBack preserves speed. Visual turn smoothing (~0.12 s) belongs to later animation work.

## Edge cases

- A fresh E press within 1.5 units collects the SMG. Token keeps the revolver equipped after pickup. Use **1** for revolver and **2** for SMG.
- The SMG targets 8 shots per second while aiming, with immediate fire on a fresh press when the cooldown has elapsed, and a 20-unit range matching the revolver. Both weapons use unlimited ammo. Outside a switch, pressing Ctrl while already holding left-click requires a fresh press to begin firing.
- Locked and already selected requests do nothing. Keep valid aim tracking through the switch, suppress the aiming pose until ready. Later HUD work uses immediate selection and dims the crosshair to approximately 40% while switching.

## Examples

- Before pickup, **2** leaves the revolver equipped. After pickup and SMG readiness, a half-second aimed hold produces about four shots.

## Out of scope

Ammo, reloads, damage, final art, clips, HUD, sound, enemy and checkpoint changes.

## Context for the agent

`PlayerWeapons` owns the equipped weapon and SMG availability. Both weapons share aim projection, shot resolution, cover handling, and target feedback. Gun aim is independent of the position of an attached hook. [Revolver aim and shoot](revolver-aim-and-shoot.md)
