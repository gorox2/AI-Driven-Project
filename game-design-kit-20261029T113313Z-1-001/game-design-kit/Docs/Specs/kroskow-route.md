# Spec — Kroskow route

**HA03 · Approved by the developer.** One required route, two checkpoints, the shield passage gate, and the prototype boss rules carry forward. The optional secret route rejoins the main path.

## Goal

Take Token from the main menu to the escape from Kroskow in one continuous graybox level. Introduce movement, cover, and shooting before the hook. Once the hook is available, work climbing, swinging, and shooting while swinging into recurring fights across streets, rooftops, and interiors. Aim for 10–25 minutes from Play to escape. [HLD](../HLD.md) · [Backlog](../Backlog.md)

## Route and pacing

| Beat | What the player does |
| --- | --- |
| Opening street | Fight ordinary firearm soldiers with the starting revolver. Use cover and movement to avoid shots before retrieving the hook. |
| Dead end, backtrack, first climb | Reach the dead end and hear or read Token's line, “i left my hook in the car, better go grab it”. Backtrack to his car, collect the hook, then return to the same dead end and climb onto the roof. |
| Rooftops and mixed approach | Clear two traversal obstacles that introduce swinging before the first shot taken while swinging. On the way to the shielded passage, keep mixing climbs, swings, airborne shots, and grounded fights. The street checkpoint is in safe cover on this post-hook approach, before the shield encounter. |
| Shielded passage | A short cutscene unlocks enemy pull and a tutorial pop-up explains the input. Use the new ability to break the shield soldier's guard and defeat it to open the gate. The fixed SMG pickup is the reward immediately beyond the gate. |
| Beyond the gate | Mix further climbs and swings with ordinary firearm soldiers and shield soldiers. Give Token opportunities to shoot while swinging and use enemy pull in follow-up fights. An optional secret route branches off and reconnects here. Its grenade pickup comes later. |
| Boss and escape | Reach the second checkpoint before the arena. Arrange cover, climbable positions, and swing anchors so movement, dodging, climbing, swinging, and shooting while swinging each have a purpose against the minigun boss. Both weapons can finish the fight. The boss is immune to enemy pull. After defeating it, cross the town exit. |

## Acceptance criteria

Use the proposed `Kroskow` scene and ordinary player inputs. Start a fresh run for checks involving locked abilities. Use the prototype specs for the initial mechanic settings.

1. Start with the revolver equipped and hook, SMG, and enemy pull locked. Fight ordinary firearm soldiers before reaching the dead end. Break line of sight behind cover during a warning, then dodge a separate warned shot with movement and land a revolver hit.
2. Visit the car early in a fresh run and press E within 1.5 Unity units. The hook stays uncollected. Reach the dead end and hear or read Token's reminder. Return to the car and press E again within the same range to collect the hook. Return to the same dead end and verify the reminder stays quiet once the hook is equipped.
3. At the dead end, attach to its anchor, climb the rope, and leave it onto the roof. A missed landing gives Token a way to retry or recover under the existing fall or death rules.
4. From the first roof, clear two traversal obstacles before the first swing-and-shoot encounter. Use the rope at both obstacles and reach safe landings. Check that an ordinary jump falls short at the first required swing gap.
5. On the approach to the shield gate, pass through a further climb and swing, fight on the ground, and land a shot while attached. Aim away from the anchor to hit the target, verify the rope stays on the same anchor, and finish the crossing.
6. Reach the shield passage with enemy pull locked. Token coasts to a stop with gameplay input locked. The camera eases toward the shield soldier, holds for about four seconds, and crossfades back to Token. Enemy pull unlocks once and the vignette frames the tutorial. Confirm with E or click Continue. Gameplay input returns after the vignette fades. Pull the shield soldier from the front and see its guard break. Verify a frontal shot into its raised guard is blocked.
7. Try to continue past the shield soldier while it is alive. The gate stays closed and ordinary movement or hook launches cannot bypass it. Defeat the soldier, go through the gate, and collect the fixed SMG reward. Press 2 to equip the SMG and 1 to return to the revolver.
8. Beyond the SMG reward, complete a climb and a swing, land another shot while swinging, and encounter both ordinary and shield soldiers. Use newly learned enemy pull to open a shield soldier to a shot. The route continues to the boss checkpoint.
9. Discover the optional secret route, traverse it, and rejoin the required path. In a separate run, skip it and reach the same boss checkpoint. The detour never bypasses the shield gate or other required progression.
10. Activate the street checkpoint below full health and verify activation leaves HP unchanged. Unlock enemy pull, clear the gate, collect and equip the SMG, then die before reaching the boss checkpoint. Retry on safe ground with full health and the same unlocks and weapon. The assigned fight resets and the shield gate closes. The cutscene and tutorial stay complete during this retry.
11. From the boss checkpoint, use movement and cover to avoid bursts. Climb to a usable firing position and take a shot while swinging. Try pulling the boss and verify it is unaffected. Die after taking it through a firing pause. Retry with retained unlocks, full boss HP, a reset pause count, a locked exit, and earlier cleared encounters still cleared.
12. In a fresh boss attempt, deal damage during a burst and a pause. Bring the boss to 1 HP before its second pause. Further hits show protected-hit feedback and the exit stays locked. Beginning with the second pause, a confirmed hit at 1 HP defeats the boss, including during a later burst. Cross the unlocked exit for one clear escape confirmation.
13. Choose Play from the main menu. Verify one active Token spawns with the camera tracking him. Complete the required route without editor repositioning or debug unlocks. Record elapsed time from Play to escape and the number of retries. Target 10–25 minutes.

## Edge cases

- **Approved pickup order.** The hook at the car becomes collectible only after Token reaches the dead end and delivers the reminder. The return trip starts from the same dead end the hook later solves.
- A lethal hit before the first checkpoint returns Token to the initial spawn. Collected unlocks survive retries. A fresh run restores the original locks, pickups, and one-time tutorial state.
- The street checkpoint resets only its assigned enemies and the shield passage gate. The boss checkpoint resets only the boss encounter. The tutorial grant belongs to the player's run, so a replayed fight does not replay its cutscene.
- Keep the prototype boss's warning, burst, and pause behavior. The second-pause defeat rule starts over after every boss retry.

## Examples

- Token dodges a warned shot, reaches the dead end, returns for the hook, and climbs the wall that stopped him.
- After the shield tutorial and SMG pickup, Token retries from the street checkpoint. The gate is closed again, and enemy pull and the equipped SMG are already available.

## Out of scope

The grenade pickup and grenade mechanics, alternate routes that skip required progression, required object pulling, new enemy AI, and final art, audio, or UI polish. A graybox cutscene and tutorial pop-up are part of HA03.

## Context for the agent

Keep **Tests and Placeholders** as the regression fixture and author Kroskow in a separate scene. Reuse Token, the Cinemachine follow setup, and the current hook and weapons logic. The fixed progression trigger at the shield encounter grants enemy pull through the existing hook state owner. [Hook pickup](hook-pickup.md) · [Swinging](hook-swing.md) · [Rope climbing](rope-climbing.md) · [SMG](smg-unlock-and-switching.md) · [Enemy pull](enemy-pull-unlock.md) · [Shield guard](shield-guard.md) · [Checkpoint retry](health-death-and-checkpoint-retry.md) · [Boss and escape](minigun-boss-and-escape.md)
