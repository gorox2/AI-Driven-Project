<!--
  Two sections to add to your project's CLAUDE.md (on a free tool: AGENTS.md).
  "Editor tools" works as it is for any Unity project: change only the [brackets].
  "Levels" is a starting point: fill it in with your own format, check and folders.
-->

## Levels
- A level is [a text file / a Tilemap / a ScriptableObject] in `[folder]` (format: `Docs/Levels/level-format.md`).
  [Name of the loader] builds it when the game starts, so changing a level never changes the scene.
- Level rules are plain C# in `[folder]`: [the layout class], [the check], [the generator, if any].
- Levels are built in [the level editor] (menu `[Your Game]/Level Editor`): it places, checks, tests and saves a
  level, and its Test leaves no files behind.
- Every level must pass [the check]. An Edit Mode test checks every level file.
- A level starts as a spec in `Docs/Levels/[name].md`. When you make one for me, make it from its spec, then run the
  check and say what to try in Play Mode.
- A problem found in a playtest that the check missed becomes a new check, with a test, before the fix.

## Editor tools
- Editor scripts go in `[Assets/Editor/]`, menu items under `[Your Game]/`.
- Every change to scene objects goes through Undo (`Undo.RecordObject`, `Undo.RegisterCreatedObjectUndo`), one undo
  step per click (`Undo.CollapseUndoOperations`).
- Files and assets move through `AssetDatabase` (`RenameAsset`, `MoveAsset`, `CopyAsset`), never `System.IO`, so the
  `.meta` file and every reference to the asset come along.
- Put the work in a public static method with no dialogs, so it can run through `unity command script eval`.
  Dialogs only in the menu item or window around it: an open modal dialog blocks every Unity CLI command.
- A job done once: Unity CLI commands, a scene job in one `unity command batch` (one undo step). A job you'll repeat:
  a menu item. Ctrl+Z doesn't cover files and assets: before a job writes them, tell me, so I can commit first.
