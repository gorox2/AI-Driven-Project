# Token v08 cleanup and Kroskow integration

HA04-09 · Approved v08 revision · [Spec](../Specs/ha04-token-cleanup.md)

One PR from `art/ha04-token-cleanup` to `assignment-04` at `fc5a789`. Use the approved v08 character from the developer’s modeling, rigging and UV work. Retain the original GLB and the Blender review tools. See [AssetLog](../AssetLog.md) for the production files.

| Step | Files and dependencies | Checks |
|---|---|---|
| 1 | Compare the original in `ArtSource/Characters/Token/` with the recorded hash. Review `Tools/Blender/` and the v08 export under `Assets/Art/Characters/Token/`. | 1–2. Match the hash, Humanoid scale, approved silhouette, hair separation and skin deformation. |
| 2 | Use the Quaternius source in `ArtSource/Characters/Shared/` and eight native clips in the Shared and Token animation folders. Configure AC_Token and the handling mask on PF_Token in `Assets/Scenes/Kroskow.unity`. | 3–4. Check movement in both directions, aim and fire with the actual camera. |
| 3 | Use `Assets/_Game/Scripts/Movement/TokenAnimation.cs` with PlayerWeapons and HookSwing state. Sample the visual endpoints after posing. | 5–6. Swing, climb, aim, release and retry. Confirm the anchor and gameplay origins remain independent of the visual rig. |

## Verification and handoff

Compile in Unity 6000.3.28f1. Run the registered Edit Mode scene wiring tests and inspect the Console. Run the manual Kroskow checks separately. Record the evidence and developer verification in DevLog. Review the complete diff before publication. The developer merges the PR before [grapple integration](ha04-token-grapple.md).
