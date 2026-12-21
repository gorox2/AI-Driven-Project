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
4. Run `$review-task` locally on the complete task diff. Report findings without fixes. If changes are needed, repeat implementation and review before publishing.
5. After a passing review, use the publication step of `$review-task`. Show the proposed commit and wait for approval. Push only the approved task branch with permission, then open one PR using the repository template. The developer reviews and merges on GitHub. Synchronize the base before the next task.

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
