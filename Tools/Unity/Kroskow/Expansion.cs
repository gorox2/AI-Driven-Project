using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Object = UnityEngine.Object;

const string shared = "Assets/Art/Environments/Shared/";
const string target = "Assets/Art/Environments/Kroskow/";
const string source = "../ArtSource/Environments/Kroskow/Expansion/v02/";
var data = JObject.Parse(File.ReadAllText(source+"preview.json"));
var layout = (JObject)data["layout"];
var scene = EditorSceneManager.NewPreviewScene();
var materials = ((JObject)data["palette"]).Properties().ToDictionary(p=>p.Name,
    p=>AssetDatabase.LoadAssetAtPath<Material>(shared+"M_Kroskow_"+p.Name+".mat"));
var models = new Dictionary<string,GameObject>();
var assemblies = new Dictionary<string,GameObject>();
var offsets = new List<Mesh>();
try
{
    foreach (var family in layout.Properties())
    {
        var root = new GameObject("PF_Facade_"+family.Name);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,scene);
        assemblies.Add(family.Name,root);
        foreach (var part in family.Value)
        {
            var name = (string)part[0];
            var pos = new Vector3((float)part[1],(float)part[2],(float)part[3]);
            var yaw = (float)part[6];
            var facing = (string)part[7];
            if (!models.TryGetValue(name,out var prefab))
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(shared+"SM_"+name+".fbx");
                if (!prefab || prefab.GetComponentInChildren<Collider>())
                    throw new Exception("Model: "+name);
                models.Add(name,prefab);
            }
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
            obj.transform.SetParent(root.transform,false);
            obj.transform.localPosition=pos;
            obj.transform.localRotation=Quaternion.Euler(0,180-yaw,0)*obj.transform.localRotation;
            // The imported FBX has its local Z axis along Unity Y.
            obj.transform.localScale=new Vector3((float)part[4],part.Count()>8 ? (float)part[8] : 1,(float)part[5]);
            var renderer=obj.GetComponentInChildren<MeshRenderer>();
            var filter=obj.GetComponentInChildren<MeshFilter>();
            var slots=renderer.sharedMaterials.Select(m=>m.name.Replace("M_Kroskow_","")).ToArray();
            var index=Array.IndexOf(slots,"Plaster");
            if (index>=0 && facing!="") slots[index]=facing;
            renderer.sharedMaterials=slots.Select(key=>materials[key]).ToArray();
            if (renderer.sharedMaterials.Any(m=>!m)) throw new Exception("Materials: "+name);
            if (index<0) continue;
            var mesh=Object.Instantiate(filter.sharedMesh);
            mesh.name=family.Name+"_"+name+"_"+offsets.Count;
            offsets.Add(mesh);
            var uv=mesh.uv;
            var shift=new Vector2(yaw==0?pos.x:pos.z,pos.y);
            var scale=facing==""?1f/6f:1f;
            foreach (var v in mesh.GetTriangles(index).Distinct())
                uv[v]=uv[v]*(6*scale)+shift*scale;
            mesh.uv=uv;
            mesh.RecalculateTangents();
            filter.sharedMesh=mesh;
        }
    }

    const string asset=target+"SM_Expansion_Wear.asset";
    var previous = AssetDatabase.LoadAllAssetsAtPath(asset).OfType<Mesh>().ToArray();
    var originals = previous.ToDictionary(mesh => mesh.name);
    foreach (var mesh in offsets)
    {
        if (originals.TryGetValue(mesh.name,out var original))
        {
            EditorUtility.CopySerialized(mesh,original);
            foreach (var filter in assemblies.Values.SelectMany(a=>a.GetComponentsInChildren<MeshFilter>()))
                if (filter.sharedMesh==mesh) filter.sharedMesh=original;
        }
        else if (!File.Exists(asset)) AssetDatabase.CreateAsset(mesh,asset);
        else AssetDatabase.AddObjectToAsset(mesh,asset);
    }
    AssetDatabase.SaveAssets();
    foreach (var pair in assemblies)
    {
        var path=target+pair.Value.name+".prefab";
        if (!PrefabUtility.SaveAsPrefabAsset(pair.Value,path)) throw new Exception(path);
        var saved=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (saved.GetComponentsInChildren<MeshFilter>().Any(f=>!f.sharedMesh || !AssetDatabase.Contains(f.sharedMesh))
            || saved.GetComponentsInChildren<Collider>().Length!=0)
            throw new Exception("Prefab verification: "+path);
    }
    foreach(var mesh in previous)
        if (!offsets.Any(o=>o.name==mesh.name))
            Object.DestroyImmediate(mesh,true);
    // An outdated main-object reference can survive a layout rebuild.
    var primary = AssetDatabase.LoadAllAssetsAtPath(asset).OfType<Mesh>()
        .Single(m=>m.name==offsets[0].name);
    AssetDatabase.SetMainObject(primary,asset);
    AssetDatabase.SaveAssets();
    return string.Join(", ",assemblies.Select(p=>p.Key+" "+p.Value.GetComponentsInChildren<Renderer>().Length));
}
finally
{
    EditorSceneManager.ClosePreviewScene(scene);
    foreach (var mesh in offsets) if (mesh && !AssetDatabase.Contains(mesh)) Object.DestroyImmediate(mesh);
}
