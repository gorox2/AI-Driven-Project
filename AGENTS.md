# Cave of Gold — notes for the agent

## Project

- Open `AI_Driven_CaveOfGold/` in Unity 6.3 LTS (`6000.3.28f1`). The project uses URP and the new Input System only.
- The game is a single-player Windows demo with 3D characters and environments, a side-on orthographic camera, and movement constrained to a plane.
- I plan, direct, review, playtest, approve every commit and push, and personally merge PRs. The agent writes the code. Read `AGREEMENT.md` for our working process.
- The course docs live in `kits/game-design-kit-20261029T113313Z-1-001/game-design-kit/Docs/`. Read `HLD.md` for design, `Backlog.md` for scope, and `DevLog.md` for prior decisions.
- For HA04, use the Lesson 12 scope in the backlog. Preserve the playable route and replace all presentation placeholders in the shipped game. Keep the prototype regression scene separate.

## Workflow

For HA04, use `assignment-04` as the integration branch. The HA03 baseline is `assignment-03`. GitHub currently defaults to an older assignment. Always specify the base. Paths beginning with `Docs/` refer to the course docs above.

1. Run `$plan-feature`. Resolve open decisions, draft a spec and small task plan, and wait for developer approval before coding. Include both documents in the first task PR.
2. Run `$implement-task` for one approved task on a dedicated branch from the updated integration branch. Compile, run tests and show the commands and output.
3. Run `$devlog` for each session. The developer reviews the entry, supplies time and writes their own verification before committing.
   Use only the main AI-Driven-Project checkout's course `Docs/DevLog.md`, including when working in a linked worktree. Resolve the main checkout with `git worktree list --porcelain`. Never write separate session drafts or another worktree's log. Read back the saved heading and verify the session number occurs once in the main file before reporting it. If unavailable, flag the blocker.
4. Run `$review-task` locally on the complete task diff. Report findings without fixes. If changes are needed, repeat implementation and review before publishing.
5. After a passing review, use the publication step of `$review-task`. Show the proposed commit and wait for approval. Push only the approved task branch with permission, then open one PR using the repository template. The developer reviews and merges on GitHub. Synchronize the base before the next task.

## Assets

Before asset work, read [ArtStyle.md](kits/game-design-kit-20261029T113313Z-1-001/game-design-kit/Docs/ArtStyle.md) for the approved look, inventory and prompts, [AssetProduction.md](kits/game-design-kit-20261029T113313Z-1-001/game-design-kit/Docs/AssetProduction.md) for production and checks, and [AssetLog.md](kits/game-design-kit-20261029T113313Z-1-001/game-design-kit/Docs/AssetLog.md) for sources and credits. Keep the workflow above. Ask one unresolved design question at a time with a recommendation and production trade-off.

### Direction, prompts and budget

- Preserve Smooth Stylized Realism, approved silhouettes, materials and colors. Use the guide's HEX values and per-asset dimensions for code-created visuals, including SVG, textures and shaders. Follow its audio direction for coded sounds. Ask before changing the design. Finish P0 before P1 and P2.
- Check the inventory ID, filename, dimensions and method (generate, code or pack). Reserve generation for detail that needs it. Before generation, report the total estimate, attempts used and remaining allowance. Plan for 17 images within existing ChatGPT Plus limits. Get approval for additional iterations.
- Reserve all 10 Meshy attempts for characters. Allow up to 4 for Token and keep 6 for emergencies requiring developer approval. The estimate assumes 10 credits each, 100 total. Verify current rates, free balance and download rights first. Spend no additional money.
- Write each image, sound or 3D prompt under Prompts in ArtStyle.md before use. Save the prompt ID, target filename, tool and plan, output size, style version and exact reference filenames. Write the subject and technical requirements, then copy the current style and technical blocks verbatim. For the first anchor, name the available approved references and flag the missing anchor. Subsequently attach the selected anchor and subject reference. The developer runs the saved prompt unchanged and selects the result.
- On feedback, preserve the previous prompt and change one element. In Prompt notes record the tool, old and new IDs, observed problem, change and actual outcome when known. Bump the style version for approved changes to palette, lines, view or mood.

### Rights, storage and production

- Prefer CC0. Allow CC BY with attribution. Use only developer-approved sources, sites, packs and tools. Propose additions on demand with purpose, cost, terms and fallback. Disable training on prompts and uploads where available. Check rights for the actual plan, including edits, publication and redistribution of editable sources. Review the terms with the developer before claiming clearance. Pause affected work if rights or costs are unclear.
- When the developer approves a visual concept, preserve the full sheet in the developer's external `ReferenceArchive`. Keep the original filename in a new version folder, verify SHA-256 against the source and update the private visual catalog and manifest. If the drive or source is unavailable, record that status and resolve it before dependent production. Never overwrite an original.
- Update the [concept catalog](ArtSource/References/README.md) and AssetLog.md with the CON ID, source, archive-relative path, hash, approval and recovery status, selected panels, exclusions and related inventory IDs. Keep private links, machine paths and study images out of Git. Do not infer permissions from possession. If a study becomes a production input, verify its terms and follow the production source and logging rules.
- Commit permitted production originals under repository-root `ArtSource/` outside Unity with the corresponding approved task. Keep original filenames in unique version folders. Never edit, rename, move or delete archived files. Work on copies outside the archive and add meaningful milestones as new versioned files. Map each source to stable, type-prefixed Unity filenames.
- Prefer ordinary Git. Review files above 50 MiB and keep regular files below 100 MB. Before selective LFS, verify quota, projected storage and bandwidth, zero-overage protection and developer approval. If uncertain, propose a smaller compliant alternative.
- Automate Blender modeling, cleanup, UVs, materials, rig corrections and pose tests where feasible. Check scale, pivots, attachment points, deformation and grips. Export production models as FBX and in-place animations as separate FBX files. Preserve compatible Humanoid skeletons. Try shared clips and Unity constraints for missing motion. If a rig still fails, propose a compatible substitute or simpler pose for approval.

**Developer approvals** — Obtain concept approval before spending 3D credits, model approval before substantial cleanup or rigging, and integrated approval under actual gameplay camera and lighting before accepting the result. Commit and push approvals remain separate.

### Unity import and review

The developer copies selected production files into Unity under their inventory names and applies Inspector settings one folder at a time. When asked, compare imports with the handbook and report file, expected setting and actual value. Never change import settings yourself. Use 1 Unity unit per metre for geometry. Agree on world-sprite PPU only if world sprites are introduced.

| Folder under `Assets/` | Import checks |
|---|---|
| `Art/Characters`, `Art/Weapons`, `Art/Equipment`, `Art/Environments` | FBX, metre scale, external shared URP materials, correct normals and pivots, no automatic gameplay colliders. Humanoid for people only. Verify lightmap UVs for baked geometry. |
| Character animation subfolders | Humanoid, matching avatar, in-place clips, cyclic loops only. Check feet and grips. |
| `Art/Shared` and model textures | Proposed maximums of 2048 px for key actors and 1024 px for tiles and ordinary props. sRGB color, linear masks, normal map type for normals. Check mipmaps, bilinear filtering and compression at gameplay distance. |
| `Art/Backgrounds` | Bilinear, alpha where needed, horizontal repeat for tiling layers, clamp cutouts. Check parallax seams. |
| `Art/UI` | Raster sprites, bilinear, alpha, no mipmaps, panel slicing borders. Start with 100 reference PPU for UI only and uncompressed sharp icons. Check at 1920 × 1080 and below. |
| `Art/VFX` | Small alpha masks, bilinear, clamp unless tiled. Check overdraw and pooling. |
| `Audio/SFX` | Mono positional cues, Decompress On Load, PCM for short clean cues or ADPCM after listening tests. |
| `Audio/Music` and `Audio/Ambience` | Stream long OGG Vorbis assets, preserve stereo beds and check loop seams. |

- Change scenes and prefabs through Unity CLI in the Editor. Save affected prefabs and run `scene save` for scene changes. Show the developer a Game view capture after setup. Compare with the anchor at gameplay distance. Keep gameplay colliders independent of animation.
- Check affected route and prototype regressions, including aiming while swinging when character rigs change. Verify the shipped route has no visible placeholders or Console errors. Profile against 1080p at 60 FPS on documented mid-range hardware. Report observed results and outstanding checks separately.
- Add one AssetLog.md row per actual file, including originals, derivatives, code-created work and every new asset under `Assets/Art`, `Assets/Audio` or `Assets/Models`. Record identity, paths, method, tool and version, source, date, terms, attribution and edits. Copy the exact saved prompt, style version and references for generated files. Link scripts for code and source URLs for packs. Mark unknowns `[?]` and ask the developer. Resolve them and reconcile credits with shipped assets before release.

## Architecture

- Keep the Tests and Placeholders scene available for prototype regression checks.
- Keep gameplay code under `Assets/_Game/Scripts/`, with folders by feature and namespaces under `CaveOfGold`.
- Start with Inspector fields for tuning. Use a ScriptableObject config when multiple objects need to share the same values.
- Give each gameplay state one owner. Define the owner and how other components interact with it in the relevant feature spec.

## Conventions

- Write and review one spec per feature under the course docs' `Specs/` folder before implementing it. Use `kits/context-kit/context-kit/templates/SPEC-template.md` and numbered acceptance criteria I can test in Play Mode.
- If a spec leaves gameplay behavior open, ask me and record my decision in the spec before implementing that behavior.
- Keep the hook attachment independent of gun aim so the player can aim and shoot while swinging.
- Treat `Assets/TutorialInfo/` as Unity onboarding material. Keep gameplay code out of it.
- Verify unfamiliar Unity APIs against the project's Unity and package versions before using them.

## Never do

- Never hand-edit `.unity`, `.prefab`, or `.asset` files as text. Make scene and asset changes through the Unity Editor using Unity CLI. If the Editor is unavailable, give me the steps to apply.
- Never add gameplay outside the agreed spec or my request.
- Never commit or push without explicit developer approval for that exact operation. Never push to main or the integration branch, force push, approve, close or merge a PR, or skip a workflow step.
- Never put passwords or API keys in the repository.

## When you finish a task

- Report the files, scene objects, and assets you changed or that I still need to set up.
- For each numbered criterion, report what you verified and what I should test in Play Mode. Include any Console errors or warnings you observed.
- Record significant AI contributions in the Dev Log for the session. The agent may draft the entry. I review it and write “How I verified it” myself.


## Usage efficiency — HA04

- Prioritize implementation over additional planning.
- Reuse approved decisions, specifications and existing assets.
- Keep specifications and plans concise and proportional to task complexity.
- Read only relevant documentation sections and source files,
  while satisfying required project instructions.
- Avoid repeating previously established information.
- Keep progress updates and final reports concise.
- Batch compatible implementation changes within approved tasks.
- Ask only questions that materially affect design, scope,
  correctness, cost or required approvals.
- Render only the views necessary for the current approval.
- After two unsuccessful approaches, reassess before continuing.
- Avoid unnecessary tool calls and excessive terminal output.
- Preserve mandatory testing, reviews, documentation and approvals.
- Prioritize P0 completion before optional visual refinements.
- Do not introduce additional paid services.
