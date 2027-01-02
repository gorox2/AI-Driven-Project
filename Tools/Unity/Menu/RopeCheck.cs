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

var body = actor.GetComponent<Rigidbody>();
var weapons = actor.GetComponent<PlayerWeapons>();
var hook = actor.GetComponent<HookSwing>();

var hud = Object.FindFirstObjectByType<GameplayHud>();
var view = Camera.main;
var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
object Read(object owner, string name) => owner.GetType().GetField(name,flags).GetValue(owner);
void Call(object owner,string name,params object[] args) => owner.GetType().GetMethod(name,flags).Invoke(owner,args);
var mouse = InputSystem.AddDevice<Mouse>();
var keyboard = InputSystem.AddDevice<Keyboard>();
_ = mouse.rightButton.wasPressedThisFrame;
_ = mouse.leftButton.wasPressedThisFrame;
_ = keyboard.escapeKey.wasPressedThisFrame;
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
bool scheduled = false;
try
{
    // Stage the rope and shot directly so this check also works when the Game view lacks focus.
    var anchor = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).First(t=>t.name=="Anchor marker" && t.position.x>250 && t.position.x<260);
    hook.EditorHook = true;
    weapons.EditorSmg = true;
    Call(weapons,"SelectWeapon",true,Time.time);
    Call(weapons,"CompleteSwitch");
    Stage(257,2.6f);
    var cursor = (Vector2)view.WorldToScreenPoint(anchor.position);
    void Set(object owner, string field, object value) => owner.GetType().GetField(field,flags).SetValue(owner,value);
    Set(hook,"attachedAnchor",anchor);
    var length = Vector3.Distance(body.position, anchor.position);
    Set(hook,"ropeLength",length);
    Set(hook,"initialRopeLength",length);
    Set(hook,"<HasSwung>k__BackingField",true);
    Call(Read(hook,"movement"),"BeginSwing");
    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.LeftCtrl));
    InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor+Vector2.right*130}.WithButton(MouseButton.Right).WithButton(MouseButton.Left));
    InputSystem.Update();
    Call(hook,"FixedUpdate");
    Call(weapons,"Update");
    Set(weapons,"shotRequested",true);
    Call(weapons,"FireFromPose",body.position,body.position + Vector3.right * .4f);
    Call(hud,"LateUpdate");
    if (!(bool)Read(hook,"<HasClimbed>k__BackingField") || !(bool)Read(hook,"<HasSwung>k__BackingField") ||
        !(bool)Read(weapons,"isAiming") || (float)Read(weapons,"<LastShotTime>k__BackingField")!=Time.time)
        throw new Exception("Swing, climb and firing");
    var menu = Object.FindFirstObjectByType<CaveOfGold.Menu.GameMenu>();
    var attached = Read(hook,"attachedAnchor");
    var lastShot = Read(weapons,"<LastShotTime>k__BackingField");
    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Space,Key.LeftCtrl));
    InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor}.WithButton(MouseButton.Right).WithButton(MouseButton.Left));
    InputSystem.Update();
    Call(menu,"Show",Enum.Parse(menu.GetType().GetNestedType("ScreenId",BindingFlags.NonPublic),"Pause"));
    Call(hook,"Update");
    Call(weapons,"Update");
    if (Time.timeScale!=0 || Read(hook,"attachedAnchor")!=attached || !lastShot.Equals(Read(weapons,"<LastShotTime>k__BackingField"))) throw new Exception("Paused weapon or rope");
    // Keep the original grapple held, release the menu click and resume with aim held.
    InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor+Vector2.right*130}.WithButton(MouseButton.Right));
    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.LeftCtrl));
    InputSystem.Update();
    GameObject.Find("Resume").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
    var start = Time.frameCount;
    var before = body.position;
    int samples = 0;
    SessionState.SetString("T10Rope", "Running");
    void Hold()
    {
        if (InputState.currentUpdateType != InputUpdateType.Dynamic) return;
        InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor+Vector2.right*130}.WithButton(MouseButton.Right));
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.LeftCtrl));
    }
    int heldFrames = 0;
    void CheckHold()
    {
        if (InputState.currentUpdateType == InputUpdateType.Dynamic && mouse.rightButton.isPressed)
            heldFrames++;
    }
    void Check()
    {
        if (Time.frameCount < start+2) return;
        string result;
        try
        {
            if (Read(hook,"attachedAnchor")!=attached ||
                CaveOfGold.Menu.GameMenu.InputBlocked || !(bool)Read(weapons,"isAiming") ||
                !lastShot.Equals(Read(weapons,"<LastShotTime>k__BackingField")))
                throw new Exception($"Resume failed on frame +{Time.frameCount-start}");
            samples++;
            if (samples < 4 || Time.frameCount < start+8) return;
            if (body.position == before || heldFrames < 4) throw new Exception($"Movement {body.position-before}, right held for {heldFrames} frames");
            result = $"Passed {samples} samples, right held for {heldFrames} dynamic updates through frame +{Time.frameCount-start}. Attachment and aim retained, moved {Vector3.Distance(before,body.position):F3} m, no extra shot.";
        }
        catch (Exception error) { result = error.Message; }
        InputSystem.onBeforeUpdate -= Hold;
        InputSystem.onAfterUpdate -= CheckHold;
        EditorApplication.update -= Check;
        InputSystem.RemoveDevice(mouse);
        InputSystem.RemoveDevice(keyboard);
        SessionState.SetString("T10Rope", result);
    }
    InputSystem.onBeforeUpdate += Hold;
    InputSystem.onAfterUpdate += CheckHold;
    EditorApplication.update += Check;
    scheduled = true;
    return "Checking live frames";
}
finally
{
    if (!scheduled)
    {
        InputSystem.RemoveDevice(mouse);
        InputSystem.RemoveDevice(keyboard);
    }
}
