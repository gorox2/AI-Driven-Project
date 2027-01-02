# Spec — Token production anchor

HA04-07 · REF-01 · P0 · Approved in Session 47 · [Task plan](../Plans/ha04-token-anchor.md)

## Goal

Give the character artist one approved view of Token to keep his silhouette and identity recognizable in the side-on traversal and combat described in [HLD](../HLD.md). Keep both hands and the left forearm clear for later equipment fitting.

## Acceptance criteria

1. Before generation, [ArtStyle](../ArtStyle.md) contains the exact prompt, ID, target filename, ChatGPT Images on Plus, dimensions, both archived filenames and verbatim v1 blocks. Identify this as the first anchor, with no prior anchor to attach.
2. The selected 1024 × 1536 PNG shows Token alone, front-facing in a neutral A-pose with arms about 45° from his sides. Hair, fingertips and boot soles fit inside the frame. Both hands clear the hips, fingers are distinct and feet are apart. Use balanced light, a plain neutral background and no text.
3. Compare with the leftmost figure in CON-016. Token reads as a 50–55-year-old retired treasure hunter with athletic 1.80 m proportions, broad shoulders, muscular forearms and slightly smaller hands than the study. Preserve his serious weathered face, subtle eyebrow scar, swept-back silver-gray hair and short salt-and-pepper beard.
4. Match the open dark brown leather jacket with sleeves pushed to the elbows, beige shirt, charcoal cargo trousers, utility belt, compact pouches, dark boots, bare hands and watch on Token’s right wrist. Use CON-017 for Style K surface treatment, proportions and mood. Exclude scarf, rain, wet surfaces, weapons, holster, launcher, rope and hook.
5. The developer selects one passing image from at most four candidates. The untouched approved original matches the source SHA-256 and [AssetLog](../AssetLog.md) traces it to the saved prompt, references, rights review and REF-01 target.

## Edge cases

- The front view and neutral lighting govern this reference even though the shared style block describes side-on gameplay at blue hour.
- If a candidate fails, keep the prior prompt and record the issue. Get approval before changing one element and retrying. Stop after four candidates even if none passes.

## Examples

- In the front view, the watch appears on the viewer’s left. A watch on the viewer’s right would occupy the future launcher arm and fails criterion 4.

## Out of scope

REF-02 refinements, Meshy, rigging, equipment fitting and Unity changes. The shoulder holster remains part of the final design. Verify actual height and gameplay readability during model integration.
