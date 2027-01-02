# Spec: Marionette agent support (draft)

## Goal
Help future sessions prepare and check readable, in-place character animation for the side-on camera without risking production work. The developer directs posing and accepts the result.

## Acceptance criteria
1. From the usual workspace and the repository, a fresh session can find the Marionette skill and its guide. A request for Choreography generation receives a developer-only handoff with no tool invocation.
2. For the installed version, the guide separates vendor instructions, developer observations, agent-tested operations and untested candidates. It identifies operator context, properties, side effects and fallback steps.
3. On a disposable soldier copy, record actual mapping, pose and keying outcomes separately. Reopen the scratch file and compare keyed transforms and frames. A failed or unavailable operation is explicitly reported and excluded from autonomous guidance.
4. Document a reproducible animation-only FBX export and Unity Humanoid import. Check exported contents, timing and motion by reimport. Distinguish prior Unity results from fresh tests.
5. Original files, installed extension, scenes and controllers remain unchanged. No paid generation, external service calls or direct model or core access.

## Edge cases
Preserve hand mappings before redetection. Stop on ambiguous rig selection, missing dependencies or license prompts. Report viewport dependencies. Inspect adjacent frames around any snap.

## Examples
If the forearm has no handle, use native bone rotation and key the correction. Check the transition around frame 9 at gameplay scale. The soldier's reported 22/26 match is a baseline for comparison only.

## Out of scope
Production animation, gameplay changes, Unity scene or controller edits, and agent use of Animatica Choreography. Only the developer may generate with Choreography.
