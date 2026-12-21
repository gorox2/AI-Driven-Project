<!--
  A section to add to your project's AGENTS.md (on a free tool: AGENTS.md).
  Change only the [brackets]: your folders and your numbers.
-->

## Assets
- The style guide is `Docs/ArtStyle.md`. Anything you make as code (SVG, shaders, textures, sounds) uses only its
  palette's hex codes and its sizes: sprites [N x N] px, [N] pixels per unit.
- You write every prompt for an image, sound or 3D tool, from `Docs/ArtStyle.md`: the subject, then the style block
  and the tech block word for word, and which reference image to attach. Save it under Prompts in ArtStyle.md with
  the style version before I use it. I paste it as it is.
- When I tell you what's wrong with a result, change one thing in the saved prompt and add a line to Prompt notes
  saying what fixed it. Don't write a whole new prompt.
- Every asset in the asset list says how it's made: generate (only what needs detail), code or pack. Before I
  generate anything, tell me how many generations the list needs.
- `ArtSource/` holds the originals from image and sound tools. It is committed and sits outside `Assets`, so Unity
  never imports it. Never edit, move or delete a file there.
- I copy the files I keep from `ArtSource/` into the folders below, under their names from the asset list, and set
  their import settings by hand in the Inspector, one folder at a time. When I ask, check the new files' import
  settings against this table and tell me what differs. Don't change import settings yourself.

  | Folder | Settings |
  |---|---|
  | `Assets/Art/Sprites/` | [Sprite · N PPU · Point or Bilinear · compression] |
  | `Assets/Art/UI/` | [Sprite · borders for 9-slice] |
  | `Assets/Audio/SFX/` | [mono · Decompress On Load · ADPCM or PCM] |
  | `Assets/Audio/Music/` | [Streaming · Vorbis] |
  | `Assets/Models/` | [FBX · 1 unit = 1 m · materials extracted] |

- Scene and prefab changes go through Unity CLI commands, then `scene save`. Never edit `.unity` or `.prefab` files
  as text.
- After you set up assets in a scene, show me a capture of the Game view.
- Every new file in `Assets/Art`, `Assets/Audio` or `Assets/Models` gets a line in `Docs/AssetLog.md`. For a
  generated asset, copy the prompt and its style version from ArtStyle.md. Don't guess the tool, the prompt or the
  licence: write `[?]` and ask me.
- Don't add assets from a site, pack or tool I haven't named, and don't tell me a licence lets me ship unless I've
  shown you its terms.
