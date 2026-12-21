# Feature backlog and scope plan

> HA04 scope follows the released Generative Assets brief. Effort is relative (S/M/L). Existing gameplay scope carries forward.

## Backlog (MoSCoW)

- **Must:** required for the complete demo from main menu to ending.
- **Should:** important, but the game works without it; none assigned yet.
- **Could:** optional, after Musts are secure.
- **Won't (this semester):** explicitly excluded.

| Feature | MoSCoW | Why | Effort (S/M/L) |
|---|---|---|---|
| Main menu, playable start and clear escape ending | Must | Complete demo from entry to completion | S |
| 2.5D movement, jumping and side-on camera | Must | Agreed presentation and basic traversal | M |
| Shortened Kroskow level: rooftops, streets and building interiors; 10–25-minute target | Must | Agreed setting and playtime | L |
| Starting revolver and fixed-point SMG unlock; aim and shoot while swinging | Must | Contrasting weapons and combined combat/traversal support the powerful, resourceful experience | L |
| Early hook pickup at car; swinging and rope climbing | Must | Versatile tool and traversal identity | L |
| Fixed-point enemy-pull unlock and shield guard breaking | Must | Required skill unlock with a combat purpose | L |
| Firearm soldiers | Must | Ordinary opposition; firearm still undecided | M |
| Shield soldiers | Must | Pulling breaks their guard before damage | M |
| Protected minigun boss | Must | Escape finale; resists pulling, vulnerable during firing pauses | L |
| Health, death and checkpoint retries preserving unlocks | Must | Retries restore health and encounter state | M |
| Hook-based pulling of designated objects | Could | Adds traversal options. Keep the current prototype and defer improvements until time allows | M |
| Ammo and magazine system | Could | Adds reload and resource management after core combat is playable | M |
| Pistol | Could | Additional weapon feel | M |
| Grenade | Could | Optional combat variety | M |
| Hook launch toward an anchor | Could | Additional traversal; XP unlock is a future possibility, not a required XP system | L |
| Crafting | Could | Only if time remains; scope undefined | L |
| Multiplayer | Won't | Single-player demo | L |
| Military-to-monster transition | Won't | Later full-game progression | L |
| Motorcycle section | Won't | Separate gameplay outside demo | L |
| Levels beyond Kroskow | Won't | One shortened first level | L |

## Scope plan

HA04 is due before Lesson 12. Submit the pushed repository link and grant the lecturer access if private. Calendar dates remain unconfirmed. Preserve the existing Kroskow route. Check the 10-25 minute target separately for the final demo.

| Deadline | What must be playable | Backlog items |
|---|---|---|
| Home Assignment 02 · Prototype · Lesson 7 | Small placeholder route from start to ending: movement, combat including shooting while swinging, hook pickup, swinging, rope climbing, both unlocks, shield guard breaking, basic boss and death retry | Simplified Musts; full length and polish deferred |
| Home Assignment 03 · Agentic Workflow · Lesson 10 | Expanded Kroskow route with integrated encounters, unlocks, checkpoints and boss; pacing tested toward 10–25 minutes | Level, enemies, progression, checkpoints and boss |
| Home Assignment 04 - Generative Assets - before Lesson 12 | Main menu through escape with consistent visuals and audio, no visible placeholders or Console errors | Whole-game art and sound, procedural variations, credits and source records (see below) |
| Final Project · 3 days before Lesson 14 | Every Must done; complete PC demo from main menu to ending with gameplay duration checked | All Musts |

### HA04 completion checks

- Plan the full game in Docs/ArtStyle.md using the six style sections, versioned blocks, anchor, methods (generate/code/pack), free generation budget, prompts and correction notes. Add the asset rules to AGENTS.md before generation.
- Replace characters, key items and backgrounds. Use 1 Unity unit per metre. Create simple environment pieces, props, UI and icons in code or SVG as applicable. Include at least two kinds of code-generated variation.
- Cover each action and key event with SFX, code the win and lose jingles and include one publishable gameplay track. Menu music is optional.
- Keep untouched originals in ArtSource/. Log each asset, source, versioned prompt where applicable, licence, attribution, edits and date in Docs/AssetLog.md. Build credits from the log.
- Review the art against the anchor, sample Inspector imports and play from menu to escape. Log each session with personal verification, review one PR per task, and submit from a clean, pushed repository.

**Riskiest Must, and my plan B:** Making the hook's traversal and combat functions work reliably together in 2.5D, including shooting while swinging. The fallback uses designated swing/climb anchors and controlled enemy-pull reactions. Preserve swinging, climbing up and down the rope, and enemy pulling that breaks shield guard. The boss resists pulling. The optional object-pull prototype uses designated movable objects.

**Control decision:** WASD movement, Space jump, Left Ctrl aim, left-click shooting, right-click hook use (hold to maintain attachment/swing, release to detach); hold W while attached with right-click to climb up the rope. The attached hook stays on its target while the mouse independently aims the gun. Controls are provisional and may be refined through playtesting.

**Open decisions:** rope descent and pulling inputs, whether shooting requires aiming, and quickfire behaviour; soldier firearm; art direction and choice of verified tools and assets; checkpoint placement and exact encounter reset boundaries. 21 January 2027 is only the developer's estimate for Lesson 14, not an official date or deadline. Final submission is three days before Lesson 14 per the template; retain lesson-based milestones until official dates are confirmed.
