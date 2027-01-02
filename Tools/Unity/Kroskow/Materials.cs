using UnityEngine;
using UnityEditor;
using Newtonsoft.Json.Linq;
using System.IO;
using System;
using System.Collections.Generic;

const string root = "Assets/Art/Environments";
const string target = root + "/Shared";
var data = JObject.Parse(File.ReadAllText("../ArtSource/Environments/Kroskow/Trial/v03/preview.json"));
var shader = Shader.Find("Universal Render Pipeline/Lit");
if (!shader || EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Edit mode with URP required");
if (!AssetDatabase.IsValidFolder(root)) AssetDatabase.CreateFolder("Assets/Art", "Environments");
if (!AssetDatabase.IsValidFolder(target)) AssetDatabase.CreateFolder(root, "Shared");
var issues = new List<string>();
foreach (var part in ((JObject)data["meshes"]).Properties())
{
    var path = target+"/SM_"+part.Name+".fbx";
    var importer = AssetImporter.GetAtPath(path) as ModelImporter;
    if (!importer)
    {
        issues.Add("Missing "+path);
        continue;
    }
    if (importer.addCollider || !importer.isReadable || importer.importAnimation ||
        importer.importNormals != ModelImporterNormals.Import)
        issues.Add(path+" needs readable meshes, imported normals, no animation or colliders");
    var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
    var filter = model.GetComponentInChildren<MeshFilter>();
    if (!filter || !filter.sharedMesh || filter.sharedMesh.uv.Length != filter.sharedMesh.vertexCount ||
        filter.sharedMesh.tangents.Length != filter.sharedMesh.vertexCount)
        issues.Add(path+" needs UVs and tangents");
}
var mapped = new Dictionary<string, Texture2D[]>();
foreach (var item in ((JObject)data["textures"]).Properties())
{
    var path = target+"/T_Kroskow_"+item.Value;
    var color = AssetDatabase.LoadAssetAtPath<Texture2D>(path+"_Albedo.png");
    var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(path+"_Normal.png");
    if (!color || !normal)
    {
        issues.Add("Missing maps: "+path);
        continue;
    }
    foreach (var map in new[]{color,normal})
    {
        var source = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(map));
        if (source.textureType != (map==normal ? TextureImporterType.NormalMap : TextureImporterType.Default) ||
            source.sRGBTexture != (map==color) || !source.mipmapEnabled ||
            source.wrapMode != TextureWrapMode.Repeat || source.filterMode != FilterMode.Bilinear)
            issues.Add("Check type, color space, mipmaps, wrap and filter: "+map.name);
    }
    mapped.Add(item.Name,new[]{color,normal});
}
if (issues.Count > 0) throw new Exception(string.Join("\n",issues));
int count = 0;
foreach (var item in ((JObject)data["palette"]).Properties())
{
    var path = target + "/M_Kroskow_" + item.Name + ".mat";
    var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
    if (!mat)
    {
        mat = new Material(shader);
        AssetDatabase.CreateAsset(mat,path);
    }
    if (mat.shader != shader) throw new Exception(path);
    if (!ColorUtility.TryParseHtmlString("#"+item.Value, out var color)) throw new Exception(item.Name);
    mat.color = color;
    if (mapped.TryGetValue(item.Name, out var maps))
    {
        mat.color = Color.white;
        mat.SetTexture("_BaseMap",maps[0]);
        mat.SetTexture("_BumpMap",maps[1]);
        mat.SetFloat("_BumpScale",.65f);
        mat.EnableKeyword("_NORMALMAP");
    }
    mat.SetFloat("_Smoothness", .12f);
    if (item.Name == "Glass")
    {
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(.95f,.48f,.16f));
    }
    EditorUtility.SetDirty(mat);
    count++;
}
AssetDatabase.SaveAssets();
return count;
