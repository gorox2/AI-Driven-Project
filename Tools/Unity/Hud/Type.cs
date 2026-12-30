using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.TextCore.LowLevel;

const string folder = "Assets/Art/UI/Fonts/";
TMP_FontAsset Create(string face, string output)
{
    string path = folder + "TMP_" + output + ".asset";
    var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
    if (existing) return existing;
    var font = AssetDatabase.LoadAssetAtPath<Font>(folder + "KroskowSans-" + face + ".ttf");
    var asset = TMP_FontAsset.CreateFontAsset(font, 72, 7, GlyphRenderMode.SDFAA, 1024, 1024);
    asset.name = "TMP_" + output;
    AssetDatabase.CreateAsset(asset, path);
    asset.atlasTexture.name = asset.name + " Atlas";
    AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
    AssetDatabase.AddObjectToAsset(asset.material, asset);
    string characters = string.Concat(System.Linq.Enumerable.Range(32, 95).Select(c => (char)c)) + "…—·";
    if (!asset.TryAddCharacters(characters, out string missing)) throw new System.Exception(missing);
    asset.atlasPopulationMode = AtlasPopulationMode.Static;
    EditorUtility.SetDirty(asset);
    return asset;
}
const string settingsPath = "Assets/Art/UI/Resources/TMP Settings.asset";
var settings = Resources.Load<TMP_Settings>("TMP Settings");
if (!settings)
{
    AssetDatabase.CreateFolder("Assets/Art/UI", "Resources");
    settings = ScriptableObject.CreateInstance<TMP_Settings>();
    AssetDatabase.CreateAsset(settings, settingsPath);
    AssetDatabase.SaveAssets();
}
var hud = Create("SemiBold", "HUD");
var body = Create("Regular", "Body");
var properties = new SerializedObject(settings);
properties.FindProperty("m_defaultFontAsset").objectReferenceValue = body;
properties.ApplyModifiedPropertiesWithoutUndo();
AssetDatabase.SaveAssets();
return hud.characterTable.Count + " / " + body.characterTable.Count;
