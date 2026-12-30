using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using CaveOfGold.HUD;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.name != "Kroskow" || scene.isDirty || Application.isPlaying) throw new System.Exception("Open clean Kroskow.");
AssetDatabase.Refresh();
const string folder = "Assets/Art/UI/";
if (!AssetDatabase.IsValidFolder(folder+"HUD")) AssetDatabase.CreateFolder(folder.TrimEnd('/'), "HUD");
var navy = new Color32(23,37,54,225);
var brass = new Color32(210,163,84,255);
var ivory = new Color32(239,230,210,255);
var red = new Color32(163,46,56,255);
var center = Vector2.one * .5f;
var bottom = new Vector2(.5f,.035f);
var top = new Vector2(.5f,.965f);
var left = new Vector2(.035f,.965f);
var origin = Vector2.zero;
var hudFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(folder+"Fonts/TMP_HUD.asset");
var bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(folder+"Fonts/TMP_Body.asset");
Texture Icon(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"Icons/ICO_"+name+".png");

RectTransform Rect(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h)
{
    var rect = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
    rect.SetParent(parent,false);
    rect.anchorMin = rect.anchorMax = anchor;
    rect.anchoredPosition = new Vector2(x,y);
    rect.sizeDelta = new Vector2(w,h);
    return rect;
}
Image Box(Transform parent, string name, Color color, float width, float height)
{
    var image = Rect(parent,name,center,0,0,width,height).gameObject.AddComponent<Image>();
    image.raycastTarget = false;
    image.color = color;
    return image;
}
RawImage Picture(Transform parent, string icon, Vector2 anchor, float x, float y, float size)
{
    var picture = Rect(parent,icon,anchor,x,y,size,size).gameObject.AddComponent<RawImage>();
    picture.raycastTarget = false;
    picture.texture = Icon(icon);
    return picture;
}
TMP_Text Label(Transform parent, string text, float x, float y, float w, float size, bool body = false)
{
    var label = Rect(parent,"Text",center,x,y,w,48).gameObject.AddComponent<TextMeshProUGUI>();
    label.font = body ? bodyFont : hudFont;
    label.text = text;
    label.fontSize = size;
    label.alignment = TextAlignmentOptions.Center;
    label.textWrappingMode = TextWrappingModes.NoWrap;
    label.color = ivory;
    label.raycastTarget = false;
    return label;
}
void Bind(Component component, string field, Object value)
{
    if (!value) throw new System.Exception("Missing " + field);
    var data = new SerializedObject(component);
    data.FindProperty(field).objectReferenceValue = value;
    data.ApplyModifiedPropertiesWithoutUndo();
}
HealthBar Bar(Transform parent, string name, Vector2 anchor, float x, float y, float w, float h)
{
    var rect = Rect(parent,name,anchor,x,y,w,h);
    var bar = rect.gameObject.AddComponent<HealthBar>();
    Box(rect,"Frame",brass,w,h);
    Box(rect,"Track",navy,w-3,h-3);
    var meter = Rect(rect,"Meter",center,0,0,w-6,h-6);
    foreach (string field in new[]{"trail","fill"})
    {
        var image = Box(meter,field,field=="fill" ? red : brass,w-7,h-7);
        image.rectTransform.anchorMin = origin;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = origin;
        Bind(bar,field,image);
    }
    return bar;
}
var enemy = Bar(null,"Enemy health",origin,0,0,94,11);
var template = PrefabUtility.SaveAsPrefabAsset(enemy.gameObject,folder+"HUD/PF_EnemyHealth.prefab");
Object.DestroyImmediate(enemy.gameObject);
var root = new GameObject("Gameplay HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GameplayHud));
var canvas = root.GetComponent<Canvas>();
canvas.renderMode = RenderMode.ScreenSpaceOverlay;
var scaler = root.GetComponent<CanvasScaler>();
scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
scaler.referenceResolution = new Vector2(1920,1080);
scaler.matchWidthOrHeight = 1;
var hud = root.GetComponent<GameplayHud>();
void Set(string field, Object asset) => Bind(hud,field,asset);
var warning = Rect(root.transform,"Low health",center,0,0,0,0).gameObject.AddComponent<RawImage>();
warning.rectTransform.anchorMin = origin;
warning.rectTransform.anchorMax = Vector2.one;
warning.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"Icons/T_LowHealth.png");
warning.enabled = false;
Set("vignette",warning);
Set("enemyTemplate",template.GetComponent<HealthBar>());
var player = Rect(root.transform,"Player",left,0,0,0,0);
Picture(player,"Compass",origin,24,-24,48);
Set("playerBar",Bar(player,"Health",origin,177,-24,242,22));
Set("weapon",Picture(player,"Revolver",origin,87,-65,70));
Set("revolver",Icon("Revolver"));
Set("smg",Icon("SMG"));
Set("grapple",Icon("Hook"));
Set("pull",Icon("Pull"));
Set("checkpoint",Icon("Checkpoint"));
Set("hookTarget",Icon("HookTarget"));
var notice = Rect(root.transform,"Pickup",top,0,-32,370,64);
var group = notice.gameObject.AddComponent<CanvasGroup>();
group.alpha = 0;
Set("notice",group);
Box(notice,"Back",navy,370,64);
Box(notice,"Rule",brass,370,2).rectTransform.anchoredPosition = new Vector2(0,-31);
Set("noticeIcon",Picture(notice,"Hook",center,-141,0,48));
Set("noticeName",Label(notice,"Grappling launcher",22,0,288,29));
var boss = Rect(root.transform,"Warden",bottom,0,45,610,90);
Box(boss,"Back",navy,610,90);
Picture(boss,"Faction",center,-249,0,54);
Label(boss,"The Iron Warden",26,17,482,31);
Set("bossBar",Bar(boss,"Health",center,26,-20,482,18));
boss.gameObject.SetActive(false);
var prompt = Rect(root.transform,"Tutorial",bottom,0,32,480,64);
var panel = Box(prompt,"Back",navy,480,64);
panel.rectTransform.anchorMin = origin;
panel.rectTransform.anchorMax = Vector2.one;
panel.rectTransform.sizeDelta = origin;
var border = Box(prompt,"Rule",brass,480,2);
border.rectTransform.anchorMin = origin;
border.rectTransform.anchorMax = Vector2.right;
border.rectTransform.sizeDelta = new Vector2(0,2);
border.rectTransform.anchoredPosition = Vector2.up;
Set("prompt",prompt);
Set("mouse",Picture(prompt,"Mouse",center,-180,0,42));
Set("keycap",Picture(prompt,"Keycap",center,-180,0,62));
Set("key",Label(prompt,"A / D",-180,0,80,22));
Set("instruction",Label(prompt,"Move",42,0,420,28,true));
Set("target",Picture(root.transform,"HookTarget",origin,0,0,48));
Set("aim",Picture(root.transform,"Aim",origin,0,0,32));
var asset = PrefabUtility.SaveAsPrefabAsset(root,folder+"HUD/PF_PlayerHUD.prefab");
Object.DestroyImmediate(root);
if (!asset) throw new System.Exception("HUD prefab missing.");
foreach (var previous in scene.GetRootGameObjects().Where(o=>o.GetComponent<GameplayHud>())) Object.DestroyImmediate(previous);
PrefabUtility.InstantiatePrefab(asset,scene);
var focus = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(o => o.name == "Shield Encounter Cutscene Camera");
if (focus) Object.DestroyImmediate(focus.gameObject);
return "HUD assembled, roots " + scene.rootCount;
