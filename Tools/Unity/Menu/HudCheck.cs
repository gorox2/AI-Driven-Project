using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEditor;
using CaveOfGold.Combat;
using CaveOfGold.Hook;
using CaveOfGold.Movement;
using CaveOfGold.HUD;
using System;
using System.Reflection;
using System.Linq;
using Object = UnityEngine.Object;
if (!EditorApplication.isPlaying) throw new Exception("Kroskow Play Mode required.");
var hud = Object.FindFirstObjectByType<GameplayHud>();
var player = GameObject.Find("Token");
var body = player.GetComponent<Rigidbody>();
var hp = player.GetComponent<TokenHealth>();
var weapons = player.GetComponent<PlayerWeapons>();
var hook = player.GetComponent<HookSwing>();
var movement = player.GetComponent<PlayerMovement>();
var view = Camera.main;
var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
object Read(object owner, string name) => owner.GetType().GetField(name,flags).GetValue(owner);
void Set(object owner, string name, object value) => owner.GetType().GetField(name,flags).SetValue(owner,value);
object Call(object owner, string name, params object[] args) => owner.GetType().GetMethod(name,flags).Invoke(owner,args);
void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
void Draw() { Call(hud,"LateUpdate"); Canvas.ForceUpdateCanvases(); }
string Prompt() => ((TMPro.TMP_Text)Read(hud,"instruction")).text;
void Stage(float x, float y)
{
    var position = new Vector3(x,y,0);
    view.transform.position += position - body.position;
    body.position = player.transform.position = position;
    body.linearVelocity = Vector3.zero;
    Physics.SyncTransforms();
}
var keyboard = InputSystem.AddDevice<Keyboard>();
var mouse = InputSystem.AddDevice<Mouse>();
void Input(Vector2 point, bool fire, params Key[] keys)
{
    InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    var state = new MouseState { position = point };
    InputSystem.QueueStateEvent(mouse,fire ? state.WithButton(MouseButton.Left) : state);
    InputSystem.Update();
}
void Hit(int damage) { Call(hp,"TakeDamage",damage); Draw(); }
void Retry()
{
    var menu = Object.FindFirstObjectByType<CaveOfGold.Menu.GameMenu>();
    Set(hp,"retryAt",0f);
    Call(menu,"Update");
    Require(Time.timeScale==0 && hp.CurrentHealth==0,"Wait for manual retry");
    GameObject.Find("Retry").GetComponent<Button>().onClick.Invoke();
    Set(menu,"resumeFrame",-1);
    Set(menu,"blockFireUntilRelease",false);
    Set(menu,"blockHookUntilRelease",false);
    Draw();
}
void CheckBar(HealthBar bar, float expected)
{
    Require(Mathf.Abs((float)Read(bar,"current") - expected) < .001f,"Current fill");
    var start = (float)Read(bar,"hitTime");
    var trail = (float)Read(bar,"trailing");
    foreach (var t in new[]{.24f,.425f,.61f})
    {
        Set(bar,"hitTime",Time.time-t);
        Call(bar,"LateUpdate");
        var target = Mathf.SmoothStep(trail,expected,(t-.25f)/.35f);
        Require(Mathf.Abs((float)Read(bar,"trailing")-target)<.001f,"Trail "+t);
    }
    Set(bar,"hitTime",start);
}
try
{
    Draw();
    Require(Prompt()=="Move","First lesson");
    Input(Vector2.zero,false,Key.D);
    Call(movement,"Update"); Call(movement,"FixedUpdate"); Draw();
    Require(Prompt()=="Jump","Movement");
    Input(Vector2.zero,false,Key.Space);
    Call(movement,"Update"); Call(movement,"FixedUpdate"); Draw();
    Require(Prompt().Contains("aim"),"Jump");
    var point = (Vector2)view.WorldToScreenPoint(body.position + Vector3.right * 3);
    Input(point,false,Key.LeftCtrl); Call(weapons,"Update"); Draw();
    var aim = (RawImage)Read(hud,"aim");
    Require(aim.enabled && Prompt().Contains("Fire"),"Aim");
    Input(point,true,Key.LeftCtrl); Call(weapons,"Update");
    Call(weapons,"FireFromPose",body.position,body.position + Vector3.right*.4f); Draw();
    Require((bool)Read(hud,"fired"),"Shot");
    Input((Vector2)view.WorldToScreenPoint(body.position),false,Key.LeftCtrl);
    Call(weapons,"Update"); Draw();
    var locked = aim.rectTransform.anchoredPosition;
    Input((Vector2)view.WorldToScreenPoint(body.position-Vector3.right*.2f),false,Key.LeftCtrl);
    Call(weapons,"Update"); Draw();
    Require(locked==aim.rectTransform.anchoredPosition,"Aim lock");
    Input(point,false); Call(weapons,"Update"); Draw();
    Require(!aim.enabled,"Aim release");
    var playerBar = (HealthBar)Read(hud,"playerBar");
    Hit(15); CheckBar(playerBar,.85f);
    Hit(59); Require(!((RawImage)Read(hud,"vignette")).enabled,"26 HP");
    Hit(1); Require(((RawImage)Read(hud,"vignette")).enabled,"25 HP");
    Hit(25); Require(!((RawImage)Read(hud,"vignette")).enabled,"Death");
    Retry();
    Require(hp.CurrentHealth==100 && (float)Read(playerBar,"trailing")==1f && !((RectTransform)Read(hud,"prompt")).gameObject.activeSelf,"Initial retry");
    var launcher = (HookPickup)Read(hud,"launcher");
    Stage(32,1); Call(Read(hud,"reminder"),"OnTriggerEnter",player.GetComponent<CapsuleCollider>());
    Stage(13.4f,1); Call(launcher,"Update"); Draw();
    Require(Prompt().Contains("Pick up"),"Launcher interaction");
    Input(point,false,Key.E); Call(launcher,"Update"); Draw();
    Require(hook.EditorHook && ((TMPro.TMP_Text)Read(hud,"noticeName")).text=="Grappling launcher","Launcher acquired");
    var notice = (CanvasGroup)Read(hud,"notice");
    Require((float)Read(hud,"noticeDuration")==2f && Mathf.Abs((float)Read(hud,"noticeEnd")-Time.time-2f)<.001f,"Two seconds");
    Set(hud,"noticeEnd",Time.time+.09f); Draw();
    Require(Mathf.Abs(notice.alpha-.5f)<.01f,"Notice fade");
    Set(hud,"noticeEnd",Time.time+1f); Draw(); Require(notice.alpha==1f,"Notice visible");
    Set(hud,"noticeEnd",Time.time); Draw(); Require(notice.alpha==0f,"Notice expiry");
    var unlock = (EnemyPullTutorial)Read(hud,"unlock");
    Stage(unlock.transform.position.x,1);
    Call(unlock,"OnTriggerEnter",player.GetComponent<CapsuleCollider>()); Draw();
    Require(hook.EditorEnemyPull && weapons.enabled && movement.enabled && hook.enabled && Prompt().Contains("Pull"),"Unblocked pull");
    var shield = Object.FindFirstObjectByType<ShieldSoldier>();
    var pull = shield.GetComponent<HookPullTarget>();
    Stage(shield.transform.position.x-2,shield.transform.position.y+1);
    Input((Vector2)view.WorldToScreenPoint(shield.transform.position+Vector3.up),false);
    InputSystem.QueueStateEvent(mouse,new MouseState {position=view.WorldToScreenPoint(shield.transform.position+Vector3.up)}.WithButton(MouseButton.Right));
    InputSystem.Update(); Call(hook,"Update"); Draw();
    Require((bool)Read(hook,"<HasPulledEnemy>k__BackingField"),"Successful pull");
    Call(shield,"TakeHit",40); Draw();
    var soldierBar = hud.GetComponentsInChildren<HealthBar>().Single(b=>b.name.Contains("Enemy"));
    CheckBar(soldierBar,.60f);
    Set(soldierBar,"hitTime",Time.time-2.99f); Draw(); Require(soldierBar.gameObject.activeSelf,"Enemy visible");
    Set(soldierBar,"hitTime",Time.time-3.01f); Draw(); Require(!soldierBar.gameObject.activeSelf,"Enemy hidden");
    Call(shield,"TakeHit",40); Draw();
    Require(soldierBar.gameObject.activeSelf,"Repeated hit renews visibility");
    Call(shield,"TakeHit",40); Draw();
    Require(!soldierBar.gameObject.activeSelf,"Defeated soldier hides bar");
    Call(shield,"ResetEncounter"); Draw();
    Require((float)Read(soldierBar,"trailing")==1f && !soldierBar.gameObject.activeSelf,"Reset soldier");
    var reward = (SmgPickup)Read(hud,"reward");
    Stage(163.5f,1.6f); Input(point,false); Call(reward,"Update"); Draw();
    Require(Prompt().Contains("SMG"),"SMG prompt");
    Input(point,false,Key.E); Call(reward,"Update"); Draw();
    Require(((TMPro.TMP_Text)Read(hud,"noticeName")).text=="SMG","SMG acquired");
    Input(point,false,Key.Digit2,Key.LeftCtrl); Call(weapons,"Update"); Draw();
    Require(aim.enabled && aim.color.a==.4f && ((RawImage)Read(hud,"weapon")).texture.name=="ICO_SMG","Switch start");
    Call(weapons,"CompleteSwitch"); Draw(); Require(aim.color.a==1f,"Switch ready");
    var boss = (MinigunBoss)Read(hud,"boss");
    var bossBar = (HealthBar)Read(hud,"bossBar");
    var checkpoint = GameObject.Find("Boss Checkpoint Trigger").GetComponent<RetryZone>();
    Call(checkpoint,"OnTriggerEnter",player.GetComponent<CapsuleCollider>());
    Stage(264,1.6f); Draw(); Require(bossBar.gameObject.activeInHierarchy,"Encounter");
    Call(boss,"TakeHit",40); CheckBar(bossBar,.96f);
    Stage(259,1.6f); Draw();
    Require(bossBar.gameObject.activeInHierarchy,"Cover retains boss bar");
    Call(boss,"TakeHit",1000); Draw(); Require(!bossBar.gameObject.activeInHierarchy,"Defeat");
    Set(hp,"protectedUntil",0f); Hit(100); Retry();
    Physics.SyncTransforms();
    Draw();
    Require(boss.CurrentHealth==1000 && (float)Read(bossBar,"trailing")==1f && !bossBar.gameObject.activeInHierarchy && hp.CurrentHealth==100 && hook.EditorEnemyPull && hook.EditorHook && ((RawImage)Read(hud,"weapon")).texture.name=="ICO_SMG","Boss retry " + body.position + " / " + player.transform.position + " / " + boss.CurrentHealth + " / " + Read(bossBar,"trailing") + " / " + bossBar.gameObject.activeInHierarchy + " / " + hp.CurrentHealth + " / " + hook.EditorEnemyPull + " / " + hook.EditorHook + " / " + ((RawImage)Read(hud,"weapon")).texture.name);
    return "Movement, jump, aim, shot, lock, player damage, 26/25/0, retry, launcher, notice, pull, enemy duration, SMG, switch, Warden and retry passed.";
}
finally
{
    InputSystem.RemoveDevice(mouse);
    InputSystem.RemoveDevice(keyboard);
}
