# Spec — Blender production setup

**HA04-04 · Task 2.1 · Approved for local validation.** [Plan](../Plans/ha04-production-setup.md)

## Goal

Prove that the existing Blender 5.2 installation can build, inspect and exchange static equipment before the launcher trial. Follow the [production handbook](../AssetProduction.md) and [style guide](../ArtStyle.md).

## Acceptance criteria

1. **AC-01** — Launch the developer's installation in background mode with factory settings. Record Blender and Python versions. Keep installation paths outside source control.
2. **AC-02** — Generate a disposable beveled housing, blind recess, curved cylinder, two contrasting materials, grip pivot, attachment marker and 1 m reference cube. Check for invalid geometry, open edges, loose vertices and negative scale.
3. **AC-03** — Export selected objects to FBX and import into a fresh scene. Compare dimensions on each axis within 0.1%, origins within 1 mm, axis orientation, attachment hierarchy, triangle counts and material slots. Verify the cube and check missing references.
4. **AC-04** — Supply front, side, three-quarter, material, wireframe and reimport views. Inspect silhouette, recess, shading and orientation before presenting the comparison for developer review.
5. **AC-05** — Document commands, results, source protection and limitations. Keep outputs outside the checkout. Verify the complete diff, untouched URP edit and empty index. Include a [session draft](../DevLog.md).

## Edge cases and examples

A 1.002 m result for the cube fails. A missing marker fails even if the model looks correct. Reject an existing output directory and interactive execution before clearing any scene.

## Out of scope

Production assets, launcher construction, Token, generation credits, package installation and Unity import or gameplay changes. Blender round trips cannot certify Unity axes, materials or rigging.
