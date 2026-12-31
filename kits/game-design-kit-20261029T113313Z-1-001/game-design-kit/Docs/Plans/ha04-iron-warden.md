# T08-D1 · [Iron Warden](../Specs/ha04-iron-warden.md)

Branch ha04/t08-d1-iron-warden from assignment-04 at d82e87c. Depends on T08-A and T08-B/C.

1. Blender stage approved. Checks 1–3 use the v03 RifleFit03 copy, Tools/Blender/build_iron_warden.py and ArtSource/Characters/IronWarden/Blender/v03 (v01 and v02 preserved). Reopen and check the brace, grip references, spin axis and 32 mount combinations. Developer approved both v03 configurations.
2. Check 4 passed in an isolated Unity preview. On 2026-12-29 the developer approved Intact and Armor removed. PF_IronWardenVisual reuses the valid soldier Humanoid with 16 equipment meshes and six new URP materials. Edit Mode XML passed 26/26. No new Console errors or warnings. Gameplay integration remains separate.

## T08-D2 · Warden animation
Branch ha04/t08-d2-warden-animation from assignment-04 at 47efd51.
1. Developer approved Blender v02. Use animate_iron_warden.py on a v03 copy. Check five Actions and compare both armor states. Use preview_warden_death.py on the v02 Actions to produce a separate disposable attachment preview.
2. Five FBXs archived. Standalone Unity clips checked in both armor states. Edit Mode XML passed 26/26. Developer accepted the Unity previews with the foot correction deferred. Keep the current imports. Developer approved the isolated [180° replay](../../../../../Tools/Unity/WardenTracking/README.md) in both armor states. Repeat with gameplay sight and attack logic at integration.

## T08-E2 · Approved gameplay integration

Branch ha04/t08-e2-iron-warden-gameplay from assignment-04 at a7ae633. Depends on T07-C, T08-D2 and T08-E1.
1. Checks 1–2. Bind PF_IronWardenVisual and five clips inside PF_IronWarden. Test bindings in Edit Mode. Verify both scenes, attack timing, capped live tracking, muzzle and cover in Play Mode.
2. Checks 3–5. Connect WardenVisual to the existing threshold, defeat and retry. Test event and cancellation in Edit Mode. Check attachments, release frames, checkpoint and exit in both scenes.
3. Check 6. Reuse the stepping solve for faster lowered turns. Check idle, recovery, acquisition, first fire and reverse crossings in both scenes.
Developer approved the revised lowered turn and requested finalization. Both scenes passed controlled turns and first-shot damage checks. Local review passed 5 of 6 criteria. The developer deferred the backward tracer at close range under check 2. The developer deferred the elbow clipping correction.

[T11-B](ha04-visual-effects.md) corrected the deferred tracer and checked both directions in both scenes. Developer review of the effects is pending.
