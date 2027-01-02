# T09-C · Kroskow tunnel and fortified bridge

Approved 2026-12-29. Finish the optional service route and Warden encounter with Style K architecture. Keep the [route](kroskow-route.md) and [boss rules](minigun-boss-and-escape.md).

## Kroskow Play Mode acceptance

1. Walk from x=224 through both portals to x=240. See Token throughout the 2.32 m clearance, with brick vault, warm lamps and continuous floor at y=0.6 m. Take the roof instead and reach the same checkpoint.
2. From the boss checkpoint, cross the deck, climb to the y=3.42 m ledge and swing from both anchors. Check the trusses, supports and landing edges from the gameplay camera.
3. Hide behind the 1.42 m cover during fire, then emerge. Blocked shots deal zero damage. Visible tracking resumes at up to 32°/s. The Warden stays at the original position.
4. Die during the fight and retry. Verify full boss health, retained unlocks and locked shutter. Defeat the Warden and cross the exit once.
5. Compare all gameplay colliders with the baseline. Check surface alignment within 1 mm, no added collision, no visible clipping or flicker, and no new Console errors or warnings. Review both areas together for developer approval.

## Limits

Keep the camera side open at the tunnel and the firing plane open at the bridge. The shutter follows the existing gate on defeat and retry. Defer background, global lighting, props, character work, UI, audio and VFX.

## Agent checks · 2026-12-30

1. Walked x=223.8–240 through the tunnel and x=225.7–236.7 on the roof. Both lead to the boss checkpoint. Reviewed entrance and passage from Main Camera.
2. Walked the deck and ledge. Attached, climbed or swung and released at both bridge anchors.
3. Cover blocked sight and damage. Exposed tracking measured 31.99°/s.
4. Staged lethal damage and retry at x=248.6 with full HP, retained pull and locked gate. Defeated the Warden and crossed the exit trigger.
5. Scene diff shows renderer replacements and visual instances only. Checked surface elevations within 1 mm, 12 renderers, zero added colliders and no missing materials. Corrected visible gaps above both arches. Final camera captures and staged gameplay checks produced no new Console errors or warnings. Developer approved both sections visually for this pass.
