---
name: review-task
description: Use before publishing one Cave of Gold task or rechecking it after corrections. Review locally and report findings without applying fixes.
---

# Review one task

1. Read AGENTS.md, AGREEMENT.md, the approved plan and spec. Confirm the task branch and base. Check `git status --short --untracked-files=all`, `git diff assignment-04...HEAD`, `git diff HEAD` and `git diff --check`. Inspect new files and distinguish existing untracked material from task changes.
2. Compare each criterion with code, scene configuration and actual check evidence. Report pass, fail or pending with a file or observation for each. Check Edit Mode counts, relevant Play Mode results, compilation and Console errors and warnings. Request fresh evidence for stale checks.
3. Check project rules, unexpected files, missing .meta files, DevLog completeness and developer verification. Report findings by severity with paths and reproduction steps. Stop on failures, pending required checks or unexplained changes. Return corrections to implementation.
4. Only after a clean review, present exact files and proposed commit message. Wait for explicit approval. Stage only approved paths, verify the staged diff, then commit as approved. If the content changes, review again.
5. With explicit push approval, push only this task branch. Confirm the remote assignment-04 base exists and check for an existing PR first. Fill .github/pull_request_template.md sections in a temporary body file outside the repo with actual evidence and AI disclosure. Run `gh pr create --base assignment-04 --head <branch> --title "<task ID and goal>" --body-file <path>` once. Report the verified URL or the exact blocker. Leave the merge to the developer.

## Don't

- Don't fix findings, silently omit criteria, or treat zero tests as a pass.
- Don't publish before review, use the default base, force push, approve, close or merge a PR.
