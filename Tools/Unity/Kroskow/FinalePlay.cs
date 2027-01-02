using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Reflection;
using CaveOfGold.Combat;
using CaveOfGold.Movement;
using CaveOfGold.Hook;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

if (!EditorApplication.isPlaying || !GameObject.Find("Kroskow Tunnel and Bridge"))
    throw new Exception("Use fresh Kroskow Play Mode.");
var player = GameObject.Find("Token");
var body = player.GetComponent<Rigidbody>();
var movement = player.GetComponent<PlayerMovement>();
var hook = player.GetComponent<HookSwing>();
var health = player.GetComponent<TokenHealth>();
var capsule = player.GetComponent<CapsuleCollider>();
var boss = UnityEngine.Object.FindFirstObjectByType<MinigunBoss>();
var gate = GameObject.Find("Minigun-locked escape gate");
var escape = UnityEngine.Object.FindFirstObjectByType<EscapeExit>();
var checkpoint = GameObject.Find("Boss Checkpoint Trigger").GetComponent<RetryZone>();
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var mode = Physics.simulationMode;
var keyboard = InputSystem.AddDevice<Keyboard>();
var mouse = InputSystem.AddDevice<Mouse>();
var camera = Camera.main;
var offset = camera.transform.position-body.position;
var log = new System.Collections.Generic.List<string>();
object Call(object obj,string method,params object[] args) =>
    obj.GetType().GetMethod(method,flags).Invoke(obj,args);
object Field(object obj,string name) => obj.GetType().GetField(name,flags).GetValue(obj);
void Place(float x,float y)
{
    body.position = new Vector3(x,y,0);
    body.linearVelocity = Vector3.zero;
    Physics.SyncTransforms();
    camera.transform.position = body.position+offset;
}
void Walk(float start,float height,float end)
{
    Place(start,height);
    if (!(bool)Call(movement,"IsGrounded")) throw new Exception("Ground "+body.position);
    movement.GetType().GetField("horizontalInput",flags).SetValue(movement,1);
    for (int i=0; i<480 && body.position.x<end; i++)
    {
        Call(movement,"FixedUpdate");
        Physics.Simulate(Time.fixedDeltaTime);
        if (Mathf.Abs(body.position.y-height)>.05f) throw new Exception("Elevation "+body.position);
    }
    if (body.position.x<end) throw new Exception("Walk "+body.position);
    log.Add("Walk "+start+" to "+end);
}
try
{
    Physics.simulationMode = SimulationMode.Script;
    hook.EditorEnemyPull = true;
    Walk(223.8f,1.6f,240f);
    Walk(225.7f,4.48f,236.7f);
    Walk(240,1.6f,249.5f);
    if ((RetryZone)Field(health,"checkpoint")!=checkpoint) throw new Exception("Checkpoint");
    Walk(249.5f,1.6f,263.8f);
    Walk(260.2f,4.42f,262.4f);
    foreach (var anchor in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
        .Where(t=>t.name=="Anchor marker" && t.position.x>250).OrderBy(t=>t.position.x))
    {
        bool climb = anchor.position.x<260;
        Place(climb ? 257 : 266.2f,2.6f);
        var cursor = (Vector2)camera.WorldToScreenPoint(anchor.position);
        InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor}.WithButton(MouseButton.Right));
        InputSystem.Update();
        Call(hook,"Update");
        if ((Field(hook,"attachedAnchor") as Transform)?.position != anchor.position)
            throw new Exception("Attach "+anchor.position+" "+cursor);
        if (climb)
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));
            InputSystem.Update();
        }
        var start = body.position;
        for (int i=0;i<25;i++)
        {
            Call(hook,"FixedUpdate");
            Physics.Simulate(Time.fixedDeltaTime);
        }
        if (climb ? body.position.y<start.y+.3f : Mathf.Abs(body.position.x-start.x)<.1f)
            throw new Exception("Rope motion "+body.position);
        log.Add((climb?"Climb ":"Swing ")+start+" to "+body.position);
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());
        InputSystem.QueueStateEvent(mouse,new MouseState {position=cursor});
        InputSystem.Update();
        Call(hook,"Update");
        Call(hook,"FixedUpdate");
        if (Field(hook,"attachedAnchor")!=null) throw new Exception("Release");
    }
    Place(263.9f,1.6f);
    if ((bool)Call(boss,"ObservePlayer")) throw new Exception("Cover sightline");
    Place(266.3f,1.6f);
    if (!(bool)Call(boss,"ObservePlayer")) throw new Exception("Open sightline");
    Call(boss,"Tick",0f,.02f);
    Call(boss,"Tick",1.6f,.02f);
    if (!boss.IsFiring || !gate.activeSelf) throw new Exception("Fire or gate");
    int hp = health.CurrentHealth;
    Place(263.9f,1.6f);
    Call(boss,"Tick",2.1f,.02f);
    if (health.CurrentHealth!=hp) throw new Exception("Cover damage");
    var previous = boss.AimDirection;
    Place(266.3f,3.6f);
    Call(boss,"Tick",2.12f,.02f);
    float turn = Vector3.Angle(previous,boss.AimDirection);
    if (turn<.6f || turn>.66f) throw new Exception("Tracking "+turn);
    log.Add("Cover and tracking "+turn/.02f+" deg/s");
    var target = boss.GetComponent<ShotTarget>();
    Call(target,"ReceiveHit",10);
    Call(health,"TakeDamage",health.MaxHealth);
    if (health.CurrentHealth!=0) throw new Exception("Death");
    health.GetType().GetField("retryAt",flags).SetValue(health,0f);
    Call(health,"Update");
    if (health.CurrentHealth!=health.MaxHealth || boss.CurrentHealth!=boss.MaxHealth ||
        !hook.EditorEnemyPull || !gate.activeSelf || Mathf.Abs(body.position.x-248.6f)>.1f)
        throw new Exception("Retry "+body.position);
    log.Add("Retry "+body.position);
    Call(target,"ReceiveHit",boss.MaxHealth);
    Call(escape,"Update");
    if (gate.activeSelf || boss.AttackPhase!=MinigunBoss.Phase.Defeated) throw new Exception("Unlock");
    Walk(275f,1.6f,282.1f);
    if (!(bool)Field(escape,"escaped")) throw new Exception("Escape");
    log.Add("Escape confirmed");
    return string.Join("\n",log);
}
finally
{
    Physics.simulationMode = mode;
    InputSystem.RemoveDevice(keyboard);
    InputSystem.RemoveDevice(mouse);
}
