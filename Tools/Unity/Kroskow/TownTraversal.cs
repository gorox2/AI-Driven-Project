using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Reflection;
using CaveOfGold.Combat;
using CaveOfGold.Movement;

if (!EditorApplication.isPlaying || !GameObject.Find("Kroskow Town"))
    throw new Exception("Use a fresh Kroskow Play Mode session and exit after the checks.");

var token = GameObject.Find("Token");
var body = token.GetComponent<Rigidbody>();
var health = token.GetComponent<TokenHealth>();
var movement = token.GetComponent<PlayerMovement>();
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var step = typeof(PlayerMovement).GetMethod("FixedUpdate", flags);
var grounded = typeof(PlayerMovement).GetMethod("IsGrounded", flags);
var input = typeof(PlayerMovement).GetField("horizontalInput", flags);
var checkpoint = typeof(TokenHealth).GetField("checkpoint", flags);
var mode = Physics.simulationMode;
var traversed = 0;
try
{
    Physics.simulationMode = SimulationMode.Script;
    void Place(float x, float y)
    {
        body.position = new Vector3(x,y,0);
        body.linearVelocity = Vector3.zero;
        Physics.SyncTransforms();
        if (!(bool)grounded.Invoke(movement,null)) throw new Exception("Ground at "+body.position);
    }
    void Walk(float x, float y, float end)
    {
        Place(x,y);
        input.SetValue(movement,1);
        for (int i = 0; i < 240 && body.position.x < end; i++)
        {
            step.Invoke(movement,null);
            Physics.Simulate(Time.fixedDeltaTime);
            if (Mathf.Abs(body.position.y-y) > .05f) throw new Exception("Elevation at "+body.position);
        }
        if (body.position.x < end) throw new Exception("Blocked at "+body.position);
        traversed++;
    }
    Walk(0,1,3);
    Walk(34.85f,4.7f,46.4f);
    Walk(55.3f,4.7f,65.3f);
    Walk(74.5f,4.7f,80.2f);
    Walk(105.9f,5.3f,116.9f);
    Walk(126.2f,5.3f,131.7f);
    Walk(183.7f,4.85f,194.7f);
    Walk(205.2f,4.55f,210);
    Walk(225.7f,4.48f,236.7f);
    Walk(140.4f,1.6f,144.5f);
    if (((RetryZone)checkpoint.GetValue(health))?.name != "Street Checkpoint Trigger")
        throw new Exception("Street checkpoint");
    Walk(240,1.6f,249.5f);
    if (((RetryZone)checkpoint.GetValue(health))?.name != "Boss Checkpoint Trigger")
        throw new Exception("Boss checkpoint");
    int before = health.CurrentHealth;
    Place(46.2f,4.7f);
    for (int i = 0; i < 120 && health.CurrentHealth == before; i++)
    {
        step.Invoke(movement,null);
        Physics.Simulate(Time.fixedDeltaTime);
    }
    if (health.CurrentHealth >= before || body.position.x >= 47.15f)
        throw new Exception("Missed swing recovery at "+body.position);
    return traversed+" walks, both checkpoint triggers and missed swing recovery passed.";
}
finally
{
    input.SetValue(movement,0);
    Physics.simulationMode = mode;
}
