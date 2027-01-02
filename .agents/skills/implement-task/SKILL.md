---
name: implement-task
description: Use when implementing one developer-approved Cave of Gold plan task or correcting that task after review.
---

# Implement one task

1. Read AGENTS.md, AGREEMENT.md, the matching spec and plan, and the developer approval. Identify the task ID, dependencies, allowed files and checks. Stop if approval or a required decision is missing.
2. Check `git status -sb` and the current branch. Preserve unrelated work. For a new task verify the latest merged assignment-04 tip and create the planned branch from it. For a correction stay on the existing task branch. Stop on conflicting changes or an unverifiable base.
3. Implement only this task. Use Unity Editor operations for assets and preserve .meta identities. Add the planned tests. Check the diff including new files.
4. From the repo root set `$project = (Resolve-Path AI_Driven_CaveOfGold).Path` in PowerShell. With the Editor open and out of Play Mode, run `unity recompile --project-path "$project" --timeout 90`, then `unity command test run --mode all --async-tests true --project-path "$project" --caller plugin --skill implement-task`. Poll `unity command test status --detail failures --project-path "$project" --caller plugin --skill implement-task` until complete. Check the Console. If closed, use the batch equivalents in .codex/hooks/unity_hooks.py. Check installed CLI help if command support differs.
5. Show the actual commands, exit codes and output, including test counts and failures. Report each criterion, affected files and scene objects, setup and manual Play Mode checks. Flag missing evidence or zero Edit Mode tests as pending. Hand off for logging and review.

## Don't

- Don't combine tasks, change unrelated files or hand-edit Unity scene, prefab or asset text.
- Don't claim playtesting from compilation or a successful test launch.
- Don't commit, push or open a PR in this step.
