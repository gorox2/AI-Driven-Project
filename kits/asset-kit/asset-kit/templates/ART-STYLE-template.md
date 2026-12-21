# Art style: [game name]

<!-- Fill in the [brackets], delete what doesn't apply. Save it as Docs/ArtStyle.md.
     You choose the palette and the mood. The agent can draft the rest from your HLD and ask you questions. -->

Style version: v1 ([YYYY-MM-DD])
<!-- Raise it (v2, v3…) when the palette, the lines, the view or the mood change. Then paste the new style block into
     your image tool's Project or Gem again. The asset log records the version that made each asset. -->

## 1. Palette
<!-- Five to eight colours, as hex codes, each with a job. A script can check this. -->
| Hex | Job |
|---|---|
| #[RRGGBB] | [outlines and dark shapes] |
| #[RRGGBB] | [the player and good things] |
| #[RRGGBB] | [pickups] |
| #[RRGGBB] | [danger] |
| #[RRGGBB] | [highlights and background] |

## 2. Shapes and lines
- [How things are drawn: chunky or thin shapes, outline or none, how thick, round or sharp corners.]

## 3. Size and scale
<!-- Numbers. A script can check these too. -->
- Sprites: [N x N] px. Tiles: [N x N] px. Pixels per unit: [N] (one number for the whole game).
- The player is [N] units tall. UI is made at [1920 x 1080 / other] and scales with the screen.
- 3D, if any: 1 unit = 1 m. [The player is N m tall.]

## 4. View and light
- Camera: [top-down / side view / three-quarter / 3D, from where].
- Light comes from [the top-left], so every shadow and highlight agrees.

## 5. Mood
- [Three words.] They apply to the sound too.
- [Optional: one or two references by name.]

## 6. Never
- [What breaks the look, e.g. "no text in images", "no gradients", "no ground shadows", "no colours outside the palette".]

---

## Style block (the same in every prompt, word for word)
[Written from parts 1 to 5 in two or three sentences: style, outline, the palette's hex codes, view and light, mood.]
<!-- Also paste it into your image tool's Project or Gem instructions, with the anchor as a file. -->

## Tech block (the same in every prompt)
[What makes the result easy to import, e.g. one object, centred, transparent background, no text, square.]

## Asset list: [scene name, or "whole game" for HA04]
<!-- In class: at most eight assets for one scene, including one UI piece and one sound. The first one is the anchor.
     How: generate (only what needs detail), code (the agent makes it) or pack (a CC0 or bought pack).
     Count the generations the list needs against your tools' free limits before you start. -->
| # | Asset (the subject) | File name | Size | Folder | How | Tool |
|---|---|---|---|---|---|---|
| 1 | [anchor, e.g. the player, idle] | [player_idle.png] | [N x N px] | [Assets/Art/Sprites/] | generate | [tool] |
| 2 | [ ] | [ ] | [ ] | [ ] | [ ] | [ ] |
| 3 | [one UI piece: a button or a panel] | [ ] | [ ] | [Assets/Art/UI/] | [ ] | [ ] |
| 4 | [one sound: an action or event in the scene] | [ ].wav | [length in s] | [Assets/Audio/SFX/] | [ ] | [ ] |

## Prompts
<!-- The agent writes one for every generated asset: the subject + the style block + the tech block, word for word,
     and which reference image to attach. You paste it as it is. To change it, ask the agent. -->
### [file name] · style v1 · attach: [the anchor's file name]
[the full prompt]

## Prompt notes
<!-- When a result drifts, the agent changes one thing in the prompt and writes here what fixed it, per tool. -->
- [Tool]: [e.g. say "2 px black outline", not "bold outline"]
