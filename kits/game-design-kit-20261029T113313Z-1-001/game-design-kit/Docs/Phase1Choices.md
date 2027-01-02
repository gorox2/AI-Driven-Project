# Phase 1 · Question index

This is a historical index of the 242 numbered design questions in the Phase 1 discussion. It groups repeated prompts, visual comparisons and follow-ups under the same number. Rows summarize the decision or investigation at the time. Later revisions are flagged where they change the plan. Use the [decision register](Phase1Decisions.md) for the reconciled design, the earlier 1.1–1.6 handoff and the comparison with gameplay. A question count is not a count of shipped features.

## Scale, equipment and combat

| Question | Topic | Recorded outcome |
|---|---|---|
| Q1 | Character scale | Both ordinary soldier variants will be 180 cm tall, including their helmets, sharing the same base body and rig. |
| Q2 | Soldier firearm | Firearm soldiers will carry a fictional Cold War–era semi-automatic battle rifle with a wooden stock, gunmetal receiver and iron sights. **See Q88 and Q232 for subsequent choices.** |
| Q3 | Character animation | Hybrid animation using skeletal animations combined with procedural aiming, hook positioning and weapon handling. |
| Q4 | Token's facing direction | Token faces his movement direction normally and faces the cursor while aiming, with backward locomotion when appropriate. |
| Q5 | Hook equipment and handling | Forearm-mounted mechanical grappling launcher for HA04. The traditional throwable grappling hook and rope is deferred beyond submission. |
| Q6 | Weapon visibility and storage | Revolver in hand or visible in the left shoulder holster. Hide unequipped SMG. Keep the launcher visible after acquisition. |
| Q7 | SMG design | MP5-inspired SMG with a fictional period-appropriate design, dark gunmetal finish, black furniture, curved magazine and retractable stock. |
| Q8 | Revolver design | Classic large-frame revolver with a 6-inch barrel, worn blued steel, dark walnut grip and exposed hammer. |
| Q9 | Enemy death and body persistence | Short death animations with persistent, non-interactive bodies until their assigned encounter resets. The minigun boss receives a distinct, heavier collapse animation. |
| Q10 | Combat impact and violence | Restrained realism with small blood particles, physical hit reactions and material-specific impacts. No excessive gore or dismemberment. |
| Q11 | Boss display name | The minigun boss will be called The Iron Warden. |

## Teaching, interaction and health

| Question | Topic | Recorded outcome |
|---|---|---|
| Q12 | Tutorial presentation | Remove the enemy-pull cinematic and mandatory confirmation. Use contextual instructions during uninterrupted gameplay, dismissed after successful execution. |
| Q13 | Tutorial coverage | Progressive contextual tutorials for every core mechanic, dismissed after successful execution and preserved through checkpoint retries. |
| Q14 | Universal checkpoint design | The expedition lantern will serve as the universal checkpoint throughout *Cave of Gold*, with weathered brass, a compass emblem and warm activation feedback. |
| Q15 | Collectible item presentation | Physical collectibles with natural placement, a subtle pulsing golden rim light and contextual interaction prompts. |
| Q16 | Grappling point visibility | Grappling points will use three visual states — weathered gold markings, a subtle glow when eligible and a brighter highlight with a contextual marker when targeted. |
| Q17 | Enemy pull targeting | Targeted, pullable enemies receive a small gold hook icon and subtle golden rim highlight. Raised shields are highlighted directly. The Iron Warden remains excluded. |
| Q18 | Enemy attack warnings | Translucent crimson targeting lines that intensify before firing, followed by muzzle flashes and brief bullet tracers. The Iron Warden receives a stronger warning line and mechanical spin-up sound. |
| Q19 | The Iron Warden's damage protection | Replace the minimum-opening rule with higher boss HP and weapon-specific damage. Use metallic impacts and a low-health armor break. |
| Q20 | Boss armor breaking | The Iron Warden's armor breaks at 30% HP, providing visual and audio feedback only. Weapon damage and boss attack behavior remain consistent throughout the encounter. |
| Q21 | Weapon damage calculation | Each weapon will have its own fixed, configurable damage value. Damage ranges and headshot multipliers are deferred. |
| Q22 | Health and damage balancing | Balanced A for playtesting. Token and both soldiers 100 HP each, Warden 1,000. Python 40, SMG 20, rifle 15, minigun 10. Expose values for tuning. |
| Q23 | Environmental damage | Environmental damage will be 15 HP per fall, configurable independently of weapon damage and subject to playtesting. |
| Q24 | Damage feedback and health recovery | No healing at checkpoints. Full health on retry. Keep earned unlocks. |
| Q25 | Health bar damage animation | Immediate health reduction with a delayed amber damage trail across all health bars. |
| Q26 | Low-health feedback | At 25 HP or below, Token experiences a subtle pulsing dark-red vignette and faint heartbeat until death or recovery. |

## Menus, art direction and technical targets

| Question | Topic | Recorded outcome |
|---|---|---|
| Q27 | Settings persistence | Automatically save all settings, with a 15-second confirmation countdown and automatic rollback for unconfirmed display changes. |
| Q28 | Pause menu atmosphere | Pause menu option A, with frozen gameplay, a translucent dark navy overlay, reduced music, suspended gameplay sounds and active UI sounds. |
| Q29 | Returning to the main menu | Returning to the main menu during an active run requires confirmation. Selecting Continue Playing resumes gameplay. |
| Q30 | Victory screen presentation | Token disappearing into a misty forest beyond Kroskow, suggesting that his adventure continues. **Later consolidated into UI-05.** |
| Q31 | Main menu composition | Main menu composition A, with Token on the right overlooking Kroskow and the game title and navigation on the left. |
| Q32 | Typography and title design | Classical engraved serif title with a weathered brass finish, paired with clean sans-serif UI typography. |
| Q33 | Master color palette | Eight original colors. The consolidated review uses six core swatches plus two material references. See the register for hex values. |
| Q34 | Three defining mood words | Suspenseful · Melancholic · Cinematic |
| Q35 | Performance and visual quality target | 1920 × 1080 at 60 FPS on a mid-range gaming PC, targeting a 16.67 ms frame budget. |
| Q36 | Character model detail | Balanced geometry budgets as provisional upper limits, subject to validation during Phase 2. |
| Q37 | Texture resolution | Balanced texture resolution budgets, with shared materials, texture atlases and normal maps where appropriate. |
| Q38 | Environment production method | Modular 3D architecture combined with layered painted backgrounds, using foreground, gameplay, midground and background layers. |
| Q39 | Architectural modularity | A 1 m modular architectural grid with adjustable connecting pieces, preserving existing gameplay geometry. |
| Q40 | Background parallax | Subtle cinematic parallax with progressively slower background layers and restrained vertical movement. |
| Q41 | Lighting implementation | Hybrid lighting with baked environmental illumination, selective real-time lights, soft shadows and light probes for moving characters. |
| Q42 | Environmental animation density | Minimal environmental animation during gameplay, limited to chimney smoke and subtle lighting movement. The previously approved menu and victory screen effects remain separate. |
| Q43 | UI scaling and resolution support | Responsive UI scaling with a 1920 × 1080 reference resolution, anchored elements and support for 16:9, 16:10 and 21:9 displays. |
| Q44 | Gameplay camera and aspect ratios | Preserve vertical camera framing, orthographic size 5 and the existing 15° downward tilt, with horizontal visibility adapting to the screen's aspect ratio. |
| Q45 | Audio spatialization | Hybrid stereo and positional audio, with centered player feedback and directional enemy and environmental sounds. |
| Q46 | Audio mixing priorities | Subtle automatic audio mixing adjustments using Unity's Audio Mixer, preserving important feedback and atmospheric consistency. |
| Q47 | Sound variation | Randomized pitch and volume using a single base sound per distinct effect. Multiple-sample sound pools are deferred beyond submission. |
| Q48 | Procedural visual variations | Vary seeded environment color and wear, hit reactions and effects, and sound pitch and volume. |
| Q49 | Asset import workflow | Developer applies reusable Unity import presets. Codex verifies them. |
| Q50 | Character rigging standard | Unity Humanoid rigs for all human characters, with reusable animations, modular equipment, FBX imports and disabled root motion. |
| Q51 | Procedural animation implementation | Unity Animation Rigging with procedural constraints for aiming, weapon handling, recoil, hook operation and upper-body movement. |
| Q52 | Combat system implementation order | Implement revisions in their production phases. Combat in 3, interface and tutorial in 5, effects in 7. |

## Token and equipment

| Question | Topic | Recorded outcome |
|---|---|---|
| Q53 | Token's character modularity | Unified clothed character with separate hair and functional equipment, preserving future hat compatibility. |
| Q54 | Equipment placement | Equipment layout A, including the left shoulder holster, left forearm launcher, right wristwatch and compact pouches on the right hip and lower back. |
| Q55 | Grappling hook head design | Three-pronged folding steel grappling hook, procedurally modeled with animated deployment and retraction. |
| Q56 | Grappling cable design | Dark climbing rope, reinforcing Token's traditional treasure-hunter identity. |
| Q57 | Grappling launcher design | enclosed rectangular launcher housing, with weathered gunmetal, beveled edges, leather straps and a retractable three-pronged hook. |
| Q58 | Grappling hook deployment | Rapid visible hook deployment and rope extension, with a 0.1-second visual launch and instantaneous gameplay attachment. |
| Q59 | Weapon switching animations | Short procedural weapon lowering and raising animation, lasting approximately 0.25 seconds. |
| Q60 | Weapon recoil | Weapon-only procedural recoil, with a stronger kick for the revolver and smaller, rapid movements for the SMG. Aiming accuracy remains unaffected. |
| Q61 | Weapon firing details | Muzzle flashes and brief bullet tracers only. Smoke, casing ejection and mechanical weapon animations are deferred beyond submission. **Q211 later allows light smoke.** |
| Q62 | Token's idle animation | Relaxed but alert idle stance, with lowered weapons, subtle breathing and natural weight shifts. |
| Q63 | Running animation | Athletic adventure-style running animation with a slight forward lean, purposeful strides and weapon-specific arm positioning. |
| Q64 | Jumping and landing animations | Distinct takeoff, airborne, falling and landing poses synchronized with existing movement physics. |
| Q65 | Swinging animation | dynamic swinging animation, with a simplified fallback if production proves too difficult. |
| Q66 | Rope climbing animation | Mechanical rope retraction for climbing. Holding W activates the launcher, preserving existing controls and independent shooting. |
| Q67 | Enemy pull animation | Brief backward body lean with the launcher arm extended, synchronized with the existing enemy pull mechanics. |
| Q68 | Token's death animation | Brief stagger followed by a one-knee collapse during the existing one-second fade, with a simplified airborne death pose. |
| Q69 | Equipment pickup animation | Brief procedural reaching gesture with immediate equipment acquisition, preserving uninterrupted movement and combat. |
| Q70 | Token's damage reaction | Brief directional upper-body flinch with reduced intensity during swinging and climbing, preserving full gameplay control. |
| Q71 | Aiming and backward movement | Dedicated backward-running animation with independent upper-body aiming, preserving the existing movement speed. |
| Q72 | Character turning transitions | Rapid, smooth 180° visual rotation lasting approximately 0.12 seconds, with immediate gameplay responsiveness. |
| Q73 | Token's facial animation | Static serious facial expression, with facial animation and blinking deferred beyond submission. |
| Q74 | Weapon and equipment proportions | Initial adjustable fit in cm, revolver 30, SMG 68 extended, launcher 22 and hook 14. Use 10 mm rope. |
| Q75 | Token's animation sourcing | Free, appropriately licensed skeletal animations combined with procedural adjustments, using the six-step fallback pipeline for all HA04 characters. |
| Q76 | Token's base generation pose | Symmetrical A-pose with arms approximately 45° away from the body, complete clothing and no functional equipment attached. |
| Q77 | Hair and beard modeling | Separate sculpted hair geometry with darker roots, silver-gray coloring and textured salt-and-pepper beard detail. |
| Q78 | Clothing and equipment movement | Standard skeletal deformation only. Token's clothing, holster and utility pouches will follow the character's skeleton without additional physics or procedural movement. |
| Q79 | Token's damage appearance | Token's appearance remains consistent throughout gameplay. Progressive clothing damage and persistent injuries are deferred beyond submission. |

## Soldiers and Warden

| Question | Topic | Recorded outcome |
|---|---|---|
| Q80 | Soldier facial variety | Identical faces across all ordinary soldiers, using one shared head model and texture set. |
| Q81 | Soldier model modularity | Shared uniformed soldier body with separate helmet, visor, shield and weapon components. |
| Q82 | Military uniform detailing | Crimson patches on both upper arms with the black split-hexagon faction insignia, subtle crimson collar markings and a small helmet insignia. |
| Q83 | Military helmet design | Rounded Cold War–era steel helmet with a slightly flared rim, matte forest-green finish, worn edges and black leather chin strap. |
| Q84 | Shield soldier visor | Half-face tinted visor covering the eyes, with the lower face exposed, mounted onto the shared steel helmet. |
| Q85 | Shield-breaking animation | Shield pulled outward and downward, exposing the torso for the existing two-second vulnerability window, followed by a controlled return to the defensive stance. |
| Q86 | Shield proportions and construction | 85 × 145 cm reinforced gunmetal shield, with angled corners, a protected viewing window and the crimson faction insignia. |
| Q87 | Shield soldier defensive stance | One-handed shield grip with the free arm held behind the shield. The soldier retains his defensive-only role. |
| Q88 | Military battle rifle design | black synthetic battle rifle, with a matte charcoal stock, black handguard, gunmetal receiver, iron sights and a short detachable magazine. This supersedes the earlier wooden-stock proposal. **The later Q232 source and reviewed WPN-03 return to wood.** |
| Q89 | Firearm soldier combat stance | Low-ready stance, raising the rifle to the shoulder during the 1.45-second attack warning, followed by firing and recovery. |
| Q90 | Defeated enemy equipment | Defeated soldiers' rifles and shields fall beside their bodies through predefined animations. Equipment remains non-interactive and resets with its assigned encounter. |
| Q91 | The Iron Warden's model modularity | The Iron Warden will use an armored base character with detachable shoulder, chest and thigh armor, separate minigun, ammunition backpack and feed belt. |
| Q92 | Armor-breaking sequence | The chest, shoulder and thigh assemblies detach simultaneously at 30% HP, accompanied by sparks, localized smoke and metallic cracking sounds. Armor is restored upon checkpoint retry. |
| Q93 | The Iron Warden's minigun design | Six exposed rotating barrels with reinforced gunmetal housing, procedural spin-up and spin-down animations, and restrained crimson markings. |
| Q94 | Ammunition feed belt | Curved ammunition belt mesh with simple procedural deformation, following the minigun's aiming movement. A fixed curved belt remains our fallback. |
| Q95 | The Iron Warden's attack animations | Braced firing stance with deliberate weapon movement, procedural barrel rotation and recovery synchronized with the existing attack cycle. |
| Q96 | The Iron Warden's death animation | The Iron Warden drops his minigun, collapses onto his knees and falls forward. His crimson visor extinguishes, accompanied by a heavy metallic impact. |
| Q97 | Ordinary soldier death variations | One shared death animation for all ordinary soldiers, with separate rifle and shield dropping animations. |
| Q98 | Military equipment production method | AI generation for the shared soldier, battle rifle and The Iron Warden's armored body. Remaining military equipment will be created procedurally or through vector graphics. **Replaced by Q222–233.** |

## Kroskow, bridge and scenery

| Question | Topic | Recorded outcome |
|---|---|---|
| Q99 | Building facade variety | Four modular facade families — residential, commercial, historic masonry, and industrial and service buildings. |
| Q100 | Rooftop architecture | Playable terraces with pitched roofs behind them, flat industrial and service roofs with trim. |
| Q101 | Interior presentation | Permanent room cutaways combined with covered courtyards and passages. |
| Q102 | Secret tunnel architecture | Brick maintenance tunnel with aged brickwork, exposed pipes, utility cables, warm industrial lamps and maintenance equipment. |
| Q103 | Combat cover design | Context-dependent combat cover using civilian, architectural and military props, preserving existing collision dimensions and sightlines. |
| Q104 | Token's car | Classic 1960s European sedan with faded sand-beige paint, rounded bodywork, chrome trim and subtle weathering. |
| Q105 | Grappling launcher pickup presentation | Permanently open sedan trunk with a weathered leather equipment case containing the grappling launcher. The case remains empty after collection. |
| Q106 | Military transport truck | Six-wheel military transport truck with a covered olive canvas cargo bed, weathered forest-green bodywork and crimson faction insignia. |
| Q107 | Military gate design | Industrial rolling shutters for both progression gates, with weathered steel slats, vertical guide rails, crimson faction insignia and mechanical opening sounds. The final escape gate will use a heavier reinforced variation. |
| Q108 | The Iron Warden's boss arena | Historic town square initially selected. Moved to the end of Kroskow to make room for swinging and cover. See Q109. |
| Q109 | Revised boss arena | Fortified bridge beyond Kroskow's historic town gate, featuring overhead steel trusses, stone cover, elevated maintenance platforms and a forested valley backdrop. The reinforced rolling shutter will guard the far end of the bridge. |
| Q110 | Bridge environment | Forested ravine beneath the fortified bridge, with dense evergreen trees, sparse copper foliage, layered mist and distant hills. The later UI-05 plan reuses Kroskow art for victory. |
| Q111 | Grappling anchor architecture | Context-specific grappling supports with a standardized gold-marked iron hook, preserving all ten existing attachment positions. |
| Q112 | Environmental prop density | Sparse decoration. Complete the game before adding optional detail. |
| Q113 | Vehicle production | Licensed pre-existing vehicle models adapted to our visual style. The team will prioritize free, publishable assets and verify their licenses during Phase 1.9. **Reopened in Q234.** |
| Q114 | Background variety | Three reusable background environments — Kroskow streets, Kroskow skyline and forested ravine. |
| Q115 | Background layer count | Three parallax layers per environment, totaling nine background layers before any reuse. |
| Q116 | Background repetition | Seamlessly repeating scenery with individually placed landmarks, shared sky textures and concealed background transitions. |
| Q117 | Landmark production | Painted 2D clock tower and fortress cutouts integrated into the existing parallax layers. |
| Q118 | Atmospheric fog | Fog painted directly into background layers, with progressively reduced contrast at greater distances and a clear gameplay plane. |
| Q119 | Chimney smoke | One reusable Unity particle system for chimney smoke, shared between Kroskow and the main menu. |

## Pickups, interface, audio and effects

| Question | Topic | Recorded outcome |
|---|---|---|
| Q120 | SMG pickup presentation | The SMG will rest on a reusable military supply crate with the approved golden highlight and interaction prompt. |
| Q121 | Checkpoint lantern production | Procedurally modeled expedition lantern with an emissive material, activation pulse and small dynamic light. |
| Q122 | Checkpoint activation | Automatic checkpoint activation with lantern illumination, compass notification and confirmation sound. |
| Q123 | Main menu background production | Single AI-generated main menu illustration at 2560 × 1440, with separate atmospheric effects and Unity UI elements. |
| Q124 | Victory screen production | Single AI-generated victory illustration at 2560 × 1440, with a cinematic fade, victory chime and separately rendered UI. **UI-05 later reuses the Kroskow backdrop.** |
| Q125 | Game title logo | Licensed classical serif font with a custom vector compass integrated into the O in GOLD, finished in weathered antique brass. |
| Q126 | Menu button design | Minimalist text buttons with warm ivory lettering, brass hover highlights and a small compass selection indicator. |
| Q127 | HUD icon style | Solid ivory silhouette icons with selective brass accents, created as reusable vector graphics. |
| Q128 | Tutorial key icons | Outlined keyboard keycaps and mouse icons with brass highlights, created procedurally for reuse across tutorials. |
| Q129 | Credits screen presentation | Manually scrollable credits panel over a darkened main menu background, with all required attribution sourced from `AssetLog.md`. |
| Q130 | Settings menu layout | Separate Audio and Display tabs within a reusable settings panel, accessible from both the main menu and pause menu. |
| Q131 | Sound effect production | Procedural sound effects combined with appropriately licensed free sound packs, using randomized pitch and volume for variation. |
| Q132 | Footstep sounds | One universal footstep sound with randomized pitch and volume. Surface-specific footsteps are deferred beyond submission. |
| Q133 | Character vocalizations | Four base vocalizations, with shared soldier sounds and procedural pitch adjustment for The Iron Warden. |
| Q134 | Gameplay music production | Existing CC0 gameplay music, with AI-generated music from a verified publishable free plan as our fallback. |
| Q135 | Environmental ambience | One shared ambient soundscape with occasional localized effects, reduced outdoor ambience indoors and stronger wind at the fortified bridge. |
| Q136 | Victory and defeat jingles | Procedurally generated orchestral-inspired jingles with subtle brass tones, an ascending victory melody and a descending defeat melody. |
| Q137 | Visual effects production | Unity's built-in Particle System with procedurally generated textures and reusable effect configurations. |
| Q138 | Bullet impact persistence | Temporary material-specific impact particles only. Persistent bullet holes and environmental damage decals are deferred beyond submission. |
| Q139 | Movement effects | Subtle landing dust and brief swing-release wind streaks, reusing existing functionality and particle configurations. |
| Q140 | Interactive highlighting implementation | Shared procedural rim-light shader with adjustable intensity, using antique brass `#D2A354` for interactive highlights. |
| Q141 | Environmental material variation | Controlled procedural color and weathering variations using a fixed random seed, ensuring consistent environments between playthroughs. |
| Q142 | Damage flash effects | Subtle material flashes combined with physical hit reactions, using reusable shader effects and preserving material-specific feedback. |
| Q143 | Token's equipment production | AI generation for Token, the revolver and SMG. Remaining equipment will be created procedurally. **Replaced by Q222–231.** |

## Tools, budget and organization

| Question | Topic | Recorded outcome |
|---|---|---|
| Q144 | Available AI subscriptions | Existing Plus and free tools. No additional spending. |
| Q145 | 3D generation pipeline | Investigate hosted and local generation against available GPU, VRAM and RAM before selecting a workflow. |
| Q146 | Texturing approach | Hybrid texturing pipeline using free cloud-based AI tools and Blender, with local AI generation reserved as a fallback. **See the revised Q221 pipeline.** |
| Q147 | Primary 3D generation tool | TRELLIS.2 cloud generation as our primary tool, with Meshy Free and Blender as fallbacks. **Later replaced by the Meshy allocation in Q222–224.** |
| Q148 | Environmental material sourcing | Free CC0 environmental materials from Poly Haven, combined with procedural color and weathering adjustments. |
| Q149 | Vehicle asset licensing | Prioritize CC0 vehicle models, with CC BY models permitted when properly attributed. |
| Q150 | Sound effect licensing | Prioritize CC0 sound effects and ambience, with CC BY assets permitted when properly attributed. |
| Q151 | Typography sourcing | Cormorant Garamond for titles and Source Sans 3 for UI. |
| Q152 | Font licensing | Google Fonts with SIL Open Font Licenses, stored locally with attribution and license files. |
| Q153 | Font weights and hierarchy | Bold title, SemiBold headings, Medium buttons, SemiBold HUD, Regular tutorials and credits. |
| Q154 | AI generation budget and fallback policy | Blender refinement first, with procedural modeling and licensed assets as fallbacks. No additional spending. |
| Q155 | AI generation priority | Characters first, followed by weapons. |
| Q156 | AI generation attempt limits | Conservative generation limits, with a maximum of 10 attempts across the six assets, subject to free credit availability. **Reallocated in Q224.** |
| Q157 | Asset approval workflow | Three approval checkpoints for each AI-generated asset. |
| Q158 | Source asset storage | Dedicated `ArtSource/` directory at the repository root. Git LFS usage will be subject to free storage availability, with no additional costs. |
| Q159 | Generated asset retention | Preserve approved assets and meaningful iterations, with generation history documented in `AssetLog.md`. |
| Q160 | Asset naming conventions | Type-prefixed descriptive asset names. |
| Q161 | Asset versioning | Versioned source files and stable Unity filenames, preserving existing GUIDs and references. |
| Q162 | Asset folder organization | Category-based organization with asset-specific subfolders and dedicated shared resources. |

## Models, rigs and animation

| Question | Topic | Recorded outcome |
|---|---|---|
| Q163 | 3D model export formats | FBX for all production models, with Blender serving as our conversion and refinement tool. |
| Q164 | Animation file organization | Separate FBX files per skeletal animation, exported without character meshes. |
| Q165 | Root motion and character movement | In-place animations with code-driven movement, preserving existing gameplay physics. |
| Q166 | Animation reuse between characters | Shared animation library with character-specific overrides. |
| Q167 | Weapon attachment system | Standardized attachment points with configurable equipment offsets and procedural hand placement. |
| Q168 | Character collision and hitboxes | Simplified gameplay colliders independent of animation, with separate shield collision. |
| Q169 | Model origins and pivot points | Function-specific standardized pivots for all production models. |
| Q170 | Level of Detail (LOD) strategy | Selective LOD implementation, guided by performance profiling. |
| Q171 | Material and texture workflow | Simplified PBR workflow using Unity URP Lit materials, with additional texture maps where beneficial. |
| Q172 | Texture sharing and atlases | Hybrid texture sharing with dedicated character and weapon textures, reusable environmental materials and selective atlases. |
| Q173 | Surface weathering and wear | Minimal weathering, mostly clean surfaces with subtle color variation. Our procedural weathering variations will remain restrained. |
| Q174 | Mesh shading style | Hybrid shading with smooth organic surfaces, selective flat shading, sharp structural edges and subtle bevels. |
| Q175 | UV mapping workflow | Automation-first UV mapping and Blender production pipeline throughout HA04. |
| Q176 | AI-generated mesh cleanup | Automated mesh cleanup with selective refinement and visual inspection before rigging. |
| Q177 | Character rigging workflow | Automatic rigging with scripted corrections and a Blender-based fallback. |
| Q178 | Character deformation testing | Standardized automated pose tests with visual pose sheets for every rigged character. |
| Q179 | Deformation quality acceptance | Gameplay-camera quality, prioritizing natural movement, readable silhouettes and visible deformation corrections. |
| Q180 | Hand and finger animation | Preset hand poses with simplified alternatives if finger rigging proves unreliable. |
| Q181 | Facial animation | Static facial expressions, with emotions communicated through body language, animation and sound. |
| Q182 | Clothing and secondary movement | Skeletal movement only, without real-time cloth, hair or loose equipment simulation. |
| Q183 | Animation transitions | Short, configurable animation blends, initially targeting 0.05–0.15 seconds while preserving gameplay responsiveness. |
| Q184 | Animation and gameplay synchronization | Hybrid synchronization, combining gameplay-driven actions with selected animation-dependent events. |
| Q185 | Which actions should depend on animation timing? | Hybrid synchronization with equipment and enemy preparation actions controlled by animation, including configurable fallback timers. The team will evaluate responsiveness and visual alignment during playtesting and adjust accordingly. |

## Action priority and attack behavior

| Question | Topic | Recorded outcome |
|---|---|---|
| Q186 | Animation interruption rules | Priority-based animation interruptions, preserving mobility and predictable combat behavior. |
| Q187 | Grappling during weapon switching | Grappling takes priority while weapon switching completes in the background. |
| Q188 | Repeated weapon-switch inputs | Ignore additional weapon-switch inputs until the current switch completes. |
| Q189 | Firing during weapon switching | Respect the newly equipped weapon’s firing mode, with no shots fired during switching. |
| Q190 | Aiming during weapon switching | Preserve aiming intent throughout weapon switching, automatically resuming the aiming pose if the button remains held. |
| Q191 | Crosshair feedback during weapon switching | Temporarily dim the crosshair to approximately 40% opacity during weapon switching, with adjustable opacity for playtesting. |
| Q192 | Weapon icon during switching | Update the HUD weapon icon immediately upon switching input. The dimmed crosshair indicates that the weapon is still being equipped. |
| Q193 | Enemy firing preparation | Rifle-raising animation accompanied by a targeting indicator. |
| Q194 | Enemy targeting indicator design | Thin red targeting line that intensifies during firing preparation, stops at solid cover and disappears upon firing or interruption. |
| Q195 | Enemy targeting behavior | Rifle soldiers track Token for 0.45 seconds, then lock their aim for 1 second before firing. The duration remains configurable for playtesting. |
| Q196 | Taking cover during enemy targeting | Cancel firing preparation if sight is lost before aim lock. Once locked, the enemy commits to the shot, which can strike intervening cover. |
| Q197 | Enemy firing interruption when taking damage | Taking damage interrupts firing preparation before aim lock. After aim lock, surviving soldiers complete their shot despite flinching. Lethal damage always cancels firing. |
| Q198 | Preventing repeated firing interruptions | Temporary interruption immunity for approximately 1.5 seconds, configurable after playtesting. Damage and visual hit reactions remain unaffected. |
| Q199 | The Iron Warden’s interruption resistance | The Iron Warden is completely immune to firing interruptions. Armor destruction remains a visual and audio event without interrupting his attacks. Lethal damage still immediately stops firing. |
| Q200 | The Iron Warden’s targeting indicator | Thicker red targeting line synchronized with accelerating minigun barrels and an escalating mechanical spin-up sound. |
| Q201 | The Iron Warden’s targeting behavior | Track visible Token during spin-up and sustained fire at up to 32°/s (T08-E2). Hold the last visible point behind cover and resume capped tracking on reacquisition. |
| Q202 | The Iron Warden’s attack cycle | Balanced attack cycle with 1.5 seconds of spin-up, 4 seconds of sustained fire and 2.5 seconds of recovery. All durations remain configurable for playtesting. |
| Q203 | The Iron Warden’s behavior when Token takes cover | The Iron Warden continues firing at Token’s last visible position and resumes limited-speed tracking when Token reappears. |
| Q204 | Taking cover during minigun spin-up | Once minigun spin-up begins, The Iron Warden commits to the entire attack cycle, regardless of whether Token reaches cover. |
| Q205 | Recovery while Token remains behind cover | After recovery, The Iron Warden waits for visual contact before initiating another attack cycle. |
| Q206 | Targeting line during sustained fire | The targeting line disappears when firing begins, leaving muzzle flashes, bullet tracers and impacts to communicate the firing direction. |

## Gunfire, impacts and review

| Question | Topic | Recorded outcome |
|---|---|---|
| Q207 | Minigun bullet tracers | Warm amber tracers every fifth minigun bullet by default, with configurable frequency, brightness, length and duration for playtesting. |
| Q208 | Tracers for other firearms | Tracers on every revolver and rifle shot, every third SMG shot, every fifth minigun shot. Independently configurable. |
| Q209 | Bullet tracer colors | Subtle tracer color differentiation, configurable per weapon. |
| Q210 | Bullet tracer appearance | Short, fast-moving tracer streaks with fading tails, subtle glow and configurable visual parameters. |
| Q211 | Muzzle flash appearance | Brief, stylized realistic muzzle flashes with randomized shapes, subtle smoke and weapon-specific presets. |
| Q212 | Muzzle flash lighting | Selective real-time muzzle lighting with limited range, no dynamic shadows and reduced frequency during automatic fire. |
| Q213 | Ejected bullet casings | No visible bullet casings. Gunfire feedback will rely on muzzle flashes, smoke, tracers, lighting and sound. |
| Q214 | Bullet impact effects | Shared material-specific impact effects, using reusable procedural particle presets without persistent bullet holes. |
| Q215 | Bullet impact sounds | Use three shared sound groups for metallic, solid and soft impacts. |
| Q216 | HA04 production scope | Submission-first approach for the remainder of HA04. The team will preserve the approved decisions, minimize unnecessary complexity and defer optional polish. |
| Q217 | Asset production priorities | Three-tier production priorities, with assignment requirements always classified as P0. |
| Q218 | Fallback quality for essential assets | Simplify essential assets when necessary while preserving artistic identity, gameplay functionality and assignment compliance. Design replacements require developer approval. |
| Q219 | Production readiness review | Consolidate the production choices for review before editing. |
| Q220 | Consolidated review approval | Consolidated review accepted. Investigate tooling, licensing and budget before production. |

## Revised sourcing, approvals and workflow

| Question | Topic | Recorded outcome |
|---|---|---|
| Q221 | Revised texturing strategy | Blender and CC0 materials will be our primary texturing pipeline, using Poly Haven, ambientCG and procedural adjustments. |
| Q222 | Revised proposal | All 100 Meshy credits are reserved exclusively for character generation. |
| Q223 | Revised character sourcing strategy | Generate Token. Adapt one military foundation for rifle and shield soldiers and the armored Warden. |
| Q224 | Revised Meshy generation budget | Four generation attempts for Token and six emergency reserves. |
| Q225 | Downloadable soldier requirements | Prioritize rig quality, functional skin weights and compatible military clothing while preserving the approved faction identity through Blender customization. |
| Q226 | Revised proposal | Standard humanoid skeletons, shared animations, automated skinning in Blender and animation retargeting through Unity Humanoid. |
| Q227 | Primary animation source | Quaternius as our primary animation library, with Unity adjustments and Blender corrections where necessary. |
| Q228 | Downloadable character and weapon sourcing | Investigate and shortlist assets before production. Compare alternatives and developer finds. |
| Q229 | Revised recommendation | Tactical_Beard’s WW2 German Wehrmacht Soldier will be the primary military character foundation, subject to successful rigging and deformation testing. **The selected source is unrigged. Plan for skinning and testing.** |
| Q230 | Final revolver selection | Low-Poly Python Revolver by notcplkerry, customized with brushed gunmetal and a dark walnut grip. |
| Q231 | Revised SMG selection | Long Nguyễn’s MP5, retaining its dark metallic finish with subtle fictional faction markings and the approved split-hexagon insignia. |
| Q232 | Military battle rifle | M1 Garand-style rifle by Syntaxes of Play, under CC0. |
| Q233 | Revised minigun production approach | Fully procedural Blender minigun, with TastyTony’s M134 as a fallback. |
| Q234 | Token’s car and military transport truck | Deferred. Revisit sedan and transport sourcing after Blender automation trials. |
| Q235 | Blender capability validation | Phase 2 will include a procedural grappling launcher test alongside Token's character pipeline validation. The team will revisit vehicle sourcing afterward. |
| Q236 | ChatGPT Plus and assignment requirements | Developer reported lecturer permission for the existing Plus subscription. Disclose actual use in AssetLog. |
| Q237 | Revised image-generation budget | Flexible image generation within ChatGPT Plus limits, with an initial estimate of 17 images and additional iterations subject to developer approval. |
| Q238 | Production reference images | Reuse the approved concepts as visual references, preserving their provenance and generating dedicated production references where necessary. |
| Q239 | Production anchor image | Full-body Token production concept as our official HA04 visual anchor, with up to four candidates generated during Phase 2. |
| Q240 | Source file storage policy | Standard Git with selective Git LFS, subject to verified free allowances and zero-overage billing protection. No additional expenditure is authorized. |
| Q241 | Phase 1.10 documentation organization | Modular documentation with a dedicated `AssetProduction.md` handbook. |
| Q242 | Documentation task consolidation | Three consolidated documentation tasks, each with its own branch, DevLog update, review and PR. |
