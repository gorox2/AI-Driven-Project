using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Object = UnityEngine.Object;

if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Edit mode required");
var folder = Path.GetFullPath("../ArtSource/Environments/Kroskow/Trial/v03");
var data = JObject.Parse(File.ReadAllText(Path.Combine(folder, "preview.json")));
var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Kroskow.unity");
var temporary = new List<Object>();
var old = RenderTexture.active;
try
{
    var roots = scene.GetRootGameObjects();
    var camera = roots.SelectMany(o => o.GetComponentsInChildren<Camera>(true))
        .Single(c => c.name == "Main Camera");
    var rotation = camera.transform.rotation;
    var objects = roots.SelectMany(o => o.GetComponentsInChildren<Transform>(true)).ToArray();
    var coverSource = objects.Single(o => o.name=="Opening Cover");
    var landing = objects.Single(o => o.name=="First Roof Landing");
    var anchor = objects.Single(o => o.name=="Climb anchor");
    if (Vector3.Distance(landing.position,new Vector3(38.6f,3.45f,0))>.001f ||
        Vector3.Distance(anchor.position,new Vector3(32.6f,7.8f,0))>.001f)
        throw new Exception("Route dimensions changed");
    if (!camera.orthographic || camera.orthographicSize != 5) throw new Exception("Camera");
    foreach (var root in roots) root.SetActive(false);
    GameObject Make(string name)
    {
        var obj = new GameObject(name);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(obj, scene);
        return obj;
    }
    var lens = Make("Review").AddComponent<Camera>();
    lens.CopyFrom(camera);
    lens.scene = scene;
    lens.enabled = false;
    lens.transform.rotation = rotation;
    lens.clearFlags = CameraClearFlags.SolidColor;
    lens.cullingMask = -1;
    var light = Make("Key").AddComponent<Light>();
    light.type = LightType.Directional;
    light.transform.rotation = Quaternion.Euler(37, -24, 0);
    light.intensity = 1.08f;
    light.shadows = LightShadows.Soft;
    light.shadowStrength = .55f;
    light.color = new Color(.86f,.92f,1f);
    Texture2D ReadMap(string name, bool normal)
    {
        var texture = new Texture2D(2,2,TextureFormat.RGBA32,true,normal);
        temporary.Add(texture);
        var filename = "T_Kroskow_"+name+(normal?"_Normal":"_Albedo")+".png";
        if (!texture.LoadImage(File.ReadAllBytes(Path.Combine(folder,"Textures",filename))))
            throw new Exception(filename);
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;
        return texture;
    }
    const string shared = "Assets/Art/Environments/Shared/";
    var parts = ((JObject)data["meshes"]).Properties().ToArray();
    var imported = parts.Any(p => File.Exists(shared+"SM_"+p.Name+".fbx"));
    var materials = new Dictionary<string, Material>();
    foreach (var item in ((JObject)data["palette"]).Properties())
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Shared/M_Kroskow_"+item.Name+".mat");
        if (!mat || mat.shader.name != "Universal Render Pipeline/Lit") throw new Exception(item.Name);
        var tile = data["textures"][item.Name];
        if (tile != null && !imported)
        {
            var copy = new Material(mat);
            temporary.Add(copy);
            copy.color = Color.white;
            copy.SetTexture("_BaseMap",ReadMap(tile.ToString(),false));
            copy.SetTexture("_BumpMap",ReadMap(tile.ToString(),true));
            copy.SetFloat("_BumpScale",.65f);
            copy.EnableKeyword("_NORMALMAP");
            mat = copy;
        }
        if (item.Name == "Glass" && !imported)
        {
            var glass = new Material(mat);
            temporary.Add(glass);
            glass.SetColor("_EmissionColor",new Color(.95f,.48f,.16f));
            mat = glass;
        }
        if (tile != null && (!mat.GetTexture("_BaseMap") || !mat.GetTexture("_BumpMap") ||
            !mat.IsKeywordEnabled("_NORMALMAP"))) throw new Exception("Missing maps: "+item.Name);
        materials.Add(item.Name, mat);
    }
    var meshes = new Dictionary<string, Mesh>();
    var bindings = new Dictionary<string, Material[]>();
    var models = new Dictionary<string,GameObject>();

    foreach (var part in parts)
    {
        if (imported)
        {
            var path = shared+"SM_"+part.Name+".fbx";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!model || model.GetComponentInChildren<Collider>() ||
                model.GetComponentsInChildren<MeshFilter>().Length != 1)
                throw new Exception("Check model and collider settings: "+path);
            var meshAsset = model.GetComponentInChildren<MeshFilter>().sharedMesh;
            if (meshAsset.normals.Length != meshAsset.vertexCount) throw new Exception("Normals: "+path);
            var slots = model.GetComponentInChildren<MeshRenderer>().sharedMaterials;
            bindings.Add(part.Name,slots.Select(m => materials[m.name.Replace("M_Kroskow_","")]).ToArray());
            models.Add(part.Name,model);
            continue;
        }
        var mesh = new Mesh();
        temporary.Add(mesh);
        var verts = new List<Vector3>();
        var uv = new List<Vector2>();
        var groups = ((JObject)part.Value).Properties().ToArray();
        mesh.subMeshCount = groups.Length;
        var indices = new List<int[]>();
        foreach (var group in groups)
        {
            var values = group.Value.ToObject<float[]>();
            indices.Add(Enumerable.Range(verts.Count, values.Length/5).ToArray());
            for (var i=0; i<values.Length; i+=5)
            {
                verts.Add(new Vector3(values[i], values[i+1], values[i+2]));
                uv.Add(new Vector2(values[i+3],values[i+4]));
            }
        }
        mesh.SetVertices(verts);
        for (var i=0; i<indices.Count; i++) mesh.SetTriangles(indices[i], i);
        mesh.SetUVs(0,uv);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        meshes.Add(part.Name, mesh);
        bindings.Add(part.Name, groups.Select(g => materials[g.Name]).ToArray());
    }
    var street = Make("Residential");
    var roof = Make("First landing");
    var parent = street;
    void Place(string name, float x, float y, float z, float width, float yaw, float u, float v)
    {
        var obj = imported ? (GameObject)PrefabUtility.InstantiatePrefab(models[name],scene) : Make(name);
        obj.transform.SetParent(parent.transform,false);
        obj.transform.position = new Vector3(x,y,z);
        obj.transform.localScale = new Vector3(width,1,1);
        // Blender FBX roots retain their axis conversion. The source layout
        // uses +X for the street and +Z for depth after conversion to Unity.
        obj.transform.rotation = imported
            ? Quaternion.Euler(0,180-yaw,0) * obj.transform.localRotation
            : Quaternion.Euler(0,-yaw,0);
        if (!imported)
        {
            obj.AddComponent<MeshFilter>().sharedMesh = meshes[name];
            obj.AddComponent<MeshRenderer>();
        }
        var renderer = obj.GetComponentInChildren<MeshRenderer>();
        renderer.sharedMaterials = bindings[name];
        var slot = Array.IndexOf(bindings[name], materials["Plaster"]);
        if (slot >= 0)
        {
            var filter = obj.GetComponentInChildren<MeshFilter>();
            var mesh = Object.Instantiate(filter.sharedMesh);
            temporary.Add(mesh);
            var coords = mesh.uv;
            foreach (var index in mesh.GetTriangles(slot).Distinct())
                coords[index] += new Vector2(u,v);
            mesh.uv = coords;
            filter.sharedMesh = mesh;
        }
    }
    void Actor(string path, float x, float y, float yaw)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/"+path+".prefab");
        var actor = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        actor.transform.SetPositionAndRotation(new Vector3(x,y,0), Quaternion.Euler(0,yaw,0));
    }
    var rt = new RenderTexture(1920,1080,24);
    var image = new Texture2D(1920,1080,TextureFormat.RGB24,false);
    temporary.Add(rt);
    temporary.Add(image);
    lens.targetTexture = rt;
    void Capture(string name, float x, float y)
    {
        lens.transform.position = new Vector3(x,y+2.93f,0) - lens.transform.forward*9.46f;
        lens.Render();
        lens.Render();
        RenderTexture.active = rt;
        image.ReadPixels(new Rect(0,0,1920,1080),0,0);
        File.WriteAllBytes(Path.Combine(folder,name+(imported?"-FBX":"")+".png"), image.EncodeToPNG());
    }
    void Assemble(string section)
    {
        foreach (var element in data["layout"][section])
            Place((string)element[0], (float)element[1], (float)element[2], (float)element[3],
                (float)element[4], (float)element[5], (float)element[6], (float)element[7]);
    }
    Assemble("Street");
    var cover = Object.Instantiate(coverSource.gameObject);
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cover,scene);
    cover.transform.position = coverSource.position;
    cover.transform.localScale = coverSource.lossyScale;
    const string chars = "Art/Characters/";
    Actor(chars+"Token/PF_Token",0,0,90);
    Actor(chars+"Shared/PF_RifleSoldier",6,0,-90);
    Capture("Street",2,0);
    foreach (var root in scene.GetRootGameObjects().Except(roots))
        if (root != lens.gameObject && root != light.gameObject) root.SetActive(false);
    parent = roof;
    roof.SetActive(true);
    Assemble("Rooftop");
    Actor("_Game/Prefabs/PF_GrappleAnchor",.6f,7.8f,0);
    Actor(chars+"Token/PF_Token",3,3.7f,90);
    Actor(chars+"Shared/PF_ShieldSoldier",6,3.7f,-90);
    Actor(chars+"Shared/PF_IronWardenVisual",9,3.7f,-90);
    Capture("Roof",5,3.7f);
    if (imported)
    {
        const string target = "Assets/Art/Environments/Kroskow";
        if (!AssetDatabase.IsValidFolder(target)) AssetDatabase.CreateFolder("Assets/Art/Environments","Kroskow");
        street.SetActive(true);
        var assemblies = new Dictionary<string,GameObject>
        {
            {target+"/PF_Facade_A.prefab",street},
            {target+"/PF_FirstRoof.prefab",roof}
        };
        foreach (var path in assemblies.Keys)
            if (File.Exists(path)) throw new Exception("Already exists: "+path);
        // Preserve the per-placement UVs as persistent subassets before saving
        // the prefab. The imported FBX meshes remain shared and unmodified.
        var offsets = assemblies.Values.SelectMany(a => a.GetComponentsInChildren<MeshFilter>())
            .Select(f => f.sharedMesh).Where(m => temporary.Contains(m)).Distinct().ToArray();
        if (offsets.Length > 0)
        {
            const string asset = target+"/SM_Kroskow_Wear.asset";
            if (File.Exists(asset)) throw new Exception("Already exists: "+asset);
            for (int i=0; i<offsets.Length; i++)
            {
                var mesh = offsets[i];
                mesh.name = "WallUV_"+i;
                if (i==0) AssetDatabase.CreateAsset(mesh,asset);
                else AssetDatabase.AddObjectToAsset(mesh,asset);
                temporary.Remove(mesh);
            }
            AssetDatabase.SaveAssets();
        }
        foreach (var pair in assemblies)
        {
            if (!PrefabUtility.SaveAsPrefabAsset(pair.Value,pair.Key))
                throw new Exception("Prefab save failed: "+pair.Key);
            var saved = AssetDatabase.LoadAssetAtPath<GameObject>(pair.Key);
            if (!saved || saved.GetComponentsInChildren<Collider>(true).Length != 0 ||
                saved.GetComponentsInChildren<MeshFilter>(true).Any(f => !f.sharedMesh || !AssetDatabase.Contains(f.sharedMesh)))
                throw new Exception("Missing mesh or unexpected collider: "+pair.Key);
        }
    }
    return folder + " | " + materials.Values.Count(m => m.IsKeywordEnabled("_NORMALMAP")) + " mapped materials";
}
finally
{
    RenderTexture.active = old;
    EditorSceneManager.ClosePreviewScene(scene);
    foreach (var obj in temporary) Object.DestroyImmediate(obj);
}
