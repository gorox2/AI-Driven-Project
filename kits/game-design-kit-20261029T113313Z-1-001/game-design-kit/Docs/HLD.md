# Cave of Gold · One-page HLD

**HA04 target** · Single-player action shooter/platformer for Windows · Unity 6.3 · 3D world, side-on orthographic camera, movement on a plane. See [Backlog](Backlog.md) for current status and [Phase 1 decisions](Phase1Decisions.md) for changes from the playable baseline.

## Target experience and core loop

As Token, a retired treasure hunter, fight through the military to escape Kroskow. Feel resourceful by turning a traversal tool into a combat advantage. Swing over cover, aim independently and fire in midair.

**Traverse → engage → overcome → advance.** From the main menu, start with a revolver on the street. Backtrack to Token's car for the grappling launcher. Climb to the rooftops and fight through buildings. Learn enemy pull to expose shield soldiers, clear the gate and collect the SMG. The optional brick tunnel rejoins the main path. Target 10–25 minutes from Play to escape.

## Controls

Move with A/D and jump with Space. Use E for pickups. Hold Left Ctrl to aim with the mouse. Left-click fires once with the revolver or hold to fire the SMG. Select with 1/2. Hold right-click on a swing anchor, use W/S to climb or descend and release to detach. After unlocking enemy pull, right-click an eligible enemy for one yank. Escape pauses play.

## Combat, victory and retry

- Use cover against semi-automatic rifle fire. Break shield guard before dealing damage. Each weapon has a configurable damage value.
- On the fortified bridge, use cover and swing anchors against The Iron Warden. He resists pulls. Higher health replaces the minimum-opening rule. His armor breaks at low health without interrupting minigun fire. Defeat him and cross the exit to win.
- Each of four lanterns restores full health on first activation. First-aid kits restore 25% or 50% of maximum health. Retry from the latest lantern or the start with full health, earned unlocks and the current segment’s encounters and kits reset.

## Look, sound and interface

[Style K · Smooth Stylized Realism](ArtStyle.md) sets warm windows and brass hooks against cool late-autumn blue hour. Combine modular streets, painted depth and readable character motion. Replace placeholders throughout. Use procedural variations, clear combat effects, action sounds, gameplay music and distinct win and loss cues. Provide a readable HUD, first-use tutorials, pause, settings and [credits](AssetLog.md).

**Outside this semester** — Multiplayer, the military-to-monster transition, motorcycle section and levels beyond Kroskow.
