using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using CaveOfGold.Menu;
using CaveOfGold.Combat;
using CaveOfGold.HUD;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.isDirty || Application.isPlaying || (scene.name != "Kroskow" && scene.name != "MainMenu"))
    throw new System.Exception("Open a clean route or title scene.");
bool title = scene.name == "MainMenu";
const string ui = "Assets/Art/UI/";
var old = Object.FindFirstObjectByType<GameMenu>();
if (old) throw new System.Exception("Already assembled.");
var menu = title ? Object.FindFirstObjectByType<MainMenu>().gameObject :
    new GameObject("Game Menu", typeof(RectTransform), typeof(Canvas));
var view = menu.AddComponent<GameMenu>();
var data = new SerializedObject(view);
void Set(string field, Object asset)
{
    if (!asset) throw new System.Exception("Missing " + field);
    data.FindProperty(field).objectReferenceValue = asset;
}
Set("heading", AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ui + "Fonts/TMP_HUD.asset"));
Set("body", AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ui + "Fonts/TMP_Body.asset"));
Set("compass", AssetDatabase.LoadAssetAtPath<Texture2D>(ui + "Icons/ICO_Compass.png"));
var layers = new[]{"Far","Mid","Clock","Fortress","Near"};
var sky = data.FindProperty("skyline");
sky.arraySize = layers.Length;
for (int i = 0; i < layers.Length; i++)
{
    var art = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Environments/Kroskow/BG_Roof_" + layers[i] + ".png");
    if (!art) throw new System.Exception(layers[i]);
    sky.GetArrayElementAtIndex(i).objectReferenceValue = art;
}
if (title)
{
    Set("title", menu.GetComponent<MainMenu>());
    Set("credits", AssetDatabase.LoadAssetAtPath<TextAsset>(ui+"Credits.txt"));
    Set("fontNotice", AssetDatabase.LoadAssetAtPath<TextAsset>(ui+"Fonts/OFL.txt"));
    while (menu.transform.childCount > 0) Object.DestroyImmediate(menu.transform.GetChild(0).gameObject);
    var camera = Object.FindFirstObjectByType<Camera>();
    camera.cullingMask = -1;
    camera.orthographic = true;
    camera.orthographicSize = 1.1f;
    camera.transform.SetPositionAndRotation(new Vector3(0,0,-5),Quaternion.identity);
    var background = new GameObject("Kroskow skyline", typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
    background.renderMode = RenderMode.ScreenSpaceCamera;
    background.worldCamera = camera;
    background.planeDistance = 10;
    Set("backdrop", background);
    var token = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Token/PF_Token.prefab"),scene);
    token.transform.rotation = Quaternion.Euler(0, -35, 0);
    token.transform.localScale = Vector3.one * .87f;
    var animator = token.GetComponent<Animator>();
    animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Art/Characters/Token/Animations/AC_Token.controller");
    animator.applyRootMotion = false;
    PrefabUtility.RecordPrefabInstancePropertyModifications(animator);
    PrefabUtility.RecordPrefabInstancePropertyModifications(token.transform);
    Set("portrait", token.transform);
    var light = new GameObject("Dusk light").AddComponent<Light>();
    light.type = LightType.Directional;
    light.color = new Color(1f,.83f,.6f);
    light.intensity = 1.7f;
    light.transform.rotation = Quaternion.Euler(35, -55, 0);
}
else
{
    Set("player", Object.FindFirstObjectByType<TokenHealth>());
    Set("exit", Object.FindFirstObjectByType<EscapeExit>());
    Set("hud", Object.FindFirstObjectByType<GameplayHud>());
    if (!Object.FindFirstObjectByType<EventSystem>())
        new GameObject("Menu Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
}
data.ApplyModifiedPropertiesWithoutUndo();
EditorSceneManager.MarkSceneDirty(scene);
return scene.name + " ready to save";


