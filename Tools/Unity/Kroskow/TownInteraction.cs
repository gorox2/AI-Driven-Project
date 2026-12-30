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
    Stage(32,1);
    var reminder = UnityEngine.Object.FindFirstObjectByType<DeadEndHookReminder>();
    typeof(DeadEndHookReminder).GetMethod("OnTriggerEnter",flags).Invoke(reminder,
        new object[]{player.GetComponent<CapsuleCollider>()});
    Stage(13.4f,1);
    Interact(GameObject.Find("Hook pickup marker").GetComponentInParent<HookPickup>());
    if (!hook.EditorHook) throw new Exception("Hook pickup");
    Stage(163.5f,1.6f);
    Interact(UnityEngine.Object.FindFirstObjectByType<SmgPickup>());
    if (!(bool)typeof(PlayerWeapons).GetProperty("HasSmg",flags | BindingFlags.Public).GetValue(player.GetComponent<PlayerWeapons>())) throw new Exception("SMG pickup");
    var anchors = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
        .Where(t => t.name == "Anchor marker").OrderBy(t => t.position.x).ToArray();
    var launch = new[] {
        new Vector2(31,3), new Vector2(46,5.7f), new Vector2(65,5.7f),
        new Vector2(102,3.6f), new Vector2(116.5f,6.3f), new Vector2(181,2.6f),
        new Vector2(194.5f,5.85f), new Vector2(222.5f,2.6f), new Vector2(257,2.6f),
        new Vector2(266.2f,2.6f)
    };
    var update = typeof(HookSwing).GetMethod("Update",flags);
    var target = typeof(HookSwing).GetField("attachedAnchor",flags);
    foreach (var anchor in anchors)
    {
        var point = launch[Array.IndexOf(anchors,anchor)];
        Stage(point.x,point.y);
        var cursor = (Vector2)camera.WorldToScreenPoint(anchor.position);
        InputSystem.QueueStateEvent(mouse,new MouseState { position = cursor }.WithButton(MouseButton.Right));
        InputSystem.Update();
        update.Invoke(hook,null);
        if ((target.GetValue(hook) as Transform)?.position != anchor.position)
            throw new Exception("Attachment at "+anchor.position);
        InputSystem.QueueStateEvent(mouse,new MouseState { position = cursor });
        InputSystem.Update();
        update.Invoke(hook,null);
        if (target.GetValue(hook) != null) throw new Exception("Release at "+anchor.position);
    }
    return "Hook and SMG interactions, "+anchors.Length+" attachments and releases passed.";
}
finally
{
    InputSystem.RemoveDevice(mouse);
    InputSystem.RemoveDevice(keyboard);
}
