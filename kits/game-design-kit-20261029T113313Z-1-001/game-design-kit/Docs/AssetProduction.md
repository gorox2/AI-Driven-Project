# Asset production — Cave of Gold

**HA04 · Task 1.10a** · [Creative targets and inventory](ArtStyle.md) · [Source register](AssetLog.md) · [Spec](Specs/ha04-asset-planning.md)

These are production instructions and future checks. They do not claim a model, toolchain, performance target or gameplay change has been validated.

## 1. Production principles

Finish a coherent P0 run from menu to escape first. Then refine P1 and add P2 only if time permits. Preserve the approved identity when simplifying. Get developer approval for replacements. Evaluate defects at gameplay distance, including wide shots, the shield approach and both facing directions.

1. Developer approves the concept before 3D credits are spent.
2. Developer approves the model before substantial cleanup and rigging.
3. Developer approves the integrated result under actual camera and lighting conditions.

At each stage show the comparison, known limitations and remaining cost. Keep the original reference and decision history. No additional spending. The developer selects results, approves each commit and push, and merges each task PR.

## 2. Tools and additions on demand

**This lineup can expand on demand.** When a production gap appears, propose the smallest useful addition. Record its purpose, official terms link, actual plan, free limits, publication and redistribution rights, required credits, training controls, export compatibility and fallback. Obtain developer approval before using a new tool or pack. Add the decision here and link actual outputs in the log. A tool approved for one purpose does not clear every asset or service it offers.

| Tool or source | Agreed use | Limits and checks |
|---|---|---|
| [ChatGPT Images](https://openai.com/policies/terms-of-use/) | Existing Plus plan for concepts and artwork. Developer reports lecturer permission. | Check available limits and disable training in [Data Controls](https://help.openai.com/en/articles/7730893-data-controls-in-chatgpt) before production. |
| [Meshy 6 Lite](https://help.meshy.ai/en/articles/15696428-what-is-included-on-the-free-plan) | Mesh-only Token generation on Free. Six emergency attempts reserved. | Verify [rates](https://help.meshy.ai/en/articles/10000507-how-many-credits-does-each-generation-task-cost), downloads and [terms](https://www.meshy.ai/terms-of-use) first. Plan for 100 credits and ten untextured downloads per month. Confirm [training opt-out](https://help.meshy.ai/en/articles/15724182-is-meshy-safe-and-private-data-and-training-faq) before uploads. Avoid community sharing. |
| [Blender](https://www.blender.org/download/) and Python | Primary geometry, UV, materials, rigging and FBX workflow | Verify installation, version, scripts and exports during Phase 2. No paid extensions. |
| Unity 6000.3.28f1, URP, TextMesh Pro, Particle System | Integration, gameplay presentation, UI and effects | Use Editor operations through Unity CLI. [Animation Rigging 1.4.1](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.animation.rigging.html) planned separately. |
| Quaternius Standard | First source for shared clips | Inspect actual free clips, skeleton and license before retargeting. |
| Poly Haven and ambientCG | CC0 material inputs | Check each item and preserve its source. No reliance on paid texture exports. |
| Google Fonts, SVG and code | Local fonts, vectors, procedural textures and SFX | Include both font notices and log generated derivatives. |
| Sketchfab and itch.io | Specific selections in [AssetLog](AssetLog.md) | Verify author and exact file license per asset. Exclude ripped content. |
| Kenney and CC0 music candidates | Audition before selection | Verify individual samples, redistribution and loop quality. |
| AccuRIG or local AI | Conditional fallbacks only | Clear export and editable-source rights first. Local 4 GB VRAM is below the [TripoSR default estimate](https://github.com/VAST-AI-Research/TripoSR). No local installation assumed. |

Avoid raw Mixamo library redistribution without clearance. Exclude noncommercial-only sources and tools with blocked production exports. Recheck material terms when a plan changes. The [generation budget](ArtStyle.md#generation-budget) governs spending. If credits run low, refine in Blender first and propose a cleared alternative only if necessary.

## 3. Repository and source management

- Store originals at repository-root `ArtSource/` outside Unity. Use category and asset subfolders, keeping exact tool filenames under unique version folders such as `ArtSource/Characters/Token/Originals/v01/`. Preserve every used original untouched. Never rename, overwrite, move or delete it.
- Edit a copy. Keep versioned milestones such as `ArtSource/Characters/Token/Working/SK_Token_v02.blend` and useful rejected comparisons. Archive selected milestones as new files. Keep caches, disposable exports and unnecessary duplicates outside the archive. Inventory reference names are logical labels if a service assigns a different filename. Record the mapping.
- Export stable names under the [inventory](ArtStyle.md#whole-game-asset-inventory) folders. Prefix skinned meshes SK, static meshes SM, materials M, textures T, animations AN, controllers AC, prefabs PF, audio SFX/AMB/MUS, icons ICO, backgrounds BG, shaders SH and effects FX or VFX. Preserve Unity .meta identities and verify references after replacement.
- Prefer ordinary Git. [Review sizes](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github) above 50 MiB and keep regular files below 100 MB. Check actual owner quotas, projected versions and bandwidth, and a verified zero-overage spending block before [selective LFS](https://docs.github.com/en/billing/concepts/product-billing/git-lfs). If uncertain, defer tracking and choose a smaller compliant source with approval. Never discard a required original or silently enable charges.

## 4. Blender automation

Run reviewed scripts against a working copy. Record input version, tool version, settings, before/after triangles, dimensions, materials and export path. Avoid destructive operations on a shared mesh or rig.

1. Inspect scale, axes, disconnected shells, normals, UVs, bone influences and material boundaries. Identify intended moving pieces first.
2. Remove verified duplicates and loose debris, repair normals and simplify only where needed. Preserve joint loops, silhouette, grip surfaces and attachment points. Compare the same camera angle before and after.
3. Keep valid UVs. For failures, automate unwrap and seam adjustments, inspect a checker pattern and rebake affected maps. Use simple procedural materials if refinement does not improve gameplay readability.
4. Set functional pivots at ground level between feet, primary grip, cylinder/barrel axis, shield handle, rope connection, module corner, prop base or gate hinge. Check negative scales and transforms without breaking a bound skeleton.
5. Export selected production geometry to FBX in metres. Reimport into a clean preview and compare to a 1 m cube. Check orientation, material slots and missing references.

## 5. Characters and Phase 2 trial

**Token first.** Compare four or fewer reference candidates with the approved lineup. Keep one selected anchor. Prepare clean reference views as needed. Generate one untextured mesh at a time. Review silhouette, hands, face, separable equipment and material regions before using another attempt.

Use one clothed body, separate sculpted hair and functional equipment. Beard detail follows the face texture. Preserve a head attachment if practical. Fit an existing rights-cleared human skeleton, bind automatically and correct weights with scripts. No facial rig, hair simulation or cloth simulation.

**Military family.** The selected Tactical_Beard source is unrigged. Apply the same skeleton workflow. Remove historical insignia from geometry and every relevant texture on the derivative. Fit new helmet, harness, patches and visor. Derive the Warden from the body, refit proportions and armor, and repeat pose checks at 2.10 m. Keep the breakaway chest, shoulder and thigh assemblies separate.

Generate side/front pose sheets for idle, running, crouch, kneeling, elbow and knee bends, overhead reach, twist and aimed grip. Include Token hanging, shield displacement and Warden bracing. Fix visible clipping and collapsing joints. Minor close-up-only flaws can remain documented.

## 6. Animation and gameplay interfaces

Inspect Quaternius Standard first. Retarget compatible motions to Unity Humanoid. Preserve compatible skeletons. Export one in-place FBX per skeletal animation without a duplicate character mesh. For gaps, adapt a nearby clip, layer Unity poses and procedural constraints, then use a simplified readable pose or Blender correction. A hanging pose with procedural body rotation is the swing fallback. Review remaining gaps before adding sources.

- Use code-driven movement, shared locomotion with overrides, relaxed alert breathing, forward-leaning run, dedicated backpedal, separate takeoff, air, fall and landing. Face travel normally and cursor while aiming. Start with rapid smooth turns and configurable 0.05–0.15 s blends.
- Gameplay owns movement, firing, damage, hook state and immediate pickup. Animation coordinates switching and enemy preparation with timeout recovery. Synchronize cosmetic sounds to motion. Death takes priority, hit reactions remain brief upper-body overlays.
- Preserve [hook independence](Specs/hook-swing.md). Launch visibly, lean back briefly, swing and let the launcher lift Token by retracting the rope. Allow aiming and shooting while attached. Hook takes priority over switching while switch completion continues in the background.
- Lower and raise weapons procedurally. Ignore extra switch requests, preserve held aim and block fire until ready. Resume held automatic fire, require a fresh semi-automatic click. Use grip presets and simplified hands if finger bones fail.
- Soldier gear falls beside the body using authored motion. Keep ordinary bodies until encounter reset. Token staggers and drops to one knee during the existing retry. The Warden drops the weapon, kneels, then falls forward. Gameplay defeat is immediate.

### Targets for later combat specs

Preserve [checkpoint ownership](Specs/health-death-and-checkpoint-retry.md), unlocks, shield guard, boss pull immunity and exit conditions. Current prototype values are not production tuning. Replace uniform one-point hits with configurable damage per weapon. Keep a separate hazard value. Use the [Phase 1 playtest table](Phase1Decisions.md#combat-values-recovered-from-phase-17) as the starting point. Tune after playtesting.

- A missed swing or fall costs 15 HP. Configure this independently of the rifle, which also starts at 15 damage. The low-health warning starts at 25 HP or below.
- Soldier raises the rifle from low ready. Track for 0.45 s, then lock for 1 s. Lost sight cancels before lock. A hit before lock cancels preparation unless within the configurable 1.5 s interruption immunity. After lock, fire at the committed point unless defeated. Cover intercepts shots.
- Warden uses higher health in place of the prototype's minimum two openings. Use 1.5 s spin-up, 4 s sustained fire and 2.5 s recovery. Commit at spin-up, track at up to 32°/s, target the last visible point while hidden, and resume capped tracking when exposed. Wait for contact after recovery. No interruption on armor break. On first reaching or crossing below 30% HP (300 of 1,000), release the full detachable set once with sparks and smoke. No extra armor meter.
- Reconcile these targets with [boss](Specs/minigun-boss-and-escape.md), [rifle](Specs/firearm-soldier.md) and [switching](Specs/smg-unlock-and-switching.md) specs before implementing. Verify both weapons can finish the fight and reset restores plates and state.

## 7. Weapons and equipment

**Phase 2 launcher test** — Script a usable launcher with curved housing, bevels, materials and attachment points. Check hand alignment, rope origin, orientation, FBX round trip and side-camera readability. Review the result before choosing how to make the vehicles.

Use separate equipment sockets and configurable offsets. Fit both hands for long weapons. Keep MP5 faction marks legible. The developer deferred left shoulder holster production to Should. It does not block weapon fitting. Set a cylinder pivot if the mesh permits. The M1-style rifle uses semi-automatic gameplay. Build the Warden's minigun procedurally with rotating exposed barrels, industrial housing and a curved belt between pack and weapon. Test clearance across aiming and death poses. The licensed TastyTony model is the fallback. No casing or ammunition system.

## 8. Environment production

Align a 1 m kit and adjustable ends to current collision and [route beats](Specs/kroskow-route.md). Reuse shared tiling PBR materials with restrained color and wear variation, selective normal, ambient occlusion, metallic and smoothness maps, and small atlases for related props. Check lightmap UV overlap separately.

Preserve cover height, pickup access, both checkpoints, missed-swing recovery and the optional tunnel rejoin. Dress the existing final encounter as a fortified bridge. Preserve its swinging, climbing, cover, gate and escape functions. No level-length expansion. Test far/mid/near repeats from both camera extremes. Keep landmarks separate. Bake environment light and profile selective real-time accents. Vehicle sourcing remains open until the launcher test.

## 9. Interface production

Use the Minimalist Explorer treatment with thin borders and restrained brass. Cormorant Garamond Bold for the title, SemiBold for headings. Source Sans 3 Medium for buttons, SemiBold for HUD text, Regular for tutorials and credits. Keep local license notices. Use static weight files if needed for font import.

- Bind presentational UI to existing state owners. Replace legacy OnGUI output in TokenHealth, PlayerWeapons, MinigunBoss, EscapeExit, SmgPickup, HookPickup, DeadEndHookReminder and EnemyPullTutorial without duplicating state.
- Top left continuous crimson health with brass border, no numbers or segments. Immediate reduction with delayed trail. At 25 HP or below, pulse a subtle red vignette and faint heartbeat. One weapon icon beneath health changes on input. Circular ivory crosshair with center dot and dark outline dims to about 40% during switching. No permanent hook icon.
- Damage shows overhead enemy bars for three seconds from the last hit. Bottom-center boss bar carries the Warden name and emblem. Show unlocks and pickups top center for about two seconds. Show contextual key prompts when each core mechanic is first needed. Replace the forced enemy-pull camera sequence and confirmation with a prompt during uninterrupted play. Dismiss on success, remember completion through retries and avoid overlap with boss UI.
- Play, Settings, Credits, Quit. Escape freezes gameplay and offers Resume, Settings and Main Menu. Confirm return. Restore time and input correctly. Persist master, music and SFX volumes, resolution and fullscreen. Revert unconfirmed display changes after 15 real-time seconds even while paused.
- Scroll credits manually over darkened menu artwork. Resolve every required credit from the log. Coordinate defeat cue and one-second fade with the existing retry timer. Victory fades to Kroskow with “Escape from Kroskow — Mission Complete” and Return to Main Menu.

## 10. Audio production

Use the original procedural renders in [render.py](../../../../Tools/Audio/render.py). Pair each [inventory event](ArtStyle.md#runtime-effects-and-audio) with a cue, including failed traversal, unlocks, checkpoint, pause and recovery. Keep voices minimal. Keep gun reports independent of impacts.

Code ascending victory and descending defeat jingles. Use a town bed, enclosed tunnel and stronger ravine wind. T11-A uses four original procedural score loops with a shared motif. Test slider routing, seamless loops, repeated shots, pitch variation, voice caps and reset cleanup. The Unity Resources root is `Assets/Audio/Resources/Audio/`.

## 11. VFX and procedural variations

Use Unity's built-in Particle System with procedural textures. Short randomized yellow-white flashes, orange edges and slight smoke. Limit real-time light rate and radius, with shadows disabled. No persistent debris or casings.

| Weapon | Tracer interval | Appearance |
|---|---|---|
| Python | Every shot | Golden-yellow |
| MP5 | Every shot | Golden-yellow |
| Battle rifle | Every shot | Orange-amber |
| Minigun | Every shot | Brighter orange-amber |

The T11-B revision supersedes the earlier tracer intervals. Keep the reduced automatic muzzle light rates. Tune speed, length, thickness, glow and duration independently. Tracers fade and end at the hit. Gameplay determines damage. Thin red warning line on rifle, thicker on minigun, intensifying through preparation and stopping at cover. Remove on firing or cancellation.

Use masonry dust, sparks on metal, wood splinters, glass fragments, ground dust and a generic fallback. Share three sound classes across surfaces. Small blood particles and directional reactions on unarmored hits. Use metal feedback on the Warden. Add short material flashes, adjustable shared rim light, subtle landing dust and release streaks.

Demonstrate at least two distinct code variations. First, show identical props with bounded tint and wear changes. Second, replay the same impact sample with controlled pitch variation. Record the script, parameter ranges and observed results when implemented. Hit flashes and randomized particle shapes give additional examples.

## 12. Unity import and optimization

The developer copies selected production derivatives, checks them in the Inspector one folder at a time and applies settings. The agent compares actual settings with these targets and reports deviations. No automatic import changes. Scene and prefab edits use the Unity Editor through Unity CLI, followed by save and Game view capture.

| Destination under Assets | Starting settings and checks |
|---|---|
| Art/Characters, Weapons, Equipment, Environments | FBX, 1 unit per metre, shared external URP materials, normals checked, no automatic gameplay colliders. Humanoid on people only. Verify static lightmap UVs where baked. |
| Character animation subfolders | Humanoid, matching avatar, in-place clips, loops only for cyclic movement. Check feet and grips. |
| Art/Shared and model texture folders | Proposed 2048 maximum for important actors, 1024 for tiled surfaces and ordinary props. sRGB on color, linear masks, normal map type for normals, mipmaps and bilinear filtering for world textures. Compare compressed output at gameplay scale. |
| Art/Backgrounds | Bilinear, preserve alpha where needed, horizontal repeat for tiling layers, clamp independent cutouts. Check parallax seams. |
| Art/UI | Sprite for raster UI, bilinear, no mipmaps, preserve alpha, define panel slicing borders. Proposed 100 reference PPU for UI sprites, uncompressed for sharp icons. Validate at 1080p and lower resolutions. |
| Art/VFX | Small alpha masks, bilinear, clamp unless deliberately tiled. Check overdraw and pooling. |
| Audio/SFX | Mono for positional cues, Decompress On Load, PCM for short clean cues or ADPCM after listening tests. |
| Audio/Music and Audio/Ambience | OGG Vorbis streaming for long assets, preserve stereo beds, check loop seams. |

Profile the route at 1080p on documented hardware. The 60 FPS target gives about 16.7 ms per frame. Check crowded streets, the tunnel and sustained bridge fire. Start with a single optimized mesh per character, weapon and small prop. Add LODs for large structures only where measurements justify them. Confirm mesh ceilings, texture limits and material counts during trials before locking numeric budgets.

## 13. Troubleshooting and fallbacks

| Symptom | First response | If unresolved |
|---|---|---|
| Fused geometry, holes or excess detail | Clean a copy and compare edges and silhouette | Simplify or seek approval for another attempt |
| Stretched UVs or harsh seams | Regenerate affected UVs and rebake | Use simpler procedural surfaces |
| Collapsed shoulders or wrists | Correct weights and rerun poses | Try a cleared rigging service or simplify poses |
| Missing or incompatible animation | Retarget and layer constraints | Author a short pose or request a cleared clip |
| Lighting or performance regression | Compare baseline frame cost and materials | Reduce light rate, overdraw or expensive geometry |
| Unclear license, blocked export or exhausted allowance | Hold affected asset, keep evidence | Refine a usable copy or propose a cleared replacement |
| Large source or uncertain billing | Verify storage, bandwidth and spending protection | Choose a smaller compliant alternative before acquisition |

Automate repeatable fixes. If a correction still needs hand editing, provide guided steps and a rollback copy. Keep vehicle sourcing, clip coverage, exact balance, final audio selections and profiling open until their designated trials.

## 14. Asset acceptance checklist

- [ ] Confirm the concept, model where relevant and integrated appearance with the developer.
- [ ] Preserve the original, actual prompt or source, terms, modifications and required credits.
- [ ] Verify dimensions, pivots, materials, textures, animation, collision separation and import settings.
- [ ] Compare side by side with the anchor in the actual camera. Check both directions and checkpoint resets.
- [ ] Capture Game view evidence, performance results and relevant Console or test findings.
- [ ] Reconcile every shipped file and source with the log and credits. Include any assets outside the usual folders.
- [ ] Before submission, play MainMenu through escape in the Editor with no visible placeholders or Console errors. Preserve the regression scene, check Git cleanliness and submission access. Keep unrelated local edits separate for developer resolution.
