# Cave of Gold · Phase 1 decision register

**Audit of assignment-04 at 8ffe1af · 25 December 2026**
Use this register for the intended behavior and the reasons behind changes. A target is not evidence of implementation. The baseline below comes from reading the saved scene and scripts. No playtest was performed for this audit.

## Where to look

| Question | Record |
|---|---|
| What was approved? | The 21 December HA04 handoff (1.1–1.6, outside Git), the original Phase 1 conversation (1.7–1.9) and the [index of Q1–242](Phase1Choices.md). [DevLog](DevLog.md) sessions 40–42 cover the planning, documentation and rules. |
| What should play feel like? | [HLD](HLD.md), [Backlog](Backlog.md) and the change list below. Keep [route](Specs/kroskow-route.md) and earlier [feature specs](Specs/) as baseline evidence. |
| What should we make? | [ArtStyle](ArtStyle.md) has the production inventory, IDs, priorities, prompts, budgets and shot checks. [Reference catalog](../../../../ArtSource/References/README.md) identifies the selected panels. The private gallery is outside Git. |
| How and with what rights? | [AssetProduction](AssetProduction.md) covers the pipeline. [AssetLog](AssetLog.md) tracks actual provenance, costs and credits. The repository agent rules govern reviews. |
| What happened after planning? | [DevLog](DevLog.md) sessions 43–56 and the task [specs](Specs/) and [plans](Plans/). The launcher, Token and weapon fit work continued after Phase 1. Static fit does not establish animated clearance or full combat integration. |

**Already evidenced after Phase 1.** Sessions 50–53 record Token animation and launcher integration, including firing both weapons while swinging, rapid reattachment, pause and retry. Sessions 54–56 cover the Python and MP5 models and static grip checks. Reuse that evidence when planning remaining tests. It does not verify new damage rules, the timed switching transition or animated clearance.

## What changes in play

Keep the Windows single-player Unity 6.3 URP game, side-on 3D world, planar movement and existing route. Start with the revolver, encounter the dead end, return to the car for the launcher, climb and fight across roofs, pass the street checkpoint, learn enemy pull, expose the guard, pass the gate and collect the SMG. Keep the optional tunnel rejoin, second checkpoint, final fight and exit. Target 10–25 minutes for the eventual demo. HA04 does not extend the level to force that duration.

| Area | Saved baseline at audit | Phase 1 target |
|---|---|---|
| Damage | Token and boss each have 6 health. Eight ordinary enemies have 3 each. A damaging hit or hazard takes one point. | Use max HP, current HP, fixed damage per weapon and separate fall damage. See the table below. |
| Survival | Checkpoints store progress without healing. Retry restores health and encounters. | Retain those rules. Add a reusable automatic lantern, low-health feedback, defeat pose, cue and fade within the existing delay. |
| Weapon selection | Immediate change, switch-frame suppression and a release requirement for held automatic fire. | Short lower/raise transition. Preserve held aim. Resume automatic fire on readiness. Require a new semi-auto click. |
| Grapple and pull | Instant gameplay attachment, climb, swing, release and a separate enemy yank. | Retain physics and aim independence. Animate the launcher, rope, retraction and lean. Highlight only valid targets. |
| Tutorial | EnemyPullTutorial pans the camera and requires E to continue. | Remove the forced cinematic and acknowledgement. Teach every core action when first needed during play. Keep E for pickups. |
| Rifle | Six rifle soldiers. Scene warning 1.45 s, interval 1.5 s, range 12 m. | Show preparation, track then lock, allow pre-lock cancellation and temporary protection from repeated interruptions. |
| Shield | Two shield guards. Pull opens the guard for 2 s. | Preserve the window and hit rules. Show the shield displaced and highlight it directly while guarding. |
| Warden | Range 9 m, warning 0.75 s, burst 1.5 s, pause 2.5 s, shot interval 0.45 s. Final hit blocked until two openings. | Remove the minimum-opening check. Use HP, a committed tracking burst, a visible warning and one cosmetic armor break. |
| Defeat and escape | Encounter reset and boss-gated exit control progression. | Immediate gameplay defeat, visible inert casualties, authored drops and cinematic feedback. Kill the Warden **and** cross the exit to win. |
| Presentation | Prototype HUD, prompts and end screens use OnGUI. | Bind the new interface to existing owners. Add contextual teaching, pause, settings, credits and sound. Keep the playable menu-to-escape flow. |

Baseline evidence in [game scripts](../../../../AI_Driven_CaveOfGold/Assets/_Game/Scripts/) includes TokenHealth, PlayerWeapons, HookSwing, EnemyPullTutorial, FirearmSoldier and MinigunBoss. Inspect Kroskow.unity overrides before using script defaults. Earlier [retry](Specs/health-death-and-checkpoint-retry.md), [switch](Specs/smg-unlock-and-switching.md), [hook](Specs/hook-swing.md), [rifle](Specs/firearm-soldier.md) and [boss](Specs/minigun-boss-and-escape.md) acceptance tests need reconciliation when their mechanics change.

## Combat values recovered from Phase 1.7

Questions 20–24 and their replies settle the previous gaps. Q22 selected balanced preset A for the first playtest. These are configurable starting values. The earlier 100 HP / 20 damage example illustrated the system.

| Actor | Starting and maximum HP | Weapon | Damage per hit |
|---|---:|---|---:|
| Token | 100 | Python revolver | 40 |
| Token, same health pool | 100 | MP5-style SMG | 20 |
| Rifle soldier | 100 | Semi-automatic battle rifle | 15 |
| Shield soldier | 100 | Defensive only | — |
| The Iron Warden | 1,000 | Minigun | 10 |

- **Q20, armor.** On the first crossing to 30% HP or lower (300 at 1,000), release chest and both shoulder plates together. Test a hit from 320 to 280 as well as an exact 300. Play sparks, localized smoke and a metallic crack once. Restore plates and trigger state on retry. No armor meter, damage reduction, damage bonus, interruption or phase change.
- **Q21, damage.** Each weapon has one configurable damage stat. No random range, critical or headshot multiplier for submission. Unguarded soldiers take 3 revolver or 5 SMG hits. The Warden takes 25 or 50. These are arithmetic checks before playtesting.
- **Q23, missed swing or fall.** Apply 15 HP independently of rifle damage. Return to safety if alive. A lethal fall follows normal defeat and retry. This is separate from the 25 HP warning.
- **Q24, recovery.** No refill on checkpoint activation or new healing system. Retry from the active checkpoint or start at full health with earned unlocks. Preserve the existing one-second retry and spawn protection. Reset affected encounters, bodies, gear and attack state.
- **Q25–26, feedback.** Reduce all bars immediately, followed by a delayed amber damage trail. At 25 HP or below give Token a subtle pulsing dark-red vignette and faint heartbeat. Clear on death or recovery.

## Controls, timing and priorities

- A/D move, Space jumps, Left Ctrl aims at the cursor, left click fires the Python once or hold for SMG fire. 1/2 select unlocked weapons. Keep current movement and shot handling except for the explicit changes. No ammo or reload system.
- Face travel normally and cursor while aiming. Backpedal at normal speed with separate upper-body aim. Make the visual 180° turn about 0.12 s while gameplay responds immediately.
- Switch over about 0.25 s. Update the single weapon icon on input. Dim the crosshair to about 40% until ready. Ignore extra switches and block shots during the transition. Grappling takes priority while the switch finishes in the background. Respect the new weapon’s trigger mode and restore the aiming pose if still held.
- Hold right mouse on an anchor. W retracts the line mechanically, S descends and release detaches. Preserve the existing Space release behavior. Aim and shoot independently throughout. Show rapid hook deployment and rope extension in about 0.10 s without delaying attachment. After unlocking pull, right-click a valid enemy for one yank. Lean back briefly with launcher arm extended.
- Weathered gold marks identify anchors. Add a warm eligible glow, then a brighter targeted marker. A targeted pullable enemy gets a gold hook and rim. Highlight a raised shield directly. Never offer a pull on the boss.
- Use physical pickups, pulsing gold rims and contextual E prompts. Acquire immediately with a brief reach. No control lock. Passing either expedition lantern automatically activates it with warm light, compass notification and sound.
- Gameplay owns motion, firing, hits, pickup, hook state and death. Animation can gate equip and enemy preparation with configurable timeout recovery. Death overrides other actions. Flinches are short upper-body overlays. Start blends at 0.05–0.15 s and tune in play.

## Encounters

**Rifle soldier.** Raise from low ready to the shoulder during the warning. A thin translucent crimson line intensifies, stops at cover and disappears on firing or interruption. T07-B tuning supersedes Q89 and Q195. Track for 0.45 s, then lock for 1 s before firing. The full warning lasts 1.45 s. Losing sight before lock cancels. Damage before lock interrupts preparation, then grants about 1.5 s immunity to further interruptions only. Damage and flinch still apply. After lock, commit to the point unless killed. Intervening cover can take the shot.

**Shield soldier.** One-handed guard, free arm behind the shield, no shooting. Pull outward and downward to expose the torso for two seconds, then recover deliberately. Both ordinary roles share a short death motion. Animate separate rifle and shield drops beside them. Bodies and equipment stay inert until their encounter resets.

**The Iron Warden.** Wait for sight. Commit once spin-up starts. Brace and accelerate the barrels for 1.5 s with a thicker intensifying crimson line and rising mechanical sound. Hide the line at first fire. Shoot for 4 s. Track at up to 32°/s throughout spin-up and fire (T08-E2). Continue at the last visible point behind cover and resume capped tracking on reacquisition. Recover and spin down for 2.5 s. Require sight to start again. Tune all durations. No pull or nonlethal attack interruption, including armor break. Use metallic hit effects and sound. On death drop the minigun, kneel, fall forward, extinguish the visor and play a heavy impact.

## Art direction and characters

**1.1 and 1.5.** Style K, Smooth Stylized Realism. Suspenseful, melancholic, cinematic. Natural proportions, economical meshes, soft organic shading, defined hard edges, small bevels and restrained wear. Avoid visible triangulation, outlines, excessive detail and changing costume damage. Fixed cloudy, dry late-autumn blue hour. Cool ambient shadows, warm amber lamps and windows. No rain, puddles, wet reflections or snow. Try natural rendering before adding post-processing.

**Q33 color history.** The six current core swatches are navy #172536, slate #496780, mist #91A8B8, brass #D2A354, ivory #EFE6D2 and crimson #A32E38. The original eight also specified leather #694634 and military green #394D38. Keep these two as material references following the consolidated review. The early sunset proposal was replaced.

**1.2, Token.** Retired treasure hunter, 50–55, 1.80 m, athletic, broad shoulders, muscular arms, slightly smaller hands. Swept silver-gray sculpted hair with darker roots, textured salt-and-pepper beard, weathered face, wrinkles, eyebrow scar and serious static expression. Open worn brown leather jacket with shoulder patches, sleeves to elbows, open-neck beige shirt, reinforced charcoal cargo trousers, brown combat boots, belt and compact pouches at right hip and lower back. Bare hands, right wristwatch. No hat, gloves, scarf, extra satchel or deliberate gold trim. Keep separate hair and future head attachment possible. One clothed mesh, removable functional gear, no live clothing or hair physics.

| Equipment | Appearance and behavior |
|---|---|
| Large-frame Python | Six-inch barrel, exposed hammer, brushed gunmetal, dark walnut. In hand when equipped, otherwise visible in the left shoulder holster if produced. Developer deferred holster production to Should. |
| MP5 | Dark metallic finish, black furniture, curved magazine, retractable stock, subtle fictional markings. Hidden when unequipped. Rest on a military crate before collection. |
| Grappling launcher | Left forearm, visible permanently after acquisition. Compact enclosed rectangular mechanism, rounded bevels, worn gunmetal, leather straps, folding three-prong steel hook and dark climbing rope. The throwable version is outside submission. |
| Starting fit, Q74 | Python 30 cm, extended MP5 68 cm, launcher 22 cm, deployed hook head 14 cm, rope diameter 10 mm. Adjustable visual scale. Use reviewed production fits over planning estimates. |

**Token motion.** Relaxed alert idle, lowered weapon, breathing and weight shift. Athletic forward lean, purposeful strides, separate takeoff, airborne, falling and landing poses. Swing with velocity-dependent lean, moving legs, left arm to anchor and independent right-hand aim. Fall back to a bent-leg hanging pose with procedural rotation. Weapon-only recoil, stronger on Python and smaller rapid kicks on MP5, no accuracy change. Brief directional upper-body flinch, reduced on rope. Stagger onto one knee within the defeat fade, simpler airborne pose.

**1.3, military.** Fictional recurring authoritarian force inspired by the 1960s–80s. No approved faction name. Replace historical symbols with the black split hexagon and central diamond on both crimson upper-arm patches. Repeat insignia on helmet, shield, vehicles and installations with context-appropriate colors. Subtle crimson collar accents. Shared 1.80 m including helmet, same face, forest-green uniform, black leather harness and pouches. Separate rounded matte green flared steel helmet with worn rim and black leather strap. Rifle soldier has exposed face. Guard adds tinted half visor over eyes and reinforced matte gunmetal 85 × 145 cm shield with angled corners, protected window and crimson emblem.

**Warden.** 2.10 m armored. Enclosed steel helmet, dark faceplate, dim narrow crimson visor, heavy bolted industrial plates with restrained crimson marks. Detachable shoulder, chest and thigh assemblies, backpack, six exposed rotating barrels in reinforced gunmetal housing and curved feed belt. Deform belt simply with aim, use a fixed curve if needed.

## Kroskow and the escape

- **1.4.** Inhabited Eastern European historic town with evacuated streets. Narrow cobbles, aged plaster over brick, faded paint, chimneys, balconies, shutters, overhead wires and lamps. Bare trees, sparse copper leaves, faded ivy, moss, occasional flower boxes, laundry, bicycle or interrupted stalls. Keep occupation subtle with occasional faction banners, patrols and sparse equipment. No civilian NPCs. Keep decoration sparse.
- **Kit.** Residential, commercial, historic masonry and industrial/service facades. Use a 1 m grid with adjustable ends. Flat traversable terraces in front of pitched terracotta roofs, flat industrial roofs with trim. Permanent cutaway rooms, covered courtyards and archways. Optional brick maintenance tunnel with pipes, cables and warm utility lamps. Match civilian, architectural or military cover to context. Preserve dimensions, sightlines and ten anchor positions with beams, brackets, pipes or balconies as supports and standardized gold-marked iron hooks.
- **Props.** Rounded sand-beige 1960s European sedan, chrome trim, open trunk with a worn leather case that stays empty after collection. Six-wheel green transport with olive canvas bed and faction emblem. Two industrial rolling shutters with steel slats, guide rails, crimson insignia and mechanical cues. Universal brass expedition lantern with compass, emission pulse and small light, reusable outside Kroskow.
- **Final encounter.** Fortified bridge beyond the town gate replaces the square and open-road studies. Steel trusses, elevated maintenance platforms and stone cover support swinging and evasion. Forested ravine below, evergreen trees, mist, hills and limited copper foliage. Preserve the locked escape and route boundaries.
- **Depth.** Modular 3D foreground and play space with three painted environments, streets, skyline and ravine. Three repeating layers each, shared skies and concealed transitions. Place painted clock tower and hilltop fortress independently. Glimpse the tower early, show both on rooftops and bring the fortress forward before the escape skyline. Paint fog into distant layers and reduce contrast with depth. Keep gameplay clear. Start parallax around 60% nearby, 30% distant and 10% far with little vertical drift. Keep gameplay motion minimal, concentrating on reusable chimney smoke and subtle light movement. Reserve richer atmosphere for screen art.
- **Lighting and camera.** Bake environmental light, use probes on moving actors, selective real-time lighting and soft shadows. Preserve orthographic size 5, 15° downward tilt and vertical framing. Adapt width to aspect ratio.

## Interface, sound and effects

**1.6, Minimalist Explorer.** Thin brass borders and compass details. Cormorant Garamond Bold engraved brass title with custom vector compass in the O of GOLD, SemiBold headings. Source Sans 3 Medium buttons, SemiBold HUD, Regular tutorial and credits. Use local Google Fonts with SIL OFL files. Ivory text, brass hover, small compass selector. Reusable ivory silhouettes with brass accents, outlined keycaps and highlighted mouse buttons. Anchor UI to 1920 × 1080, support 16:9, 16:10 and 21:9, keep at least 3% margins.

- Continuous crimson health, brass trim, top left, no digits or segments. One weapon icon beneath. Thin ivory ring crosshair, center dot and dark outline. No permanent hook icon. Small enemy bars for three seconds after most recent hit. Warden name, emblem and bar at bottom center during encounter.
- Pickup and unlock icon plus name top center for about two seconds with fades. Contextual bottom-center translucent teaching prompts yield space to boss UI. Dismiss on successful action and remember learning through retries.
- Title screen with stationary Token on right overlooking Kroskow, navigation on left, separate fog, smoke and leaves. Play, Settings, Credits, Quit. Manually scroll credits over darkened art using the asset log.
- Escape freezes gameplay under translucent navy. Resume, Settings or Main Menu. Confirm abandoning a run. Continue Playing resumes. Shared Audio and Display tabs. Persist master, music, SFX, resolution and fullscreen. Roll back unconfirmed display changes after 15 real-time seconds even when paused. No rebinding for submission.
- One-second fade to black and descending defeat cue precede Retry and Main Menu in Kroskow. Tests and Placeholders retains automatic retry. Victory fade, ascending cue, “Escape from Kroskow — Mission Complete” and Return to Main Menu. Earlier misty forest departure illustration was consolidated into reused or adapted Kroskow art.
- T11-A supersedes the earlier single-loop decision. Menu, exploration, combat and Warden music are required alongside UI audio. Reuse a suspenseful, melancholic orchestral motif with restrained military percussion. Crossfade between states. Keep wind, leaves, distant bells and town sounds quieter in play, attenuate indoors and accent bridge wind. Use short brass chimes for outcomes.
- Center player feedback, position world and enemy sounds. Use subtle mixer ducking. Pause suspends gameplay audio, keeps UI audible and drops music to 30% of current volume. Procedural effects and cleared samples, one base per effect with pitch and volume variation, one universal footstep. Four nonverbal sources, Token exertion and pain, shared soldier pain and death, pitch-adjust for Warden. Flag sourcing gaps. No dialogue.
- Unity Particle System, procedural textures and reusable presets. Brief stylized randomized muzzle flashes, light smoke, limited-range shadowless lights less often on automatic fire. No casings. Short fading luminous tracers, warm gold for Token, orange amber for enemies, brighter for Warden. T11-B revision: trace every shot on all four weapons. Retain muzzle illumination every third SMG shot and every fifth minigun shot. Tune length, brightness and duration separately.
- Restrained blood, physical reactions and brief material flashes. Temporary surface particles, metallic, solid and soft sound groups. No persistent bullet holes, dismemberment or decals. Landing dust, swing-release streaks and adjustable brass rim shader. Keep three variation families, seeded material color and wear, combat reactions and effects, and pitch and volume.

## Production decisions and limits

- **Order and scope.** Finish P0 from menu to escape, then P1 refinements, P2 only with time. Simplify while retaining identity. Validate Blender with the launcher and full-body Token first. Revisit vehicle sourcing after that trial. Characters take precedence over weapons for generation. The planned implementation split was Phase 3 combat and character rules, 4 environment, 5 interface and tutorial replacement, 6 sound, 7 effects including plate release, 8 final checks. Preserve the regression scene. No multiplayer, new levels, motorcycle or military-to-monster transition here.
- **Cost.** Existing ChatGPT Plus allowed with disclosure, no extra spending. Reuse approved visual references, retain provenance. Flexible image estimate of 17 (4 Token candidates, 2 refinements, 6 background sources, 2 landmarks, 3 menu candidates). Review additional iterations. Reserve all ten planned Meshy attempts for characters, four for Token and six emergency reserves, at a planning rate of ten credits each. Verify current terms, balance and export rights before use. This allocation is not the live balance.
- **Source decisions.** Original generated Token, shared Tactical_Beard soldier foundation customized in Blender for both roles and Warden. The selected soldier needs rigging. Remove historical symbols including texture details and test weights and clothing. Python by notcplkerry, MP5 by Long Nguyễn, M1-style rifle by Syntaxes of Play. Procedural launcher, equipment and minigun, TastyTony M134 fallback. The earlier proposal to generate weapons and all military bodies was superseded. Prefer Blender and CC0 inputs from Poly Haven or ambientCG over earlier cloud texturing plans.
- **Permissions.** Prefer CC0, allow verified CC BY with attribution. Check the exact file, derivative, export, distribution and credit terms. Record sources, prompts, versions, costs, modifications, licenses and required notices. The gallery is reference evidence only. Expand tools on demand after review. Refine in Blender before using further credits or proposing an alternate model.
- **Storage.** Keep approved originals and meaningful iterations under ArtSource outside Unity Assets. Use type prefixes, category and asset folders, shared resources, versioned sources and stable Unity filenames and GUIDs. Standard Git first, selective LFS only with verified free allowance and protection against overages.
- **Automation.** Script repeatable Blender cleanup, UVs, rigging, corrective work, pose checks and exports. Inspect exceptions visually and retain rollback copies. Use a symmetrical clothed A-pose at about 45° with no equipment. Automatic skinning with scripted corrections. Test bends, reach, twist, grips, running, hanging, guarding, kneeling and bracing from side and front. Prioritize camera-visible deformation. Preset hands with simpler poses if needed.
- **Animation.** Standard Unity Humanoid skeletons, shared in-place clips with role overrides, root motion off. Quaternius first. Reuse → adapt → blend body regions → procedural Animation Rigging constraints → author in Blender → approved simplified pose. FBX production models, separate mesh-free FBX per exported action as the original plan. Check later task records for actual Unity clip formats. Functional pivots, shared sockets and adjustable offsets. Independent simple gameplay colliders with separate shield collision.
- **Materials.** Simplified URP Lit PBR, selective normal, occlusion, metal and smoothness maps. Dedicated hero and weapon sets, shared military and environment materials, selective atlases. Check lightmap UVs separately. Reusable import presets for developer application and agent verification. Profile before adding LODs.
- **Review.** Developer checks the concept before generation, model before major cleanup, then the integrated result under gameplay camera and lighting. Maintain a spec, plan, branch, tests, DevLog and PR per implementation task. Developer approves commits and pushes separately and merges PRs. The consolidated planning tasks were 1.10a asset documents, 1.10b design alignment and 1.11 agent rules.

### Initial performance and art budgets

Target 1080p at 60 FPS on a mid-range gaming PC, about 16.67 ms per frame. Start Canvas Scaler match at 0.5 and validate down to 1280 × 720. These original Q36–37 estimates are provisional. Use later reviewed inventory and import decisions for individual files.

| Asset | Triangle target per model | Texture target |
|---|---:|---|
| Token | 25,000 | 2K |
| Rifle soldier | 15,000 | 1K |
| Shield soldier with shield | 18,000 | 1K |
| Warden | 35,000 | 2K |
| Individual weapon | 5,000 | 1K, also equipment |
| Environment and small props | Profile in scene | 1K–2K tiling, 512 for small props |
| Painted layer | — | 4096 × 2048 |
| Screen illustration | — | Original 2560 × 1440 source target, UI-05 shared 1920 × 1080 output |

## Reconciliation notes

| Earlier evidence | Reading for production |
|---|---|
| Handbook and backlog left balance, 15 HP and armor unresolved. | Original questions 20–24 settle the first playtest values above. Final tuning remains open. |
| Original shield scene and shot list kept cinematic framing. | Phase 1.7 explicitly removes the forced sequence. Keep the encounter, teaching, gate and reward. |
| Early wooden rifle, then black synthetic study CON-002 C, then M1 source choice. | Follow the reviewed wooden-stock WPN-03 in ArtStyle and the reference catalog. Keep semi-automatic behavior. |
| A dedicated forest victory study and separate screen art were discussed. | Consolidated production review and UI-05 reuse Kroskow. Keep the bridge and forested ravine setting. |
| Early shot feedback omitted smoke. | Later muzzle-flash decision permits subtle smoke. No casing ejection or detailed mechanical cycling. |
| Early vehicle download preference and generated-weapon plan. | Vehicle method deferred, specific downloaded weapons and procedural minigun selected. Selection alone does not clear distribution. |

**Still requires evidence.** Balance and timings need playtesting. Vehicle method, missing clip coverage, final recordings, rights and profiling depend on production trials. The audit restores the documented intent without certifying those results or changing runtime behavior.
