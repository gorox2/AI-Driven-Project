# Art style — Cave of Gold

**Style v1 · 2026-12-22 · HA04** · [Production handbook](AssetProduction.md) · [Sources and credits](AssetLog.md) · [Scope](Specs/ha04-asset-planning.md)

The player should recognize a grapple point, distinguish cover from scenery and read an enemy's intent while moving. Judge assets together at gameplay distance. This is the production target for the Windows demo. The [current route](Specs/kroskow-route.md) remains the baseline until feature tasks update it.

## 1. Palette

| Hex | Role |
|---|---|
| #172536 | Deep navy shadows and dark UI |
| #496780 | Slate blue architecture in shadow |
| #91A8B8 | Mist blue, distant rooftops and hills |
| #D2A354 | Antique brass, interactive hooks, compass, warm light accents |
| #EFE6D2 | Ivory text, silhouettes and highlights |
| #A32E38 | Crimson health, warnings and faction markings |

These are the six approved reference swatches. Preserve leather brown, beige cloth, forest green, black equipment, gunmetal, terracotta and sparse copper foliage as material colors. Sample any additional fixed swatches from the approved anchor for review before revising the palette. Keep gold hooks distinct from leaves by shape and value.

## 2. Shapes and lines

**Style K — Smooth Stylized Realism.** Natural proportions, economical medium-detail meshes, mostly clean surfaces and minimal edge wear. Smooth organic forms and rounded parts. Use planar shading on architectural and mechanical faces, with small bevels to catch the light. Clear silhouettes, restrained texture detail, no drawn character outlines.

- **Token** — Retired treasure hunter, 50–55, athletic with broad shoulders, muscular arms and slightly smaller hands than the original study. Serious face, weathered features, small eyebrow scar, subtle wrinkles, swept-back silver-gray sculpted hair with darker roots and a short textured salt-and-pepper beard. Open dark brown leather jacket with worn shoulder patches and sleeves pushed to the elbows, slightly open beige shirt, shoulder holster, charcoal cargo trousers with reinforced knees, dark boots, utility belt, compact pouches, bare hands and leather wristwatch. Keep his appearance consistent. Only the unequipped revolver shows in its holster.
- **Soldiers** — Fictional recurring authoritarian faction with 1960s–80s influences. Remove real historical markings. Forest-green field uniform, black harness and pouches, crimson upper-arm patches with black insignia and subtle collar detail. Insignia E uses two angular brackets forming a split hexagon around a central diamond. Reuse the same master on uniforms, shields, vehicles and installations. Regular troops have exposed faces and round steel helmets with a slight flare. The shield variant adds a visor and rectangular matte gunmetal shield with clipped corners, reinforced window and crimson emblem.
- **The Iron Warden** — A heavier version of the soldier with enclosed helmet, narrow dim crimson visor, bolts, smooth black industrial armor with detachable chest, shoulder and thigh plates, black backpack, curved feed belt and black minigun with exposed rotating barrels.
- **Equipment** — Python revolver in brushed gunmetal with dark walnut grip. Dark MP5 with subtle faction markings. Wooden-stock M1-style semi-automatic battle rifle. Make the grappling launcher and line distinct from firearms in silhouette.
- **Kroskow** — Inhabited Eastern European town, streets cleared by military activity. Four modular facade families share aged plaster, brick, shutters, balconies, terracotta roofs, chimneys, cobbles, wires and lamps. Laundry, lit windows, abandoned stalls, a bicycle and occasional flower boxes suggest interrupted life. Sparse banners, equipment and a forest-green canvas transport suggest occupation. Token's car stays distinct.

## 3. Size and scale

- 1 Unity unit = 1 m. Token 1.80 m, soldiers 1.80 m including helmets, Warden 2.10 m including armor. Shield 0.85 × 1.45 m. Environment grid 1 m with adjustable joiners. Match feet and grips to existing gameplay references. Keep gameplay colliders independent of the art.
- Target 1920 × 1080 at 60 FPS on a mid-range gaming PC. Scale UI from that reference. Use vector masters. World geometry uses metres. Set a common world-sprite PPU only if world sprites are introduced.
- Balanced geometry and texture budgets. The proposed working sizes below guide the first import. Confirm numerical caps against Token and the camera before treating them as limits. [Import and profiling checks](AssetProduction.md#12-unity-import-and-optimization).

## 4. View and light

Side-on orthographic camera, 3D actors on a plane. Fixed cloudy, dry blue hour in late autumn. Cool ambient light, warm windows and lamps, soft shadows, baked environment and selective real-time lights. Establish the key direction from the approved lighting test and match painted layers to it. Keep the action plane clear. Start with natural rendering.

Three reusable environments, each with three horizontally repeating layers and subtle parallax. Paint moderate mist directly into the distant layers. Place the glowing clock tower and hilltop fortress independently. Glimpse the tower early, expose both from rooftops and frame the escape skyline. Bare trees, muted vines and sparse copper leaves. Occasional falling leaves, drifting chimney smoke and gentle wind.

## 5. Mood

**Suspenseful · melancholic · cinematic.** A shared orchestral motif for title, exploration, combat and the Warden. Bring in military percussion during encounters. Keep the town quieter in play. Use punchy reports, metallic hook sounds, restrained impacts, brief nonverbal exertion and soft brass-toned chimes.

## 6. Never

Avoid exaggerated anatomy, visible triangular character facets, cartoon outlines, excessive grime, photorealistic clutter, real military insignia, rain, snow, puddles, wet reflections and heavy post-processing. No scarf, gloves, default hat, deliberate gold trim or extra satchel on Token. No civilian NPCs, permanent impact decals, ejected casings or baked lettering in illustration masters.

## Production anchor and prompt blocks

The [concept catalog](../../../../ArtSource/References/README.md) maps the comparison sheets to inventory IDs. Use CON-001 B for the forearm-mounted launcher (EQP-01), CON-016 for the character lineup and CON-017 for Style K. The approved architecture and skyline are CON-020 A and CON-022 E. CON-002 is an earlier rifle study. WPN-03 retains the approved wooden stock.

The approved lineup and studies are visual references. Text decisions override incidental details. Obtain accessible originals and provenance before reuse. The developer selected [REF-01 · Token_Anchor_v02.png](../../../../ArtSource/Characters/Token/Originals/v02/Full-Body%20Studio%20Portrait%2C%20Corrected%20Hands-2.png) on 2026-12-24. Use this full-body A-pose for identity, proportions and materials. Check the slightly large, spread hands during model review. The developer deferred the separate shoulder holster to Should.

### Style block · v1

> Smooth Stylized Realism with natural proportions, clear silhouettes, smooth organic forms, restrained bevels and minimal wear, without cartoon outlines. Compose for a side-on adventure in dry late-autumn blue hour, cool shadows and warm highlights, with deep navy #172536, slate #496780, mist #91A8B8, brass #D2A354, ivory #EFE6D2 and crimson #A32E38. Keep the mood suspenseful, melancholic and cinematic.

### Technical block · v1

> Follow the specified framing, output size, background and separation requirements. Keep the subject readable at gameplay scale, with no lettering, watermark, interface or unintended objects. Match the supplied approved reference where applicable.

### Prompts

Before each generation the agent saves the target filename, tool and plan, style version, reference filename, output size and **exact** prompt here. Write the subject and technical requirements first, then append the two blocks verbatim. For the first anchor use approved available references and identify the absence of a production anchor. Thereafter attach the selected anchor and required subject reference. The developer runs the saved prompt unchanged and selects the result. Preserve earlier versions. Raise the style version when palette, lines, view or mood changes.

#### REF-01-v01 · Token production anchor

- Target `Token_Anchor_v01.png` · ChatGPT Images on existing Plus · 1024 × 1536 PNG · Style K v1 · Prepared version · partial text submitted
- CON-016 · `Four-soldier lineup with silver-haired Token.png`
- CON-017 · `Rainy Rooftop Standoff in the Mist.png`
- First candidate brief, prepared before an anchor existed. See Prompt notes for the text actually submitted.

```text
Create one 1024 × 1536 portrait PNG of Token alone, a full-body character reference for a 3D artist. This is the first production anchor. Use only the far-left figure labeled TOKEN in the four-soldier lineup for his identity, proportions and clothing. Use the rainy rooftop image only for Style K’s smooth sculpted forms, restrained surface detail and mood.

Token is a 50–55-year-old retired treasure hunter, 1.80 m tall, athletic with broad shoulders, muscular exposed forearms and bare hands slightly smaller than in the lineup. Give him a serious, weathered face with subtle wrinkles, a small eyebrow scar, swept-back silver-gray hair with darker roots and a short salt-and-pepper beard.

Dress him in an open dark brown leather jacket with worn shoulder patches and sleeves pushed up to the elbows, a slightly open beige shirt, charcoal cargo trousers with reinforced knees, a utility belt with compact pouches and dark boots. Put a single leather wristwatch on his anatomical right wrist, on the viewer’s left. Leave his left forearm completely clear. Both hands are empty. Omit all weapons, holsters, shoulder straps, launcher, rope, hook, scarf and gloves.

Show a single straight-on front view with minimal perspective. Token stands upright facing the camera, shoulders and hips square, feet slightly apart and weight even. In a relaxed symmetrical A-pose, extend both arms about 45 degrees away from his sides, elbows nearly straight. Show open relaxed hands with five naturally separated fingers on each hand and clear space between hands and hips. Center him with a small margin beyond his hair, fingertips and boot soles.

Use a plain neutral gray studio background, balanced soft lighting and dry materials. Keep the face and clothing colors clear. No scenery, rain, other figures, labels or extra views. The front view and studio lighting take priority for this reference. The side-on setting and blue hour below describe the game’s visual style only.

Smooth Stylized Realism with natural proportions, clear silhouettes, smooth organic forms, restrained bevels and minimal wear, without cartoon outlines. Compose for a side-on adventure in dry late-autumn blue hour, cool shadows and warm highlights, with deep navy #172536, slate #496780, mist #91A8B8, brass #D2A354, ivory #EFE6D2 and crimson #A32E38. Keep the mood suspenseful, melancholic and cinematic.

Follow the specified framing, output size, background and separation requirements. Keep the subject readable at gameplay scale, with no lettering, watermark, interface or unintended objects. Match the supplied approved reference where applicable.
```

#### CHR-01-v01 · Token base mesh · Attempt 1

Developer generated attempt 1 and downloaded the original GLB. After Blender inspection, the developer approved attempt 1 as the production base mesh. Cleanup and retopology are separate work. Meshy web Free · [Image to 3D](https://help.meshy.ai/en/articles/9996860-how-to-use-meshy-image-to-3d) · Style K v1.

- Single front image, REF-01 v02 only, `ArtSource/Characters/Token/Originals/v02/Full-Body Studio Portrait, Corrected Hands-2.png` (1024 × 1536). Keep the full frame and original background. No extra reference or text prompt.
- Standard · Meshy 6 Lite · one untextured mesh · CC BY 4.0 · no community sharing. Leave Pose override off to retain the supplied A-pose. Disable optional enhancement, multi-view, auto split, forced symmetry and low-poly extras where shown. Leave mesh resolution at the Lite default.
- Verify 10 credits for one generation and no upgrade before submitting. Record actual charge and review the preview before any retry, texture, remesh, rig or download.
- Preferred original format GLB if available free. Retain the original filename under `ArtSource/Characters/Token/Meshy/Originals/v01/` after selection. Final Unity target `SK_Token.fbx`, 1.80 m after later Blender fitting.

Review brief only. Leave text fields empty in Meshy.

```text
Reconstruct one full-body Token in the supplied A-pose. Check the face, swept hair, beard, rolled sleeves, right wristwatch, clear left forearm, separate hands and legs, clothing and boots. No weapons or holster. Evaluate geometry only at this stage.

Smooth Stylized Realism with natural proportions, clear silhouettes, smooth organic forms, restrained bevels and minimal wear, without cartoon outlines. Compose for a side-on adventure in dry late-autumn blue hour, cool shadows and warm highlights, with deep navy #172536, slate #496780, mist #91A8B8, brass #D2A354, ivory #EFE6D2 and crimson #A32E38. Keep the mood suspenseful, melancholic and cinematic.

Follow the specified framing, output size, background and separation requirements. Keep the subject readable at gameplay scale, with no lettering, watermark, interface or unintended objects. Match the supplied approved reference where applicable.
```

Actual interface for attempt 1 showed High Detail, Meshy 6 Lite, Pose off, CC BY 4.0 and a 10-credit quote. Optional controls absent from the panel were not verified. The developer used the single REF-01 image and downloaded the untextured GLB. Starting balance 110 credits and 10 downloads. The developer reported 130 credits and 9 downloads afterward. The 30-credit first-generation login bonus offsets the 10-credit charge. One of four Token attempts used.

### Prompt notes

Record tool, source prompt ID, observed drift, one changed element, new prompt ID and observed result per retry. Leave unknowns explicit.

**REF-01-v01 · ChatGPT Images on Plus.** One submission produced two images. The developer sent only lines 79–88 of the original draft, beginning “Dress him” and omitting the opening framing and identity paragraphs. See the [submitted text](AssetLog.md#ref-01-submission). No follow-up instruction or retry. The file ending in `-1.png` showed overlapping fingers. The developer approved `Full-Body Studio Portrait, Corrected Hands-2.png` for its clearly separated fingers. The v02 inventory suffix identifies the output, not a second prompt.

## Generation budget

| Resource | Allocation | Control |
|---|---|---|
| ChatGPT Plus | 4 anchor candidates + 2 Token refinements + 6 background sources + 2 landmarks + 3 menu candidates = **17 estimated images** | Flexible within existing limits. Additional iterations need approval. Reuse the menu art for victory. |
| Meshy 6 Lite | Up to 4 Token attempts + 6 emergency reserves = **10 mesh-only attempts** | Planning rate 10 credits each, 40 + 60 = 100 credits. Verify live balance, rates and download rights before use. Reserve use requires a decision. |
| Remaining outputs | Code, licensed packs or derivatives | No further paid tools, subscriptions or overages. Stop at a satisfactory result. |

The developer reports lecturer permission for the existing Plus subscription. No fixed image quota is assumed. Background layers are derived from selected source paintings. REF-01 complete. Two of four candidate slots used, 2 of 17 planned images used, 15 remaining.

## Whole-game asset inventory

Read each row as a production instruction. Braces expand to individual filenames, one per listed value. Each combination of two sets is intentional. IDs identify families only. Use the exact expanded path in the log. Folder paths are relative to Unity `Assets/` except `@/` at repository `ArtSource/`. One row can serve many placements. Reuse the same asset at every instance.

**P0** covers submission requirements and all visible placeholder replacements. **P1** improves presentation. **P2** adds optional variety. Promote any item needed for the brief or an otherwise visible placeholder to P0. Sizes for images, audio and materials are proposed export targets. The method names the main source. Blender cleanup and FBX conversion apply to models. See [source register](AssetLog.md) for attribution, fallback and selection status.

### Characters and equipment

| ID | Priority | Asset | Folder | File name | Size / target | How | Tool or source | Dependency and acceptance check |
|---|---|---|---|---|---|---|---|---|
| REF-01 | P0 | Anchor candidates | `@/Characters/Token/` | `Token_Anchor_v0{1,2,3,4}.png` | 1024 × 1536 | generate | ChatGPT Images | Approved lineup. Selected v02. Two outputs from one submission. |
| REF-02 | P0 | Reference refinements | `@/Characters/Token/` | `Token_{Front,Side}_v01.png` | 1024 × 1536 | generate | ChatGPT Images | Only as needed. Match anchor proportions. |
| CHR-01 | P0 | Clothed Token | `Art/Characters/Token/` | `SK_Token.fbx` | 1.80 m | generate | Meshy + Blender | REF-01. Validate hands, silhouette and Humanoid. |
| CHR-02 | P0 hair / Should holster | Hair and holster | `Art/Characters/Token/` | `SM_Token_{Hair,Holster}.fbx` | Head and shoulder fit | code | Blender | CHR-01. Hair separate, no duplicate revolver. |
| CHR-03 | P0 | Shared uniformed body | `Art/Characters/Soldier/` | `SK_Soldier.fbx` | 1.80 m equipped | pack | Tactical_Beard | Rig first. Remove historical symbols and check rifle and shield poses. |
| CHR-04 | P0 | Modular helmet and visor | `Art/Characters/Soldier/` | `SM_Soldier_{Helmet,Visor}.fbx` | Fit CHR-03 | code | Blender | Reuse helmet, visor only for shield variant. |
| CHR-05 | P0 | Armored Warden | `Art/Characters/Shared/` | `PF_IronWardenVisual.prefab` on `SK_Soldier.fbx` | 2.10 m equipped | pack | CHR-03 + Blender | Adapt body and rig. Check stance and braced grip. |
| CHR-06 | P0 | Armor and pack | `Art/Characters/IronWarden/` | `SM_Warden_{Helmet,Chest,ShoulderL,ShoulderR,ThighL,ThighR,Pack}.fbx` | Fit CHR-05 | code | Blender | Chest, shoulders and thigh assemblies detach together. Pack stays aligned. |
| CHR-07 | P0 | Actor assemblies | `Art/Characters/Shared/` | `PF_{Token,RifleSoldier,ShieldSoldier,IronWardenVisual}.prefab` | Four roles | code | Unity | Reuse bodies, maintain collider and reset ownership. |
| MAT-01 | P0 | Actor surfaces | `Art/Characters/Shared/` | `M_{Token,Soldier,IronWarden}.mat` | URP Lit | code | Blender + Unity | Match skin, clothing, beard and metal in side view. |
| MAT-02 | P0 | Baked actor maps | `Art/Characters/Shared/` | `T_{Token,Soldier,IronWarden}_{BaseColor,Normal,Mask}.png` | Up to 2048² | code | Blender | Use approved inputs. Export optional maps only where visible. |
| WPN-01 | P0 | Python revolver | `Art/Weapons/Revolver/` | `SM_Revolver.fbx` | Grip pivot | pack | notcplkerry | Check cylinder, optional holster fit, walnut and brushed metal. Omit speedloader. |
| WPN-02 | P0 | MP5 | `Art/Weapons/SMG/` | `SM_SMG.fbx` | Two grips | pack | Long Nguyễn | Apply UI-01 faction mark. Check support hand. |
| WPN-03 | P0 | M1-style rifle | `Art/Weapons/BattleRifle/` | `SM_BattleRifle.fbx` | Shoulder fit | pack | Syntaxes of Play | Wood stock, low-ready to aimed pose. |
| WPN-04 | P0 | Minigun | `Art/Weapons/Minigun/` | `SM_Minigun.fbx` | Rotating barrel pivot | code | Blender | Fit CHR-05. Test two grips and exposed spin. |
| WPN-05 | P0 | Feed belt | `Art/Weapons/Minigun/` | `SM_FeedBelt.fbx` | Curved deformable strip | code | Blender + Unity | Link pack and weapon across aim arc. |
| EQP-01 | P0 | Launcher, hook and shared textures | `Art/Equipment/Grapple/` | `SM_{Launcher,Hook}.fbx`, `T_Grapple_{BaseColor,Normal,Mask}.png`, `M_Grapple.mat` | Forearm and rope pivots, 1024² atlas | code | Blender + Unity | Check launch and retrieval. sRGB base color, tangent normal and linear metallic (R) with smoothness (A). |
| EQP-02 | P0 | Rope | `Art/Equipment/Grapple/` | `PF_GrappleLine.prefab` | Variable length | code | Unity | Visible rapid extension, stable while shooting. |
| EQP-03 | P0 | Shield | `Art/Equipment/Shield/` | `SM_Shield.fbx` | 0.85 × 1.45 m | code | Blender | Handle pivot. Pull outward and down to expose torso. |
| MAT-03 | P0 | Equipment surfaces | `Art/Shared/` | `M_{BrushedMetal,DarkMetal,Walnut,Leather,Visor}.mat` | URP Lit | code | Unity | Reuse across gear. Keep weapon silhouettes distinct. |

### Animation and pose coverage

| ID | Priority | Asset | Folder | File name | Size / target | How | Tool or source | Dependency and acceptance check |
|---|---|---|---|---|---|---|---|---|
| AN-01 | P0 | Shared movement | `Art/Characters/Shared/Animations/` | `AN_Shared_{Idle,Run,RunBack,Takeoff,Airborne,Fall,Land}.fbx` | In-place Humanoid | pack | Quaternius | Verify free clip coverage. Check foot slip and landings. |
| AN-02 | P0 | Traversal | `Art/Characters/Token/Animations/` | `AN_Token_{Hang,Swing,Retract,Pull}.fbx` | One pose or clip per file | code | Blender | Hook remains stable through swing, climb, yank and release. |
| AN-03 | P0 | Token handling | `Art/Characters/Token/Animations/` | `AC_Token.controller` | Layered upper body | code | Unity | Aim, turn, fire, switch, flinch and grappling overlap. |
| AN-04 | P1 | Pickup gesture | `Art/Characters/Token/Animations/` | `AN_Token_Reach.anim` | Short overlay | code | Unity | Acquisition immediate. |
| AN-05 | P0 | Soldier actions | `Art/Characters/Soldier/Animations/` | `AN_Soldier_{LowReady,Raise,Fire,Guard,GuardBreak,Recover,Death}.fbx` | In-place Humanoid | code | Blender | Adapt available clips. Rifle aligns, equipment drops beside body. |
| AN-06 | P0 | Boss actions | `Art/Characters/IronWarden/Animations/` | `AN_Warden_{Brace,SpinUp,Fire,Recover,Death}.fbx` | In-place Humanoid | code | Blender | Check barrel clearance and forward collapse. |
| AN-07 | P0 | Token defeat | `Art/Characters/Token/Animations/` | `AN_Token_Death.fbx` | Within 1 s retry | code | Blender | Stagger and kneel under fade. |
| AN-08 | P0 | Rig and grip presets | `Art/Characters/Shared/` | `PF_{AimRig,GripPoses,HitReaction}.prefab` | Reusable constraints | code | Unity | Test relaxed, revolver, rifle, launcher and shield poses. |
| AN-09 | P2 | Idle variety | `Art/Characters/Shared/Animations/` | `AN_Shared_IdleAlt.anim` | Loop | code | Unity | No gameplay displacement. |

### Kroskow, backgrounds and lighting

| ID | Priority | Asset | Folder | File name | Size / target | How | Tool or source | Dependency and acceptance check |
|---|---|---|---|---|---|---|---|---|
| ENV-01 | P0 | Street kit | `Art/Environments/Shared/` | `SM_{Street,Pavement,Wall,Joiner,Roof,Landing}.fbx` | 1 m grid | code | Blender | Fit current floors, boundaries, climb exits and recovery areas. |
| ENV-02 | P0 | Facade families | `Art/Environments/Kroskow/` | `PF_Facade_{A,B,C,D}.prefab` | 1 m modules | code | Blender + Unity | Vary opening street, approaches and upper streets. |
| ENV-03 | P0 | Architectural parts | `Art/Environments/Shared/` | `SM_{Window,Door,Balcony,Shutter,Chimney,Beam,Pipe}.fbx` | Modular | code | Blender | Roof and street silhouette, no false climb points. |
| ENV-04 | P0 | Interior and detour | `Art/Environments/Kroskow/` | `PF_{InteriorClimb,ServiceCourt,BrickTunnel,TunnelPortal}.prefab` | Match route | code | Unity | Readable climb and tunnel entrance, rear wall, exit and rejoin. |
| ENV-05 | P0 | Cover | `Art/Environments/Shared/` | `SM_{Crate,Stall,Barrier,Sandbags}.fbx` | Fit blockers | code | Blender | Civilian and military variants align with shot collision. |
| ENV-06 | P0 | Final encounter | `Art/Environments/Kroskow/` | `PF_{Bridge,BridgeCover,BridgeLedge,ShieldGate,EscapeGate}.prefab` | Match route | code | Unity | Keep gate order, cover, climbing, swinging and exit confirmation. |
| ENV-07 | P0 | Opening car | `Art/Environments/Kroskow/` | `SM_TokenCar.fbx` | Open trunk | code | Blender or licensed pack pending trial | Case and launcher visible. Respect dead-end reminder. |
| ENV-08 | P1 | Canvas transport | `Art/Environments/Shared/` | `SM_TransportTruck.fbx` | Period vehicle | code | Blender or licensed pack pending trial | Green, faction mark, no blocked path. |
| ENV-09 | P0 | Pickup displays | `Art/Equipment/Pickups/` | `PF_{HookCase,SmgCrate}.prefab` | Fit EQP-01 and WPN-02 | code | Unity | Case in trunk and SMG on supply crate. Hide acquired items. |
| ENV-10 | P0 | Checkpoint lantern | `Art/Environments/Shared/` | `PF_CheckpointLantern.prefab` | Two placements | code | Blender + Unity | Pass to activate. Emission changes without healing. |
| ENV-11 | P0 | Hook supports | `Art/Environments/Shared/` | `PF_{GoldHook,Bracket,AnchorBeam}.prefab` | Existing attachment points | code | Blender + Unity | Recognize valid anchors at every swing and climb. |
| ENV-12 | P1 | Town dressing | `Art/Environments/Kroskow/` | `SM_{Lamp,Wire,Flag,Tree,Vine,Laundry}.fbx` | Reusable props | code | Blender | Leave traversal clear. |
| ENV-13 | P2 | Extra dressing | `Art/Environments/Kroskow/` | `SM_{Bicycle,FlowerBox}.fbx` | Reusable props | code | Blender | Only if time permits. |
| ENV-14 | P0 | Shared tiles | `Art/Environments/Shared/` | `T_{Brick,Plaster,Stone,Wood,Metal,Roof}_{BaseColor,Normal,Mask}.png` | 1024² repeating | code | Blender + CC0 inputs | Inspect seams, omit unnecessary maps. |
| ENV-15 | P0 | Environment materials | `Art/Environments/Shared/` | `M_{Brick,Plaster,Stone,Wood,Metal,Roof,Lantern}.mat` | Shared URP | code | Unity | Use ENV-14, limited tint and wear variation, lantern emission. |
| BG-01 | P0 | Painting sources | `@/Backgrounds/` | `BG_{Street,Roof,Bridge}_v0{1,2}.png` | Landscape, target 16∶9 | generate | ChatGPT Images | Up to two per setting. Match horizon and dry blue hour. |
| BG-02 | P0 | Nine repeating layers | `Art/Backgrounds/Kroskow/` | `BG_{Street,Roof,Bridge}_{Far,Mid,Near}.png` | Target 2048 × 1024 | code | Scripted separation and tiling | BG-01. Check seams, mist and subtle parallax through full camera travel. |
| BG-03 | P0 | Landmark cutouts | `Art/Backgrounds/Kroskow/` | `BG_{ClockTower,Fortress}.png` | Up to 2048² alpha | generate | ChatGPT Images | Separate placements, gradual skyline reveal. |
| BG-04 | P0 | Parallax assembly | `Art/Backgrounds/Shared/` | `PF_Parallax.prefab` | Three depth bands | code | Unity | Reuse across exterior scenes. No seams at transitions. |
| LGT-01 | P0 | Blue-hour lighting | `Art/Environments/Kroskow/` | `LS_Kroskow.lighting` | Baked environment | code | Unity | Check readability in street, interior, tunnel and bridge. |
| LGT-02 | P1 | Local lamps | `Art/Environments/Shared/` | `PF_PracticalLight.prefab` | Limited real-time | code | Unity | Preserve shadows and frame time. |

### Menus, HUD and game states

T10-B/C uses the existing Kroskow roof layers for UI-04/05 and the live Token prefab in MainMenu. The scene-bound GameMenu builds UI-08/09/11 with shared uGUI controls and T10-A fonts. See [menu checks](Specs/ha04-menu-game-states.md).

| ID | Priority | Asset | Folder | File name | Size / target | How | Tool or source | Dependency and acceptance check |
|---|---|---|---|---|---|---|---|---|
| UI-01 | P0 | Vector masters | `@/UI/` | `{Faction,Compass,Title}.svg` | Scalable | code | SVG | Insignia E and compass inside the O in GOLD. |
| UI-02 | P0 | Fonts | `Art/UI/Fonts/` | `{CormorantGaramond,SourceSans3}.ttf` | Local font families | pack | Google Fonts | Preserve original names in archive and both OFL notices. |
| UI-03 | P0 | Font assets | `Art/UI/Fonts/` | `TMP_{Title,Heading,Button,HUD,Body}.asset` | 1080p reference | code | TextMesh Pro | Check weights, glyphs and scaling. |
| UI-04 | P0 | Menu illustration | `@/UI/` | `BG_Menu_v0{1,2,3}.png` | Landscape, target 16∶9 | generate | ChatGPT Images | Up to three candidates, select one. Stationary Token overlooking Kroskow. |
| UI-05 | P0 | Menu and victory backdrop | `Art/UI/` | `BG_Kroskow.png` | 1920 × 1080 | code | Derived from UI-04 | Separate atmospheric overlays. Preserve room for title and actions. |
| UI-06 | P0 | Icons | `Art/UI/Icons/` | `ICO_{Revolver,SMG,Hook,Pull,Checkpoint,Faction,Compass,Title}.png` | 256², title 1024 × 256 | code | SVG export | Ivory with brass accents. One weapon below health. |
| UI-07 | P0 | Prompts and reticles | `Art/UI/Icons/` | `ICO_{Keycap,Mouse,Aim,HookTarget}.png` | 128² | code | SVG export | Outlined keycaps, highlight active mouse button. Marker on valid hook only. |
| UI-08 | P0 | Controls | `Art/UI/Shared/` | `PF_{Button,Panel,Slider,Toggle,Dropdown,HealthBar}.prefab` | Scalable, sliced borders | code | Unity | Keyboard and mouse readability, shared across screens. |
| UI-09 | P0 | Menu screens | `Art/UI/Menus/` | `PF_{MainMenu,Pause,Settings,DisplayConfirm,ReturnConfirm,Credits}.prefab` | 1920 × 1080 reference | code | Unity | Play, Settings, Credits, Quit. Pause and resume. Scroll all credits. |
| UI-10 | P0 | HUD | `Art/UI/HUD/` | `PF_{PlayerHUD,EnemyHealth,BossHealth,Pickup,Tutorial}.prefab` | 1080p reference | code | Unity | Bars, unlocks and contextual tutorials never overlap. |
| UI-11 | P0 | Ending and retry | `Art/UI/Menus/` | `PF_{DeathFade,Victory}.prefab` | Full screen | code | Unity | One-second defeat fade, mission title and return button. |
| UI-12 | P1 | Health feedback | `Art/UI/HUD/` | `PF_{DamageTrail,LowHealth}.prefab` | 25 HP threshold | code | Unity | Immediate health change, delayed trail, subtle vignette. |

### Runtime effects and audio

| ID | Priority | Asset | Folder | File name | Size / target | How | Tool or source | Dependency and acceptance check |
|---|---|---|---|---|---|---|---|---|
| FX-01 | P0 | Shot effects | `Art/VFX/Combat/` | `PF_{Muzzle,Tracer,WarningLine}.prefab` | Four presets | code | Unity | Check visibility, cutoff at cover, warning ends on firing. |
| FX-02 | P0 | Impacts | `Art/VFX/Combat/` | `PF_Impact_{Masonry,Metal,Wood,Glass,Ground,Generic,Blood}.prefab` | Short bursts | code | Unity | Pool, match surface, no lingering decals. |
| FX-03 | P0 | Armor break | `Art/VFX/Combat/` | `PF_ArmorBreak.prefab` | Single threshold event | code | Unity | Sparks and smoke accompany the detachable armor. |
| FX-04 | P0 | Hit feedback | `Art/VFX/Shared/` | `SH_HitFlash.shadergraph` | Short flash | code | Unity | One adjustable flash with physical response. |
| FX-05 | P1 | Interaction | `Art/VFX/Shared/` | `SH_Rim.shadergraph` | Shared intensity | code | Unity | Eligible targets only. |
| FX-06 | P1 | Movement and atmosphere | `Art/VFX/Shared/` | `PF_{LandingDust,ReleaseWind,Leaves,ChimneySmoke,MenuMist,MuzzleLight}.prefab` | Brief or looping | code | Unity | Reuse menu and street effects. Limit flashing. |
| FX-07 | P0 | Particle masks | `Art/VFX/Shared/` | `T_{Soft,Streak,Spark,Smoke}.png` | 128² alpha | code | Procedural texture | Reusable masks in built-in Particle System. |
| SND-01 | P0 | Movement | `Audio/SFX/` | `SFX_{Step,Land,Fall,Voice_Effort}.wav` | 0.1–1 s | code | Synthesis | Step at run contacts. One breathy grunt on takeoff. |
| SND-02 | P0 | Grapple | `Audio/SFX/` | `SFX_Hook_{Launch,Attach,Detach,Swing,Climb,Retract,Pull,ShieldBreak}.wav` | 0.1–2 s | code | Synthesis | Mechanical release, cable friction and latch. Stop loops on death. |
| SND-03 | P0 | Reports | `Audio/SFX/` | `SFX_{Revolver,SMG,Rifle,Minigun}_Fire.wav` | 0.1–2 s | code | Synthesis | Distinct muzzle reports with brief reflections. Limit concurrent voices. |
| SND-04 | P0 | Handling | `Audio/SFX/` | `SFX_{Aim,Switch,RifleRaise,SpinUp,SpinDown,Drop}.wav` | 0.1–2 s | code | Synthesis | Check transitions, cancellation and boss recovery. |
| SND-05 | P0 | Surface sounds | `Audio/SFX/` | `SFX_Impact_{Metal,Solid,Soft}.wav` | 0.1–1 s | code | Synthesis | Separate hit cues. Further surface classification deferred. |
| SND-06 | P0 | Combat | `Audio/SFX/` | `SFX_{Hit,Guard,ArmorBreak,PlayerDeath,SoldierDeath,BossDeath}.wav` | 0.1–2 s | code | Synthesis | Boss metal hits, distinct defeat events. |
| SND-07 | P0 | Voices | `Audio/SFX/` | `SFX_Voice_{Effort,Pain,SoldierPain,SoldierDeath}.wav` | Under 1 s | code | Synthesis | Shared nonverbal cues pitched down for Warden. |
| SND-08 | P0 | Progress | `Audio/SFX/` | `SFX_{HookPickup,SmgPickup,PullUnlock,Checkpoint,Gate,Escape,Retry}.wav` | 0.2–2 s | code | Synthesis | Single cue per event, no repeated unlock on retry. |
| SND-09 | P0 | Interface | `Audio/SFX/` | `SFX_UI_{Hover,Select,Confirm,Cancel,Pause,Resume,Tutorial}.wav` | 0.05–0.5 s | code | Synthesis | Audible during pause as appropriate. |
| SND-10 | P0 | End cues | `Audio/SFX/` | `SFX_{Victory,Defeat}.wav` | Victory ≤3 s, defeat ≤1 s | code | Synthesis | Ascending and descending chimes fit transitions. |
| SND-11 | P0 | Heartbeat | `Audio/SFX/` | `SFX_Heartbeat.wav` | Loop | code | Synthesis | Quiet below or at 25 HP, stop on recovery or defeat. |
| AMB-01 | P0 | Town ambience | `Audio/Ambience/` | `AMB_Kroskow.ogg` | Seamless loop | code | Procedural mix | Wind, leaves and distant town. Quieter in gameplay. |
| AMB-02 | P0 | Localized ambience | `Audio/Ambience/` | `AMB_{Tunnel,Bridge}.ogg` | 24 s loops | code | Procedural mix | Bells in town bed. Indoor hush and ravine wind. |
| MUS-01 | P0 | Music | `Audio/Music/` | `MUS_{Menu,Kroskow,Combat,Warden}.ogg` | Four streaming loops | code | Original synthesis | Crossfade and check seams and combat readability. |

## Route audit

| Playable moment | Presentation to replace and verify |
|---|---|
| MainMenu → Play | UI-01–09, title music, ambient loop and menu actions. |
| Opening street → dead end → car | Token, rifle soldier, cover, reminder and trunk case. Preserve pickup order. |
| First and second rooftop swings | Gold supports, aiming, shooting while attached, release, landing and missed-swing recovery. |
| Street checkpoint → interior climb | Lantern, street cover, foreground visibility, vertical rope and retry feedback. |
| Shield approach → passage | Teach the first pull during play without a camera takeover or confirmation. Preserve guard opening, gate and SMG reward. |
| Upper streets → optional service tunnel | Combined shooting and traversal. Both routes rejoin with no grenade reward in HA04. |
| Boss checkpoint → fortified bridge | Warden, boss bar, cover, ledge, swing anchors, spin-up, tracers, armor break, death and locked exit. |
| Escape → MainMenu | Confirmation, victory illustration and cue, manual return. Verify pause, settings, death and retry at applicable stages. |

Audit against the saved scene and runtime-created visuals before submission. Record any additional production file separately, including generated maps, supporting materials and extracted clips. A shared asset may replace many placeholders. The disabled regression scene retains its fixtures.
