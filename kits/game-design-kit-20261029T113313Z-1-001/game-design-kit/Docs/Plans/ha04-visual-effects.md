# T11-B · Visual effects

Developer approved the implementation plan on 2026-12-31. Branch `ha04/t11-b-visual-effects` from `assignment-04` at e4520ba. [Spec and numbered checks](../Specs/ha04-visual-effects.md).

1. **FX-01–04, FX-07** — Reuse the player and enemy lines, resolved hits, health and armor events. Add shared procedural particle presets, muzzle light and transient feedback under Scripts/Combat. Check 1–5 in both gameplay scenes, including the deferred Warden check 2.
2. **FX-05–06** — After combat integration, reuse HookSwing, HookPullTarget, pickup markers, shield and lantern states. Check 6–8 on the route and in the regression bays.
3. **Verification** — Run Edit Mode tests for shot, cover, health and reset regressions. Exercise checks 1–8 in Play Mode, compare 1080p timing and inspect Console. Record results and asset provenance, then present one gameplay review. Developer acceptance and publication approvals are separate.

## Checks · 2026-12-31

- 1–2. Python 2/2, MP5 3 and 6 of 6, rifle every sampled shot, minigun 5 of 5. Two flash particles per shot. The test wall at X 2.5 stopped all player shots. Shield HP stayed at 100. Checked dust, metal sparks and character hits. Wood and glass presets lack a dedicated route fixture.
- 3–4. Rifle canceled before lock and hit cover at X 78.30 after lock. Warden warning and shot stopped at X 130.80. Both blocked shots cost 0 HP. The 16 close-range samples all cost 10 HP. The contact segment never reversed. The bridge warning needed a higher transparent sorting order.
- 5. At 300 HP, 21 sparks appeared once during firing. Death cleared the line and added seven sparks. Existing audio fired with the events. The same metal impact played at pitches 1.028, 1.016 and 0.992.
- 6–7. Simulated E collected the launcher and MP5. Simultaneous movement, aim, fire and swing held the attachment. Guard exposure lasted 2 s. Both lanterns pulsed for 0.6 s. Pause froze the warning. Defeat, retry and victory cleared transient effects. Retry restored 100 HP and retained both pickups.
- Final Unity compile succeeded. Edit Mode XML reports 27/27 passed. Final Console reported 0 errors and 0 warnings. At 1920 × 1080, 16 opening frames averaged 12.08 ms CPU and 2.51 ms GPU before integration, 12.77 and 2.52 ms after on RTX 3050 Laptop. These short samples cover the opening only.
- 8. Ten Kroskow anchor markers had smoothness between 0.6951 and 0.7421. Two Swing Anchors had red values 0.950 and 0.944, with smoothness 0.7356 and 0.7275. Existing T11-A metal impact pitch varied within the approved bounds.
- The Kroskow tutorial unlocked enemy pull and emitted one gold pulse even on repeat entry. A clear shield target showed its rim at 4 m. A wall or 12 m separation removed it. Pending developer review of live readability, audio timing, marker eligibility, death animation and full route performance.

### Developer revision · interaction feedback

Replaced rings with a fading gold star on the launcher, two levels of anchor emission and the existing ICO_Hook symbol on eligible enemies. Hid the floating pull and stagger labels. Both scenes use the fitted MP5 with the original interaction point. Kroskow uses the passage wall. The regression bay uses a collision-free backing panel.

Checked 160 frames of glint opacity, spanning 0–1. Anchor emission was 0 at rest, 0.28 when eligible and 1.5 when selected. Confirmed a blocked target had no icon and stagger retained its gameplay state without text. The MP5 prompt appeared at 1.49 m and cleared at 1.51 m. Simulated E collected both items and removed their visuals. Final Edit Mode XML showed 27/27 passed. Developer visual acceptance pending.

### Developer revision · per-shot tracers and anchor glow

All four weapons now trace every shot. Only the muzzle lights retain the previous automatic intervals. In each scene, 8/8 MP5 shots and 9/9 Warden burst shots displayed a streak. All 16 close-range shots traced forward and dealt 10 HP. Cover stopped the minigun at X 268.40 with 100 HP remaining. The anchor uses the shared soft mask with 0.28 opacity when eligible and 0.60 when selected. Checked both states under the gameplay camera. Edit Mode passed 27/27. An audio-thread warning appeared during the earlier reload. The final Console showed zero errors and warnings.
