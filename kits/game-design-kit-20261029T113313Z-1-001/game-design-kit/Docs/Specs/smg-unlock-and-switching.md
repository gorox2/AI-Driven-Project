# Spec — SMG unlock and weapon switching

**HA02 prototype · Session 22.** Developer playtest pending.

## Goal

Give Token a second weapon at the fixed SMG progression point. The revolver fires one shot per click, and the SMG offers sustained fire while Token moves or swings. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Acceptance criteria

1. Start a fresh Play Mode run in **Tests and Placeholders**. In **06 Revolver - soldiers - SMG unlock**, press **2** before visiting the unlock marker. The equipped weapon stays the revolver. Hold Left Ctrl and left-click to confirm that it still fires once per fresh click.
2. Approach **Fixed SMG unlock marker**. Within 1.5 Unity units of the marker, an **E — Pick up SMG** prompt appears. Walk out and press E. The pickup stays available. Return and press E again. The marker disappears and **SMG unlocked · 2 to equip** appears briefly. Repeat E at the same position and check that the pickup cannot trigger twice.
3. After pickup, press **2** and check that the weapon label reads **SMG**. Hold Left Ctrl and left-click on **Clear revolver target** for 1 second. Shots repeat at a nominal interval of 0.125 seconds and stop when either input is released. Aim through **Solid cover for blocked shots** to verify that cover still stops the trace.
4. Press **1** to return to the revolver, then **2** to re-equip the SMG without revisiting the marker. Switching with left-click held produces no shot until left-click is released and pressed again. Leave the bay and return to verify that both weapons remain selectable. A fresh normal run starts with the revolver and restores the pickup.
5. Equip the SMG and use the rooftop swing bay. With right-click held on **A - Main swing anchor**, hold Left Ctrl and left-click to fire toward an unobstructed rooftop target. The shot follows the cursor and the rope stays on A. Release right-click to detach normally. For a direct rooftop test, use **Start With Hook** and collect the SMG in the same run before moving Token to the rooftop start.

## Edge cases

- A fresh E press within 1.5 units collects the SMG. Token keeps the revolver equipped after pickup. Use **1** for revolver and **2** for SMG.
- The SMG targets 8 shots per second while aiming, with immediate fire on a fresh press when the cooldown has elapsed, and a 20-unit range matching the revolver. Both weapons use unlimited ammo for HA02. Pressing Ctrl while already holding left-click requires a fresh press to begin firing.
- The equipped-weapon label is visible in the upper left. Pickup confirmation lasts 1.5 seconds. Both weapons share shot traces and target flashes.

## Examples

- Before pickup, **2** leaves the revolver equipped. After pickup, **2**, then Left Ctrl and a half-second hold of left-click produces about four shots. **1** returns to single-click revolver fire.

## Out of scope

Ammo, magazines and reloads, weapon damage balancing, final art and sound, enemy behavior, and checkpoint implementation. Future checkpoint retries must preserve the SMG unlock as specified in the HLD.

## Context for the agent

`PlayerWeapons` owns the equipped weapon and SMG availability. Both weapons share aim projection, shot resolution, cover handling, and target feedback. Gun aim is independent of the position of an attached hook. [Revolver aim and shoot](revolver-aim-and-shoot.md)
