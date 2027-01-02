# T06-B · Weapon fitting and animation

## Goal
Make the Python and MP5 follow Token v08 through combat and traversal in Kroskow. Keep [T06-A](smg-unlock-and-switching.md) in control of gameplay.

## Acceptance criteria
1. Run and aim high, level and low both ways. The left hand cups the right hand on the Python. After pickup select 2 and verify the MP5 support hand follows the fore-end. Check shoulder tilt, upper arms, elbows and both wrists through the sweep. Check the launcher and stock at gameplay distance.
2. Hold aim and switch both ways. Lower the old model, exchange it once at the low point and raise the new one over 0.25 s. Block repeat switches and firing until the clip event. Test held SMG fire and fresh revolver clicks.
3. Fire each gun. The Python kicks more than the MP5. Use the muzzle before recoil and displayed crosshair on the gameplay plane for both hit detection and the frozen trace. Keep range, cooldowns and target filtering. Recoil never redirects the shot.
4. Run left and right with each weapon, first carrying it and then aiming along travel. After the turn, the chest and gaze face 9 o’clock left and 3 o’clock right without diagonal drift. Aim opposite travel to check RunBack. Visual turning takes about 0.12 s. Check immediate shot direction and unchanged movement speed.
5. Attach during a switch. The launcher takes the left arm while right-hand aim, switching, climbing and shooting continue. Detach and verify support returns.
6. Pause and resume during switching. Retry and check selection, pose and firing recovery. The prototype keeps its clip-free fallback.
7. At Opening Cover shoot just above the visible top, then through the front face. The clear line passes within 1 pixel of the cursor at 1080p. The blocked shot stops at the first surface. Repeat close to cover, uphill and downhill with both weapons.
8. Hold Ctrl and move the mouse into a configurable 1 m radius around Token's center on the gameplay plane. Freeze the crosshair at the entry point relative to Token, even when the mouse moves across him. Release Ctrl to hide it. Press Ctrl inside to restore the last visible offset, or use facing at 1 m on first aim. Resume mouse tracking immediately outside. Repeat with both guns and while swinging. Shots travel forward through the displayed crosshair unless blocked. Grappling uses the unrestricted pointer.

## Edge cases and examples
Death cancels pending presentation. A held trigger never fires the newly selected revolver. Hide the stowed Python until the optional holster exists.

## Motion references
Use the [pistol aim grid](https://www.fab.com/listings/0e049af2-e786-40b2-96e3-3cee032c84d3), [single-hand locomotion](https://www.gameassetdeals.com/asset/320270/locomotion-1hand-pistol-animation), [MP5SD running and firing](https://www.fab.com/listings/689362d8-1c89-4d90-b980-ceafd3571630) and [MoCap Online constraints](https://faq.mocaponline.com/en/articles/4127621-basics-of-using-ue4-rifle-pistol-animation-pack-editing-and-constraints-v1-2) as movement references only. Keep local clips and procedural poses.

## Out of scope
Holster, pickup art, new damage, gunfire effects, audio and HUD work.
