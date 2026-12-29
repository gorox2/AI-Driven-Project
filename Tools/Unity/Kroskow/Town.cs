using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.Linq;
using System.Collections.Generic;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
const string rootName = "Kroskow Town";
if (scene.name != "Kroskow" || scene.isDirty || EditorApplication.isPlaying)
    throw new Exception("Open the clean, unassembled Kroskow scene in Edit Mode.");

var prior = scene.GetRootGameObjects().SingleOrDefault(o => o.name == rootName);
var original = scene.GetRootGameObjects().Where(o => o != prior)
    .SelectMany(o => o.GetComponentsInChildren<Renderer>(true)).ToArray();
var hidden = new HashSet<Renderer>();
Bounds Replace(string name)
{
    var renderer = original.Single(r => r.name == name);
    hidden.Add(renderer);
    return renderer.bounds;
}

Transform Kit(string name)
{
    var path = "Assets/Art/Environments/Kroskow/PF_" + name + ".prefab";
    return AssetDatabase.LoadAssetAtPath<GameObject>(path).transform;
}

var residential = Kit("Facade_A");
var roof = Kit("FirstRoof");
var commercial = Kit("Facade_B");
var historic = Kit("Facade_C");
var service = Kit("Facade_D");
var root = new GameObject(rootName);
var group = root.transform;
var maxError = 0f;
var surfaces = 0;

void Section(string name, float x, float y, float z)
{
    group = new GameObject(name).transform;
    group.SetParent(root.transform, false);
    group.position = new Vector3(x, y, z);
}

Transform Part(Transform source, Vector3 position)
{
    var copy = Object.Instantiate(source.gameObject, group).transform;
    copy.name = source.name;
    copy.localPosition = position;
    return copy;
}

Transform Module(Transform kit, string name)
{
    return kit.Cast<Transform>().First(t => t.name == "SM_" + name);
}

void Strip(Transform source, float length, float y, float z, bool surface = false)
{
    float edge = group.position.x;
    for (int i = 0; i < Mathf.CeilToInt(length); i++)
    {
        float width = Mathf.Min(1, length-i);
        var tile = Part(source, new Vector3(i, y, z));
        tile.localScale = new Vector3(width, 1, 1);
        if (!surface) continue;
        var bounds = tile.GetComponentInChildren<Renderer>().bounds;
        maxError = Mathf.Max(maxError, Mathf.Abs(edge-bounds.min.x),
            Mathf.Abs(bounds.max.y-group.position.y-y), Mathf.Abs(bounds.min.z+1.5f),
            Mathf.Abs(bounds.max.z-1.5f));
        edge = bounds.max.x;
        surfaces++;
    }
    if (surface) maxError = Mathf.Max(maxError, Mathf.Abs(edge-group.position.x-length));
}

void Street(string name, float start, float end, float height, int pavement)
{
    Section(name, start, height, 0);
    Strip(Module(residential, "Street"), end-start, 0, -1.5f, true);
    for (int row = 0; row < pavement; row++)
        Strip(Module(residential, "Pavement"), end-start, 0, 1.5f+row);
}

void House(float x, float y, float z, bool tall, bool low = false)
{
    Section("Residential", x, y, z);
    float origin = tall ? -9 : 9;
    foreach (Transform t in residential)
    {
        var p = t.localPosition;
        if (t.name == "SM_Street" || t.name == "SM_Pavement" || t.name == "SM_Pipe") continue;
        if (p.x < origin || p.x > origin+6 || p.z > 6.5f) continue;
        if (low && p.y > 3.01f) continue;
        if (p.x == origin+6 && t.localEulerAngles.y != 90) continue;
        Part(t, p-new Vector3(origin, 0, 2.5f));
    }
}

void BackWall(string name, float height)
{
    var bounds = Replace(name);
    Section(name, bounds.min.x, bounds.min.y, bounds.min.z);
    var source = historic.Cast<Transform>().First(t => t.name == "SM_Wall" &&
        t.localEulerAngles.y == 180 && t.localScale.x == 1 && t.localScale.z == 1);
    for (int row = 0; row < Mathf.CeilToInt(height); row++)
    {
        for (int i = 0; i < Mathf.CeilToInt(bounds.size.x); i++)
        {
            var tile = Part(source, new Vector3(i, row, 0));
            tile.localScale = new Vector3(Mathf.Min(1,bounds.size.x-i),1,Mathf.Min(1,height-row));
        }
    }
    Strip(Module(historic, "Cornice"), bounds.size.x, height, 0);
}

void Facade(Transform kit, string name, bool narrow = false)
{
    var bounds = Replace(name);
    Section(name, bounds.min.x, bounds.min.y, bounds.min.z);
    foreach (Transform t in kit)
    {
        var p = t.localPosition;
        var scale = t.localScale;
        if (narrow)
        {
            if (t.name == "SM_Shopfront" || t.name == "SM_Window") continue;
            if (t.name == "SM_Door" || t.name == "SM_DoorBay") p.x -= 3.35f;
            else if (t.name == "SM_Pipe" || t.name == "SM_Chimney" || t.name == "SM_CornerStone" ||
                     t.name == "SM_Gable" || t.name == "SM_RoofSide")
            {
                if (p.x > 5) p.x -= .7f;
            }
            else if (t.name == "SM_Wall" && t.localEulerAngles.y == 90)
            {
                if (p.x > 6) p.x = 6.5f;
            }
            else if (t.name == "SM_Wall" && p.y < 3)
            {
                if (p.x > 6) p.x = 6.25f;
                scale.x = .25f;
            }
            else if (p.x >= 6.5f) continue;
            else if (p.x >= 6) scale.x = .5f;
        }
        Part(t, p).localScale = scale;
    }
    if (narrow)
    {
        Part(Module(roof, "WindowBay"), new Vector3(3.25f, 0, 0));
        Part(Module(roof, "Window"), new Vector3(4.19f, 1, 0));
        Part(Module(roof, "Window"), new Vector3(.89f, 3.2f, -.23f));
        Part(Module(roof, "Window"), new Vector3(4.19f, 3.2f, -.23f));
    }
}

void Terrace(float start, float end, float height, bool pitched, bool entrance)
{
    Section("Terrace", start, height, 0);
    float length = end-start;
    Strip(Module(roof, "Landing"), length, 0, -1.5f, true);
    Strip(roof.Cast<Transform>().First(t => t.name == "SM_Cornice" && t.localEulerAngles.y == 180),
        length, -.5f, -1.5f);
    if (pitched)
    {
        Strip(Module(roof, "Parapet"), length, 0, 1.49f);
        Strip(Module(roof, "Roof"), length, .4f, 1.85f);
    }
    if (entrance)
    {
        Part(Module(roof, "DoorBay"), new Vector3(0, -3.7f, -1.5f));
        Part(Module(roof, "Door"), new Vector3(.9f, -3.7f, -1.5f));
    }
    for (int i = 0; i < Mathf.FloorToInt(length/3); i++)
    {
        if (entrance && i == 0) continue;
        Part(Module(roof, "WindowBay"), new Vector3(i*3, -3.7f, -1.5f));
        Part(Module(roof, "Window"), new Vector3(i*3+.94f, -2.7f, -1.5f));
    }
    var wall = roof.Cast<Transform>().First(t => t.name == "SM_Wall" && t.localEulerAngles.y == 90);
    var filler = Module(roof, "Joiner");
    for (int i = 0; i < Mathf.CeilToInt(length); i++)
    {
        float width = Mathf.Min(1, length-i);
        if (i >= Mathf.FloorToInt(length/3)*3)
        {
            for (int row = 0; row < 3; row++)
                Part(filler, new Vector3(i, row-3.7f, -1.5f)).localScale = new Vector3(width/.8f,1,1);
        }
        var cap = Part(Module(roof, "WallCap"), new Vector3(i, -.7f, -1.5f));
        cap.localRotation = filler.localRotation;
        cap.localScale = new Vector3(width,1,1);
        if (pitched)
        {
            var back = Part(wall, new Vector3(i, -.5f, 1.5f));
            back.localRotation = filler.localRotation;
            back.localScale = new Vector3(width,1,.5f);
        }
    }
    foreach (float side in new[]{.4f, length})
    {
        for (int depth = 0; depth < 3; depth++)
        {
            for (int row = 0; row < 3; row++)
                Part(wall, new Vector3(side, row-3.7f, depth-1.5f));
            Part(Module(roof, "WallCap"), new Vector3(side, -.7f, depth-1.5f));
        }
        if (!pitched) continue;
        for (int depth = 0; depth < 2; depth++)
        {
            for (int row = 0; row < 3; row++)
                Part(wall, new Vector3(side, row-3.7f, 1.5f+depth));
            Part(Module(roof, "WallCap"), new Vector3(side, -.7f, 1.5f+depth));
            Part(Module(roof, "Edge"), new Vector3(side, 0, 1.5f+depth));
        }
        float x = side < 1 ? 0 : length-.18f;
        Part(Module(roof, "Gable"), new Vector3(x,.4f,1.85f));
        for (int row = 0; row < 2; row++)
            Part(Module(roof, "RoofSide"), new Vector3(x,0,1.85f+row));
    }
    if (pitched && entrance) Part(Module(roof, "Chimney"), new Vector3(length-2,1,2.8f));
}

try
{
    foreach (string name in new[]{"Continuous Street","Street Start Boundary","Solid Dead-End Wall",
        "Street and Interior Floor","Interior Wall","Shield Approach Street","Passage Floor","Climb launch pavement",
        "First service roof","Rooftop swing landing","Landing facade","Upper street pavement","Upper street background",
        "Boss approach recovery street","Boss approach masonry","First Roof Landing","Interior Upper Landing"})
        Replace(name);
    foreach (var r in original.Where(r => r.name == "Launch Roof" || r.name == "Landing Roof" || r.name == "Fall Catch Floor"))
        hidden.Add(r);

    Street("Opening", -6, 34.2f, 0, 4);
    House(-5,0,2.5f,true);
    House(1.7f,0,3.5f,false);
    Facade(commercial,"Car-side Building");
    Facade(commercial,"Opposite Building",true);
    House(25,0,3.5f,true);
    Terrace(34.2f,47.15f,3.7f,true,true);
    Terrace(54.6f,66.15f,3.7f,true,false);
    Terrace(73.85f,81,3.7f,true,true);
    Street("First recovery",47.15f,54.6f,.8f,3);
    Street("Second recovery",66.15f,73.85f,.8f,3);
    House(47.8f,.8f,3.5f,false,true);
    House(67,.8f,3.5f,false,true);

    Street("Historic street",81,105.2f,.6f,3);
    BackWall("Interior Back Wall",5.7f);
    Facade(historic,"Street Facade");
    Terrace(105.2f,117.65f,4.3f,false,true);
    Street("Interior recovery",117.65f,125.5f,1.4f,3);
    House(118.5f,1.4f,3.5f,false,true);
    Terrace(125.5f,132.5f,4.3f,true,false);
    Street("Shield approach",132.5f,176,.6f,2);
    BackWall("Passage Background",3.5f);
    var ceiling = Replace("Passage Ceiling");
    Section("Passage ceiling",ceiling.min.x,ceiling.max.y,0);
    Strip(Module(roof,"Landing"),ceiling.size.x,0,-1.5f);
    Strip(roof.Cast<Transform>().First(t => t.name == "SM_Cornice" && t.localEulerAngles.y == 180),
        ceiling.size.x,-.5f,-1.5f);
    House(133,.6f,2.5f,true);
    House(139.5f,.6f,3.5f,false);

    Street("Service court",176,183,.6f,0);
    Facade(service,"Service court rear wall");
    Terrace(204.5f,216,3.55f,true,false);
    Street("Upper street",216,225,.6f,3);
    House(216,.6f,2.5f,false);
    Street("Boss approach",239,250.25f,.6f,3);
    Section("Approach masonry",239,.6f,1.85f);
    foreach (Transform t in historic) Part(t,t.localPosition);

    var renderers = root.GetComponentsInChildren<Renderer>();
    if (maxError > .001f || root.GetComponentsInChildren<Collider>().Length != 0 ||
        renderers.Any(r => r.sharedMaterials.Any(m => !m)))
        throw new Exception("Assembly validation failed. Seam error " + maxError);
    if (prior) Object.DestroyImmediate(prior);
    foreach (var r in hidden) r.enabled = false;
    EditorSceneManager.MarkSceneDirty(scene);
    return renderers.Length+" renderers, "+surfaces+" surface tiles, max error "+maxError+" m, "+hidden.Count+" hidden.";
}
catch
{
    Object.DestroyImmediate(root);
    throw;
}
