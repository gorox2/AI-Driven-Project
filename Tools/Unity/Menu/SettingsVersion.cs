using UnityEngine;
using UnityEditor;
using TMPro;
using System.Reflection;

const string path = "Assets/Art/UI/Resources/TMP Settings.asset";
var settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(path);
if (!settings || Resources.Load<TMP_Settings>("TMP Settings") != settings)
    throw new System.Exception("Check the project's TMP Settings resource.");
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var version = typeof(TMP_Settings).GetField("assetVersion", flags);
var before = version.GetValue(settings);
typeof(TMP_Settings).GetMethod("SetAssetVersion", flags).Invoke(settings, null);
EditorUtility.SetDirty(settings);
AssetDatabase.SaveAssetIfDirty(settings);
return $"TMP Settings version {before} -> {version.GetValue(settings)}";
