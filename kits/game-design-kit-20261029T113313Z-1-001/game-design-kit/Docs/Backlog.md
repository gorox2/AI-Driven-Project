# Feature backlog and scope plan

[HLD](HLD.md) describes the target. [Kroskow](Specs/kroskow-route.md) and the existing gameplay specs describe the HA03 baseline. Revise affected specs in their own tasks before changing behavior.

## Backlog (MoSCoW)

**Must** completes the demo or satisfies the brief. **Should** improves the experience once the essentials work. **Could** depends on spare time. **Won't** is outside this semester. Use [ArtStyle](ArtStyle.md) P0/P1/P2 for Must/Should/Could asset work. Effort is relative.

**Status** applies to the named feature only. Implemented means present in the baseline. Revision planned means existing behavior or presentation will change. Planned means new work. Deferred means outside the current production pass. Status does not certify HA04 validation.

| Feature | MoSCoW | Why | Effort (S/M/L) | Status |
|---|---|---|---|---|
| Main menu, playable start and escape ending | Must | Connect the complete run | S | Implemented. T10-B/C visuals approved for this pass. |
| 2.5D movement, jump and side-on camera | Must | Keep traversal readable on one plane | M | Implemented |
| Kroskow streets, rooftops, interiors and optional tunnel rejoin | Must | Preserve one continuous route and check the 10–25 minute target | L | F02 extends the T09 route through residential roofs, a military district, a mill and a fortified ravine. The developer approved functionality after an 11:05 playthrough. Level design and visual refinement remain deferred. |
| Car pickup, swinging, rope ascent and descent | Must | Reach the roof and cross gaps | L | Implemented |
| Revolver, post-gate SMG, switching and shooting while swinging | Must | Let Token alternate precise and sustained fire in motion | L | T06-A revision in progress |
| Enemy-pull unlock and shield guard break | Must | Teach the yank at the passage before opening the gate | M | T08-E1 integrated, gameplay captures approved, full route playtest pending |
| Health, death and four checkpoint retries | Must | Restore encounters and health while retaining unlocks | M | F02 adds 25% and 50% first-aid kits and segment resets. Kroskow uses manual Retry. Persistent saving is scheduled for F03-A. |
| Automatic checkpoint lanterns | Must | Show activation as Token passes each checkpoint | S | F02 restores full health on first activation and retry. Revisiting a lantern grants no additional health. |
| Weapon damage and health balance | Must | Replace one-point hits with fixed configurable damage per weapon and separate hazard damage | M | T07-A implemented, playtest pending |
| Firearm soldiers | Must | Telegraph semi-automatic battle rifle aim, lock and fire so cover matters | M | T08-E1 integrated, gameplay captures approved, full route playtest pending |
| The Iron Warden and bridge finale | Must | Either gun can defeat the pull-immune Warden. Use movement and cover against committed tracking fire. | L | T07-C combat implemented, T08-D1 visual approved. T08-D2 Unity visuals accepted with a deferred Death v02 fix for the foot staying planted during collapse. Uncapped 180° preview approved and preserved. T08-E2 visuals approved with 32°/s tracking, lowered turns, five detachable assemblies and Death v02. Elbow clipping deferred. T11-B corrected the close-range tracer in both scenes. Full route playtest and effects approval pending. T09-C bridge checks passed. Developer approved the tunnel and bridge visuals for this pass. |
| Token and working launcher trial | Must | Establish scale, grip, swing pose and art reference before bulk production | L | Planned |
| Characters, weapons and animation | Must | Replace placeholders with Humanoid motion, procedural aim, switching and readable shield reactions | L | Revision planned |
| Left shoulder holster | Should | Show the stowed revolver | S | Deferred by developer |
| Architecture, backgrounds and lighting | Must | Preserve collision and sightlines while dressing the route and bridge | L | T09-D/E Cycles layers, props, parallax and lighting in Kroskow. Agent checks passed. Combined visual approval, performance and lightmap review pending. |
| Menu, pause, settings and credits | Must | Give players safe display changes, resume, confirmed return and scrollable credits | M | T10-B/C implemented. Developer approved visuals for this pass and verified standalone Quit, display changes and restart persistence. |
| HUD, pickups and contextual tutorials | Must | Explain each core mechanic on first use and show health, weapons and threats | M | T10-A implemented. Visuals approved for this pass |
| SFX, UI audio, ambience, menu and gameplay music, coded jingles | Must | Make actions, threats and outcomes audible | L | [T11-A](Specs/ha04-audio.md) approved for HA04 after the revised build playtest. Further sound rework remains. |
| Combat effects and procedural variation | Must | Distinguish impacts and vary color and wear within approved limits | M | [T11-B](Specs/ha04-visual-effects.md) implemented and technically checked. Anchor tint and wear and impact pitch sampled. Developer gameplay review pending. |
| Asset provenance, integration and submission review | Must | Verify rights, imports, performance and a complete placeholder-free run | M | Planned |
| Damage trail, vignette and heartbeat | Must | Preserve instant health loss and warn at 25 HP or below | S | Trail, vignette and T11-A heartbeat implemented. Audio pass approved for HA04. |
| Pickup reach, rim light, landing dust and release streaks | Should | Clarify interactions without delaying actions | M | Planned |
| Transport, street dressing, practical lights and localized audio | Should | Reinforce place with reusable props, shared voices and ambient accents | M | Planned |
| Alternate idle and extra dressing | Could | Add variety after the route passes review | S | Deferred |
| Designated object pulling | Could | Keep the working crate prototype. Defer improvements | M | Implemented |
| Ammo and magazines | Could | Add resource management later | M | Deferred |
| Pistol | Could | Offer another weapon feel | M | Deferred |
| Grenades | Could | Add combat variety | M | Deferred |
| Launch Token toward an anchor | Could | Extend traversal beyond current climbing and swinging | L | Deferred |
| Crafting | Could | Explore only if time permits | L | Deferred |
| Multiplayer | Won't | Single-player demo | L | Deferred |
| Military-to-monster transition | Won't | Later story progression | L | Deferred |
| Motorcycle section | Won't | Separate gameplay outside the demo | L | Deferred |
| Levels beyond Kroskow | Won't | One shortened first level | L | Deferred |

## Scope plan

Preserve lesson-based deadlines until dates are official. The developer's 21 January 2027 estimate for Lesson 14 remains provisional.

| Deadline | What must be playable | Backlog items |
|---|---|---|
| Home Assignment 02 · Prototype · Lesson 7 | Small placeholder route from start to ending: movement, combat including shooting while swinging, hook pickup, swinging, rope climbing, both unlocks, shield guard breaking, basic boss and death retry | Simplified Musts; full length and polish deferred |
| Home Assignment 03 · Agentic Workflow · Lesson 10 | Expanded Kroskow route with integrated encounters, unlocks, checkpoints and boss; pacing tested toward 10–25 minutes | Level, enemies, progression, checkpoints and boss |
| Home Assignment 04 - Generative Assets - before Lesson 12 | Main menu through escape with consistent visuals and audio, no visible placeholders or Console errors | Whole-game art and sound, procedural variations, credits and source records (see below) |
| Final Project · 3 days before Lesson 14 | Every Must done; complete PC demo from main menu to ending with gameplay duration checked | All Musts |

### HA04 production sequence

Use the [production handbook](AssetProduction.md) for detailed checks. Phase 1.11 adds asset rules to AGENTS.md before generation. Each phase builds on the preceding work. Finish the essential route before optional refinements.

| Phase | Work and dependency | Evidence to collect |
|---|---|---|
| 2 | Test Token and the grappling launcher against approved references | At 1 Unity unit per metre, verify scale, rig, hand fit, aim and swing in the gameplay camera. Decide vehicle sourcing after this trial. |
| 3 | Reuse the validated rig workflow for soldiers and the Warden. Fit equipment and revise combat | Test both guns, shield pulls, rifle warnings and minigun tracking. At low HP chest, shoulder and thigh assemblies detach once with sparks and smoke. Fire continues. Use metallic impacts and sound without a separate armor meter. |
| 4 | Fit modular 3D streets and interiors to the existing route | Check three painted layers per environment, parallax, baked light and selective real-time lights. Verify cover, both checkpoints, tunnel rejoin and bridge swings. |
| 5 | Connect the menu, HUD and tutorials to gameplay states | Replace the forced pull tutorial with first-use prompts that dismiss on success and stay dismissed through retries. Check automatic saves, return confirmation and scrollable credits. Unconfirmed display changes revert after 15 real-time seconds even while paused. |
| 6 | Add procedural audio to game events | Hear each action and key event, UI sounds, regional ambience, menu, exploration, combat and Warden music and distinct coded win and loss jingles. |
| 7 | Apply shared impact effects and bounded procedural variants | Check surface responses and demonstrate two code-generated variations, color and weathering, without obscuring gold hooks. |
| 8 | Validate the integrated Windows demo | Play from MainMenu to escape, including death, retry and both routes. Check for visible placeholders and Console errors. Profile 1080p against the 60 FPS target on documented mid-range hardware. |

### HA04 completion checks

- Use the six style sections, versioned prompts, anchor, generation budget and generate/code/pack methods. Record corrections. Respect the no-extra-cost limit and approve tool additions before use.
- Replace characters, key items and backgrounds. Create simple environment pieces, props, UI and icons in code or SVG where applicable. Compare the result with the anchor and sample Inspector imports. Keep Tests and Placeholders separate.
- Preserve untouched originals in `ArtSource/`. Record source, date, license, attribution, edits and applicable versioned prompts in [AssetLog](AssetLog.md). Verify rights before use and reconcile credits with actual assets.
- Record personal verification in [DevLog](DevLog.md), review one PR per task and submit a clean, pushed repository link before Lesson 12. Grant lecturer access if private.

### Riskiest Must and fallback

Character production can stall if clothing deforms or a shared clip misses the grip. Test Token first. Prioritize compatible clothing and rigs, automate Blender cleanup and pose checks, then retarget shared Quaternius clips to Unity Humanoid. Adapt nearby motions with Unity constraints and procedural overlays. If needed, seek approval for a simpler compatible model or pose that preserves the silhouette and action.

Retest designated anchors, ascent, descent, aiming and firing while swinging, controlled enemy pulls and boss immunity after every rig change. Keep gameplay colliders independent of animation.

**Before combat implementation** — Use the [recovered Phase 1 values](Phase1Decisions.md#combat-values-recovered-from-phase-17). Test 15 HP falls, the separate 25 HP warning and a one-time armor break at or below 30%. Remove the minimum-opening requirement. Tune with playtesting.
