using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using CaveOfGold.Combat;
using CaveOfGold.Hook;
using CaveOfGold.HUD;
using System;
using System.Linq;
using System.Reflection;
using Object = UnityEngine.Object;

var actor = GameObject.Find("Token");
Time.timeScale = 0;
var body = actor.GetComponent<Rigidbody>();
var weapons = actor.GetComponent<PlayerWeapons>();
var hook = actor.GetComponent<HookSwing>();
var hp = actor.GetComponent<TokenHealth>();
var hud = Object.FindFirstObjectByType<GameplayHud>();
var view = Camera.main;
var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
object Read(object owner, string name) => owner.GetType().GetField(name,flags).GetValue(owner);
void Call(object owner,string name,params object[] args) => owner.GetType().GetMethod(name,flags).Invoke(owner,args);
var mouse = InputSystem.AddDevice<Mouse>();
var keyboard = InputSystem.AddDevice<Keyboard>();
void Stage(float x, float y)
{
    var position = new Vector3(x,y,0);
    var delta = position - actor.transform.position;
    Object.FindFirstObjectByType<Unity.Cinemachine.CinemachineCamera>().OnTargetObjectWarped(actor.transform, delta);
    view.transform.position += delta;
    body.position = actor.transform.position = position;
    body.linearVelocity = Vector3.zero;
    Physics.SyncTransforms();
}
void Aim(Vector3 position)
{
    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.LeftCtrl));
    InputSystem.QueueStateEvent(mouse,new MouseState {position=view.WorldToScreenPoint(position)});
    InputSystem.Update();
    Call(weapons,"Update");
}
var anchor = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).First(t=>t.name=="Anchor marker" && t.position.x>250 && t.position.x<260);
hook.EditorHook = true;
weapons.EditorSmg = true;
Call(weapons,"SelectWeapon",true,Time.time);
Call(weapons,"CompleteSwitch");
Stage(257,2.6f);
InputSystem.QueueStateEvent(mouse,new MouseState()); InputSystem.Update();
var cursor = (Vector2)view.WorldToScreenPoint(anchor.position);
InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor}.WithButton(MouseButton.Right));
InputSystem.Update();
Call(hook,"Update");
if (((Transform)Read(hook,"attachedAnchor"))?.position!=anchor.position) throw new Exception("No attachment "+cursor+" "+mouse.rightButton.wasPressedThisFrame+" "+CallGrounded());
bool CallGrounded() => (bool)Read(hook,"movement").GetType().GetMethod("IsGrounded",flags).Invoke(Read(hook,"movement"),null);
InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.LeftCtrl));
InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor+Vector2.right*130}.WithButton(MouseButton.Right).WithButton(MouseButton.Left));
InputSystem.Update();
Call(hook,"FixedUpdate");
Call(weapons,"Update");
Call(weapons,"FireFromPose",body.position,body.position + Vector3.right * .4f);
Call(hud,"LateUpdate");
if (!(bool)Read(hook,"<HasClimbed>k__BackingField") || !(bool)Read(hook,"<HasSwung>k__BackingField") ||
    !(bool)Read(weapons,"isAiming") || (float)Read(weapons,"<LastShotTime>k__BackingField")!=Time.time)
    throw new Exception("Swing, climb and firing");
InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor});
InputSystem.Update();
Call(hook,"Update");
Stage(264,1.6f);

var boss = Object.FindFirstObjectByType<MinigunBoss>();
Call(boss,"TakeHit",280);
Call(hp,"TakeDamage",75);
Aim(boss.transform.position + Vector3.up * 1.6f);
Call(hud,"LateUpdate");
Time.timeScale=0;

return "Swing, climb and shot passed. Staged Warden and HP "+hp.CurrentHealth+" at "+Screen.width+"x"+Screen.height;
