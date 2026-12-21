---
name: plan-feature
description: Plan or revise exactly one Cave of Gold feature. Interview the developer one question at a time and draft a spec and task plan with numbered checks. Use for feature design and spec review. Stop before implementation.
---

# Plan one Cave of Gold feature

Write only the selected feature spec and matching task plan. Do not write code or automated tests, change Unity scenes, assets or settings, run builds or Play Mode, edit templates or other project documents, commit, or push.

## 1. Read the project context

Use files available in the ChatGPT project, chat attachments, or an accessible project folder. The paths below are relative to the `AI-Driven-Project` repository root.

- Read `AGENTS.md` and `AGREEMENT.md` for project conventions and decision ownership. Use the current Unity project and recent decisions to confirm relevant facts.
- Use `kits/game-design-kit-20261029T113313Z-1-001/game-design-kit/Docs/` as the docs directory. Read `HLD.md` for the target experience and core loop, `Backlog.md` for priorities and milestone scope, and the relevant entries in `DevLog.md` for decisions and prototype status.
- Read `kits/context-kit/context-kit/templates/SPEC-template.md` and `kits/context-kit/context-kit/example/example-spec-health-pickup.md`. Check the docs directory's `Specs/` folder for an existing spec and related behavior. For a project example, read `camera-follow.md` for measurable framing checks or `health-death-and-checkpoint-retry.md` for state and reset cases.
- Inspect relevant scripts, input actions, or scene and fixture names under `AI_Driven_CaveOfGold/` when they affect the design or test setup. The existing **Tests and Placeholders** scene is an option when it has a suitable fixture. Name any proposed fixture as such.
- If project files are unavailable, ask for the most useful missing material in one question. For a new feature, start with the relevant HLD and backlog context. For a revision, start with the current spec. Use the section guide below if the template is unavailable. Flag project details that still need confirmation.

## 2. Interview the developer

1. Use the feature or spec named in the request. If several features are named, ask which single feature to plan. If none is named, propose one small Must from the current milestone and ask whether to plan it. If the milestone scope is unavailable, ask which feature the developer wants to plan. Identify its player outcome, milestone scope, and relevant dependencies.
2. Ask the highest-impact unanswered design question in plain language, then wait for the answer. Ask at most one question per turn. Offer short options with a concrete gameplay consequence when useful. Skip decisions the developer or project docs already settled.
3. Work through the normal player flow, inputs, eligibility, feedback, meaningful limits, and exceptions as relevant. Check interactions with neighboring systems. When the feature touches hook attachment or gun aim, preserve their independence so Token can aim and shoot while swinging. For HA03 scope, favor the smallest version that supports the playable start-to-end loop. Placeholder art and sound are acceptable.
4. Ask the developer to settle material conflicts or missing gameplay rules. Record answers in the relevant spec sections. Label provisional tuning values with units and use them as first-playtest targets only when agreed. If the developer defers a decision that affects a criterion, mark the spec as a draft and state the open decision and the check it blocks.

## 3. Write or revise the spec

Use the existing spec when revising a feature. For a new spec, use `Specs/<feature-slug>.md` under the docs directory. Save the spec there if the project folder is writable. Otherwise, provide the complete Markdown in chat or as a downloadable `.md` file and list the intended repository path. Preserve approved decisions, local edits, and the template's structure. Aim for one page and remove all template prompts.

- **Goal** — State what the player gains and connect it to the target experience in `HLD.md`. Say where the feature fits in the core loop when relevant.
- **Acceptance criteria** — Use a numbered list of manual Unity Play Mode checks. Give each check a reproducible starting state, one player action or trigger, and an observable pass/fail outcome. Name the scene or test setup when needed. Include exact values, units, or tolerances for measurable rules. Split different outcomes into separate checks. For example, “Start on the movement runway. Hold D for 1 second. The camera pans right and Token stays within the middle 60% of the Game view.”
- **Edge cases** — State the expected behavior at relevant limits and under unusual timing or states. Consider simultaneous inputs, held inputs after a state change, ineligible targets, airborne or dead states, and checkpoint resets when relevant. Give material exceptions their own numbered checks or point to the checks that cover them.
- **Examples** — Give concrete before/action/after cases using the same rules and values as the criteria.
- **Out of scope** — Name neighboring mechanics, polish, optional backlog items, or later-milestone work excluded from this feature. Link related specs when useful.
- **Context for the agent** (optional) — Link related specs, scripts, or test fixtures. Note agreed dependencies, who owns shared state, and any integration constraints that affect the behavior.

## 4. Write the matching plan

Use the same slug in `Docs/Plans/<feature-slug>.md`. Link the spec and label the plan Draft until approved. For each small task give an ID, dependencies, expected files or scene objects, branch name, numbered acceptance criteria mapped to spec IDs, and a reproducible check with its expected result for each criterion. Identify Edit Mode tests and manual checks separately. Sequence edits to shared scenes. Each task must fit one PR.

## 5. Review and stop

Check every spec criterion has a task and a check. Present both paths, decisions and open questions. Wait for explicit developer approval. Record approval only when received.

## Don't

- Don't invent decisions, expand scope, write code or change scenes.
- Don't mark tests passed, commit or publish during planning.
