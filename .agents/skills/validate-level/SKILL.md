---
name: validate-level
description: Audit a saved Cave of Gold Unity scene before playtesting or reviewing layout, pickups, checkpoint resets, boss and escape wiring. Report findings without changing assets.
---

# Validate one Cave of Gold level

1. Read AGENTS.md. For Kroskow, read the approved route spec and plan. For Tests and Placeholders, use the prototype specs for the fixtures under review. Identify the saved scene under AI_Driven_CaveOfGold/Assets/Scenes. If ambiguous ask which scene. Treat Tests and Placeholders as independent fixtures. Compare Kroskow against the approved full route.
2. From the repository root run the command below using the actual scene path. The script reads saved text only. Report its output and exit code. Resolve warnings against the Inspector and code. Prefab instances, unsaved changes, active hierarchy, missing external scripts and runtime links require Editor inspection.
3. In Unity check the correct scene is open, one active Token at the intended spawn, the camera follows Token, no missing scripts or Console errors, and each checkpoint trigger reaches a safe destination. Compare soldier reset lists to encounter boundaries. Verify the boss checkpoint resets the same boss that controls the gate.
4. Give the developer a Play Mode route check. Collect the hook at the car, swing and aim independently, climb, collect the SMG and enemy pull, break guard, retry after death with unlocks intact, then beat the boss and escape. Record blocked or skipped checks as pending.
5. Report evidence by object and criterion, separating saved wiring, Editor observations and developer playtesting. Include what this audit caught or saved in the report for the session DevLog draft.

```powershell
python -B .agents/skills/validate-level/check_scene.py "AI_Driven_CaveOfGold/Assets/Scenes/Tests and Placeholders.unity"
```

## Don't

- Don't edit or save scenes, switch away from unsaved work, fix findings, or touch Git.
- Don't require object pulling or assume every soldier belongs to a checkpoint.
- Don't infer reachability, timing, correct gameplay or approval from a static scan.
