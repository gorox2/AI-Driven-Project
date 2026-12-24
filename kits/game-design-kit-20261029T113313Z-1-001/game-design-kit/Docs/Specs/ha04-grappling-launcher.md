# Spec — Procedural grappling launcher

HA04-06 · Phase 2.6 brought forward · Approved direction · [Plan](../Plans/ha04-grappling-launcher.md)

## Goal

Make Token's grappling tool recognizable on his left forearm while leaving his right hand free to fire and his watch on his right wrist. Build EQP-01 before generating Token, using [Style K](../ArtStyle.md) and the private CON-001 panel B as visual guidance.

## Acceptance criteria

1. **Fit.** On an adjustable forearm for a 1.80 m Token, measure a provisional 200 × 65 × 40 mm enclosed housing and 290 mm overall length. Set the seated hook 20–30 mm farther toward the elbow than the initial over-hand position. Show both profiles, front, three-quarter and a 108 px/m side preview. Review the silhouette before detailing.
2. **Attachment.** Inspect the forearm mount, rope exit, dock and separate hook rope pivot. Move the fixed opposing claws as one unit, then reseat the hook at the dock. Check relaxed, gripping and extended proxy wrists for interference. Report limitations before fitting the real rig.
3. **Construction.** Compare the sloping, beveled housing, raised plate, three diagonal recesses, two visible fasteners, curved backing and two buckled straps against B. Use the simplified shell only after review if topology, shading or performance warrants it. Exclude the spool, pneumatic cylinder and crossbow.
4. **Finish.** Review satin aged gunmetal with restrained wear, dark brown leather, natural dark brown braid and brushed steel hook and guide. Check UVs, shading and silhouettes at close and gameplay distances. After approval require no positive-area UV overlaps across both models. Bake base color, tangent normals and a metallic/smoothness mask. Reapply the saved maps on the reimported FBXs for comparison.
5. **Interchange.** Export SM_Launcher.fbx and SM_Hook.fbx separately in metres without fixtures. Reimport each in a clean scene. Require valid topology, unchanged object relationships, slots and triangle counts, ≤0.1% per-axis size error, ≤1 mm origin drift and ≤0.1° rotation drift.
6. **Provenance.** Trace each retained source and export to the script, version, date, design reference and terms in [AssetLog](../AssetLog.md). Keep studies and disposable tests out of Git.

## Edge cases

Refit the straps and offsets when Token exists. Check the support hand on the SMG and both facing directions. Preserve the hook silhouette when simplifying.

## Examples

Docked, the hook projects just beyond the wrist. Pulled away, the hook leaves the guide on the forearm and the rope connects to the moving head.

## Out of scope

Token generation, runtime rope (EQP-02), rig presets (AN-08), pickup case, scene and gameplay changes. The approved Unity import includes isolated preview checks. Later acceptance requires Token under actual camera and lighting, launch and retrieval, climbing and firing both guns while swinging.

## Context for the agent

[HookSwing](hook-swing.md) retains attachment ownership. Its current line starts at the player root. RopeExit is a future visual socket. Keep gameplay colliders and aim independent.
