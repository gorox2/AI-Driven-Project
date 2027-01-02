using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using CaveOfGold.Hook;
using CaveOfGold.Combat;
using System;
using System.Linq;
using System.Reflection;

if (!EditorApplication.isPlaying || !GameObject.Find("Kroskow Town"))
    throw new Exception("Run in Kroskow Play Mode and exit after the checks.");
var player = GameObject.Find("Token");
var body = player.GetComponent<Rigidbody>();
var hook = player.GetComponent<HookSwing>();
var camera = Camera.main;
var offset = camera.transform.position - player.transform.position;
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var keyboard = InputSystem.AddDevice<Keyboard>();
var mouse = InputSystem.AddDevice<Mouse>();
try
{
    void Stage(float x, float y)
    {
        body.position = new Vector3(x,y,0);
        player.transform.position = body.position;
        body.linearVelocity = Vector3.zero;
        Physics.SyncTransforms();
        camera.transform.position = body.position + offset;
    }
    void Interact(MonoBehaviour pickup)
    {
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
        InputSystem.Update();
        pickup.GetType().GetMethod("Update", flags).Invoke(pickup,null);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        InputSystem.Update();
    }
    var pickup = GameObject.Find("Hook pickup marker");
    var car = pickup.GetComponentInParent<HookPickup>();
    Stage(13.4f,1);
    if(car.enabled) Interact(car);
    if(hook.EditorHook || !pickup.activeInHierarchy) throw new Exception("Premature collection");
    Stage(32,1);
    var reminder = UnityEngine.Object.FindFirstObjectByType<DeadEndHookReminder>();
    typeof(DeadEndHookReminder).GetMethod("OnTriggerEnter",flags).Invoke(reminder,
        new object[]{player.GetComponent<CapsuleCollider>()});
    Stage(13.4f,1);
    Interact(car);
    if(pickup.activeInHierarchy) throw new Exception("Launcher still visible");
    if (!hook.EditorHook) throw new Exception("Hook pickup");
    Stage(163.5f,1.6f);
    Interact(UnityEngine.Object.FindFirstObjectByType<SmgPickup>());
    if (!(bool)typeof(PlayerWeapons).GetProperty("HasSmg",flags | BindingFlags.Public).GetValue(player.GetComponent<PlayerWeapons>())) throw new Exception("SMG pickup");
    var health = player.GetComponent<TokenHealth>();
    foreach(var prefix in new[]{"Street","Boss"})
    {
        var zone = GameObject.Find(prefix+" Checkpoint Trigger").GetComponent<RetryZone>();
        var lantern = GameObject.Find(prefix+" lantern").GetComponent<CaveOfGold.CheckpointLantern>();
        var light = lantern.GetComponentInChildren<Light>();
        if(light.enabled) throw new Exception("Premature light");
        var x = prefix=="Street" ? 143.2f : 248.6f;
        Stage(x,1.62f);
        typeof(TokenHealth).GetField("protectedUntil",flags).SetValue(health,0f);
        typeof(TokenHealth).GetMethod("TakeDamage",flags).Invoke(health,new object[]{30});
        typeof(RetryZone).GetMethod("OnTriggerEnter",flags).Invoke(zone,new object[]{player.GetComponent<CapsuleCollider>()});
        typeof(CaveOfGold.CheckpointLantern).GetMethod("LateUpdate",flags).Invoke(lantern,null);
        if(!light.enabled || health.CurrentHealth!=70) throw new Exception("Activation "+prefix);
        Stage(x+5,1.62f);
        typeof(TokenHealth).GetMethod("TakeDamage",flags).Invoke(health,new object[]{100});
        typeof(TokenHealth).GetField("retryAt",flags).SetValue(health,0f);
        typeof(TokenHealth).GetMethod("Update",flags).Invoke(health,null);
        if(health.CurrentHealth!=100 || !hook.EditorHook || Mathf.Abs(body.position.x-x)>.01f ||
            !light.enabled || pickup.activeInHierarchy) throw new Exception("Retry "+prefix);
    }
    return "Pickup order, empty case, SMG, both lanterns, health and retry passed.";
}
finally
{
    InputSystem.RemoveDevice(mouse);
    InputSystem.RemoveDevice(keyboard);
}
