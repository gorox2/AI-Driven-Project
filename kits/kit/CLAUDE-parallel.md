## Workflow: one task, one branch, one pull request

- One task, one branch: `task/[short-name]`, made from an up-to-date `main`.
- Never commit on `main`. Before you change anything, check the branch. If it's `main`, stop and ask.
- A task is done when it compiles, the Edit Mode tests pass, the Console has no new errors, and you have said
  what to try in Play Mode.
- Commit on the task branch and push only that branch. The developer approves each commit and push.
- Open the pull request with `gh pr create --base main`. Fill the body in from `.github/pull_request_template.md`.
- Never merge, close or approve a pull request, and never change repository settings. The developer does that.
- Never ask for, print or store a GitHub token.

## Parallel work

- Two or more tasks at once go through the manager skill (`/manager`). The developer talks only to the manager.
  Workers report to the manager, never to the developer.
- Max workers at once: 2
- Each task runs in its own worktree folder next to this one (`../[this folder]-[short-name]`), on its own
  branch, with its own Unity Editor.
- Every Unity command names its folder at the end: `unity command ... --project-path "[folder]"`, in this
  folder too. Without it, the Unity CLI can reach another folder's Editor.
- Never copy `Library/` between folders, never open one folder in two Editors, and close a worktree's Editor
  (`unity close "[folder]"`) before `git worktree remove`.
- While `agent-locks.json` exists, a task edits only its own files. A hook enforces it. Git-ignored files
  (`Logs/`, `Temp/`) are free.
- The developer merges pull requests one at a time. After each merge: `git pull` here, recompile, run every test.
