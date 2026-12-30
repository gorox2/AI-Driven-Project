using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using CaveOfGold;
using CaveOfGold.Combat;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.name != "Kroskow" || (scene.isDirty && !GameObject.Find("Kroskow Presentation")) || EditorApplication.isPlaying)
    throw new Exception("Open clean Kroskow in Edit Mode.");
const string folder = "Assets/Art/Environments/Kroskow/";
var old = GameObject.Find("Kroskow Presentation");
if (old) Object.DestroyImmediate(old);
var previousGate = GameObject.Find("Shield shutter");
if (previousGate) Object.DestroyImmediate(previousGate);
var root = new GameObject("Kroskow Presentation").transform;
var view = Camera.main;
var token = GameObject.Find("Token");
Transform Child(Transform parent, string name, Vector3 position = default)
{
    var child = new GameObject(name).transform;
    child.SetParent(parent, false);
    child.localPosition = position;
    return child;
}
void Set(Component component, string property, Object value)
{
    var data = new SerializedObject(component);
    data.FindProperty(property).objectReferenceValue = value;
    data.ApplyModifiedPropertiesWithoutUndo();
}
Color Tint(string hex)
{
    ColorUtility.TryParseHtmlString("#"+hex, out var color);
    return color;
}
Material Paint(string name, string hex, float smoothness = .18f, bool unlit = false)
{
    string path = folder+"M_"+name+".mat";
    var material = AssetDatabase.LoadAssetAtPath<Material>(path);
    if (!material)
    {
        material = new Material(Shader.Find("Universal Render Pipeline/"+(unlit ? "Unlit" : "Lit")));
        AssetDatabase.CreateAsset(material,path);
    }
    material.color = Tint(hex);
    if (!unlit) material.SetFloat("_Smoothness",smoothness);
    EditorUtility.SetDirty(material);
    return material;
}
var beige = Paint("Sand","D5BB8D");
var chrome = Paint("Chrome","CBCCBF",.45f);
var black = Paint("Rubber","22282F");
var glass = Paint("VehicleGlass","354D60",.42f);
var leather = Paint("Leather","774834");
var olive = Paint("Transport","485635");
var canvas = Paint("Canvas","717349");
var brass = Paint("Brass","D2A354",.32f);
var red = Paint("Signal","A32E38");
var amber = Paint("Lantern","FFD18A",0,true);
var dark = AssetDatabase.LoadAssetAtPath<Material>(folder+"M_BridgeSteel.mat");
var wood = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Shared/M_Kroskow_Trim.mat");
var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
var sphere = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
var cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
var parts = new Dictionary<Material,List<CombineInstance>>();
void Add(Material material, Mesh mesh, Vector3 center, Vector3 size, Quaternion rotation = default)
{
    if (!parts.ContainsKey(material)) parts.Add(material,new List<CombineInstance>());
    parts[material].Add(new CombineInstance {mesh=mesh,transform=Matrix4x4.TRS(center,
        rotation.Equals(default(Quaternion)) ? Quaternion.identity : rotation,size)});
}
void Box(Material material,float x,float y,float z,float width,float height,float depth,float angle=0)
    => Add(material,cube,new Vector3(x,y,z),new Vector3(width,height,depth),Quaternion.Euler(0,0,angle));
void Round(Material material,float x,float y,float z,float width,float height,float depth)
    => Add(material,sphere,new Vector3(x,y,z),new Vector3(width,height,depth)*.5f);
void Disc(Material material,float x,float y,float z,float diameter,float thickness)
    => Add(material,cylinder,new Vector3(x,y,z),new Vector3(diameter,thickness,diameter)*.5f,Quaternion.Euler(90,0,0));
Mesh Save(Mesh mesh,string name)
{
    string path = folder+"SM_"+name+".asset";
    var previous = AssetDatabase.LoadAssetAtPath<Mesh>(path);
    mesh.name = "SM_"+name;
    if (!previous)
    {
        AssetDatabase.CreateAsset(mesh,path);
        return mesh;
    }
    previous.Clear();
    previous.indexFormat = mesh.indexFormat;
    previous.vertices = mesh.vertices;
    previous.normals = mesh.normals;
    previous.uv = mesh.uv;
    previous.colors = mesh.colors;
    previous.subMeshCount = mesh.subMeshCount;
    for(int i=0;i<mesh.subMeshCount;i++) previous.SetTriangles(mesh.GetTriangles(i),i);
    EditorUtility.SetDirty(previous);
    Object.DestroyImmediate(mesh);
    return previous;
}
MeshRenderer Finish(Transform parent,string name)
{
    var combined = new List<CombineInstance>();
    foreach (var group in parts.Values)
    {
        var mesh = new Mesh();
        mesh.CombineMeshes(group.ToArray(),true,true);
        combined.Add(new CombineInstance {mesh=mesh,transform=Matrix4x4.identity});
    }
    var result = new Mesh();
    result.CombineMeshes(combined.ToArray(),false,true);
    foreach (var item in combined) Object.DestroyImmediate(item.mesh);
    var child = Child(parent,name);
    child.gameObject.AddComponent<MeshFilter>().sharedMesh = Save(result,name);
    var renderer = child.gameObject.AddComponent<MeshRenderer>();
    renderer.sharedMaterials = parts.Keys.ToArray();
    parts.Clear();
    return renderer;
}
void Wheel(float x,float radius,float z)
{
    Disc(black,x,radius,z,radius*2,.22f);
    Disc(chrome,x,radius,z-.12f,radius*1.28f,.035f);
    Disc(dark,x,radius,z-.145f,radius*.97f,.04f);
    Disc(chrome,x,radius,z-.17f,radius*.52f,.04f);
}
var car = GameObject.Find("Token's Car");
foreach (var renderer in car.GetComponentsInChildren<Renderer>(true)) renderer.enabled = false;
var sedan = Child(root,"Token's sedan",new Vector3(12,0,1.12f));
Box(black,0,.43f,0,3.62f,.27f,1.18f);
Box(beige,-.12f,.72f,0,3.55f,.54f,1.32f);
Round(beige,-1.67f,.77f,0,.65f,.54f,1.32f);
Round(beige,-1.33f,.95f,0,1.51f,.22f,1.34f);
Box(beige,1.55f,.69f,0,.69f,.42f,1.32f);
Box(chrome,0,.86f,-.67f,3.76f,.034f,.035f);
Box(chrome,-1.93f,.48f,0,.16f,.12f,1.45f);
Box(chrome,1.92f,.48f,0,.12f,.12f,1.43f);
Box(dark,-1.98f,.74f,0,.07f,.27f,1.05f);
for (int i=0;i<4;i++) Box(chrome,-2.02f,.65f+i*.056f,0,.02f,.02f,1.04f);
Disc(chrome,-1.84f,.83f,-.59f,.26f,.09f);
Disc(amber,-1.84f,.83f,-.64f,.18f,.03f);
Box(red,1.86f,.78f,-.64f,.12f,.19f,.06f);
Box(glass,-.23f,1.21f,0,1.64f,.44f,1.12f);
Box(glass,-1.12f,1.2f,0,.52f,.22f,1.11f,53);
Box(glass,.66f,1.2f,0,.52f,.22f,1.11f,-53);
Round(beige,-.23f,1.43f,0,2.02f,.22f,1.22f);
Box(beige,-.23f,1.43f,0,1.9f,.08f,1.18f);
foreach(float x in new[]{-1.12f,.66f}) Box(chrome,x,1.2f,-.57f,.06f,.61f,.04f,x<0?-35:35);
Box(beige,-.23f,1.22f,-.57f,.065f,.47f,.035f);
Box(chrome,-.23f,1f,-.58f,2.14f,.04f,.05f);
Box(chrome,-.41f,.9f,-.69f,.19f,.04f,.05f);
Box(chrome,.43f,.9f,-.69f,.16f,.04f,.05f);
foreach(float x in new[]{-1.25f,1.25f})
{
    Round(beige,x,.55f,0,.91f,.79f,1.41f);
    Wheel(x,.36f,-.69f);
    Wheel(x,.36f,.69f);
}
Box(beige,1.06f,1.34f,0,.1f,.89f,1.34f,21);
Box(dark,1.115f,1.34f,0,.04f,.76f,1.19f,21);
Box(leather,1.42f,.96f,-.37f,.77f,.14f,.57f);
Box(leather,1.42f,1.19f,-.08f,.77f,.49f,.065f);
Box(black,1.42f,1.19f,-.12f,.67f,.4f,.02f);
foreach(float x in new[]{1.17f,1.67f}) Box(brass,x,.96f,-.665f,.085f,.09f,.03f);
Finish(sedan,"TokenCar");
var marker = GameObject.Find("Hook pickup marker").transform;
var launcher = token.GetComponentsInChildren<MeshRenderer>(true).Single(r=>r.name=="SM_Launcher");
var previousDisplay = marker.Find("Case launcher");
if (previousDisplay) Object.DestroyImmediate(previousDisplay.gameObject);
var display = Child(marker,"Case launcher");
display.position = new Vector3(13.42f,1.12f,.8f);
display.localScale = Vector3.one*2.4f;
display.localRotation = Quaternion.Euler(0,0,14);
var model = launcher.GetComponent<MeshFilter>().sharedMesh;
display.gameObject.AddComponent<MeshFilter>().sharedMesh = model;
display.gameObject.AddComponent<MeshRenderer>().sharedMaterials = launcher.sharedMaterials;
display.position -= display.TransformVector(model.bounds.center);

var truck = Child(root,"Military transport",new Vector3(151,.6f,.92f));
truck.localScale = Vector3.one*.77f;
Box(black,0,.63f,0,5.8f,.32f,1.68f);
Box(olive,-2.37f,1.08f,0,1.3f,.69f,1.52f);
Box(olive,-1.24f,1.23f,0,1.04f,.96f,1.85f);
Box(glass,-1.24f,1.95f,0,1.01f,.55f,1.72f);
Box(olive,-1.24f,2.26f,0,1.23f,.12f,1.94f);
Box(olive,-1.7f,1.96f,0,.09f,.58f,1.86f);
Box(olive,-.76f,1.96f,0,.09f,.58f,1.86f);
Box(dark,-3.04f,1.11f,0,.08f,.62f,1.47f);
Box(chrome,-3.04f,.66f,0,.12f,.15f,1.9f);
Disc(amber,-2.91f,1.19f,-.83f,.23f,.13f);
Box(olive,1.11f,1.07f,0,3.5f,.67f,1.95f);
Box(canvas,1.11f,1.85f,0,3.47f,1.22f,1.91f);
for(int i=0;i<6;i++)
{
    float x = -.55f+i*.66f;
    Box(olive,x,1.05f,-.99f,.09f,.68f,.05f);
    Box(olive,x,1.87f,-.963f,.044f,1.15f,.04f);
}
Box(red,-1.22f,1.18f,-.94f,.41f,.41f,.025f,45);
Box(chrome,-1.22f,1.18f,-.96f,.24f,.05f,.02f,45);
foreach(float x in new[]{-2.19f,.97f,2.06f})
{
    Wheel(x,.47f,-.94f);
    Wheel(x,.47f,.94f);
    Box(olive,x,.94f,0,1.06f,.1f,2.03f);
}
Finish(truck,"TransportTruck");
var gate = GameObject.Find("Shield Gate");
var shutter = GameObject.Find("PF_EscapeGate");
var gateBounds = gate.GetComponent<Renderer>().bounds;
gate.GetComponent<Renderer>().enabled = false;
var copy = Child(gate.transform,"Shield shutter");
var original = shutter.GetComponentInChildren<MeshRenderer>();
copy.gameObject.AddComponent<MeshFilter>().sharedMesh = original.GetComponent<MeshFilter>().sharedMesh;
var shutterRenderer = copy.gameObject.AddComponent<MeshRenderer>();
shutterRenderer.sharedMaterials = original.sharedMaterials;
var bounds = shutterRenderer.bounds;
copy.localScale = new Vector3(gateBounds.size.x/bounds.size.x,gateBounds.size.y/bounds.size.y,gateBounds.size.z/bounds.size.z);
copy.position += gateBounds.center-shutterRenderer.bounds.center;
var brick = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Shared/M_Kroskow_Brick.mat");
var stone = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Shared/M_Kroskow_Stone.mat");
foreach (string name in new[]{"Interior Lower Landing","Lower landing","Rooftop chimney cover","Upper street cover"})
{
    var block = GameObject.Find(name);
    var b = block.GetComponent<BoxCollider>().bounds;
    block.GetComponent<Renderer>().enabled = false;
    var parent = Child(root,name,b.center);
    bool landing = name.Contains("Landing") || name.Contains("landing");
    float lip = landing ? .12f : .09f;
    Box(brick,0,-lip*.5f,0,b.size.x-.04f,b.size.y-lip,b.size.z-.04f);
    Box(stone,0,b.extents.y-lip*.5f,0,b.size.x,lip,b.size.z);
    if(!landing) Box(stone,0,-b.extents.y+.06f,0,b.size.x,.12f,b.size.z);
    Finish(parent,name.Replace(" ",""));
}
var lamps = GameObject.Find("Kroskow Tunnel and Bridge").GetComponentsInChildren<MeshFilter>()
    .Single(f=>f.name=="M_Kroskow_Glass");
var lampBounds = lamps.GetComponent<Renderer>().bounds;
foreach(float x in lamps.sharedMesh.vertices.Select(v=>lamps.transform.TransformPoint(v).x)
    .GroupBy(x=>Mathf.RoundToInt(x)).Select(group=>group.Average()))
{
    var light = Child(root,"Tunnel lamp",new Vector3(x,lampBounds.center.y,lampBounds.min.z-.55f)).gameObject.AddComponent<Light>();
    light.type = LightType.Point;
    light.range = 2.6f;
    light.intensity = .85f;
    light.color = Tint("FFB467");
}
var covers = Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None)
    .Where(c=>c.name=="Opening Cover" || c.name=="Street Cover" || c.name=="Checkpoint Street Cover");
foreach(var cover in covers)
{
    var b = cover.bounds;
    cover.GetComponent<Renderer>().enabled = false;
    var parent = Child(root,cover.name,b.center-Vector3.up*.64f);
    if (b.center.x < 20)
    {
        Box(wood,0,.63f,0,.72f,1.25f,2.94f);
        foreach(float x in new[]{-.31f,.31f}) Box(leather,x,.64f,-1.48f,.08f,1.28f,.04f);
        foreach(float y in new[]{.12f,.64f,1.2f}) Box(leather,0,y,-1.48f,.72f,.07f,.04f);
        Box(leather,0,.35f,-1.49f,.82f,.08f,.04f,34);
        Box(leather,0,.93f,-1.49f,.82f,.08f,.04f,-34);
        Finish(parent,"EvacuationCrates");
    }
    else
    {
        Box(canvas,0,.59f,0,.66f,1.17f,2.9f);
        for(int row=0;row<6;row++)
        for(int i=0;i<5;i++)
            Round(row%2==0?canvas:olive,0,   .12f+row*.208f,-1.16f+i*.58f,.74f,.24f,.66f);
        Finish(parent,"Sandbags");
    }
}
foreach(string prefix in new[]{"Street","Boss"})
{
    var ground = GameObject.Find(prefix+" Checkpoint Marker");
    ground.GetComponent<Renderer>().enabled = false;
    var stand = Child(root,prefix+" lantern",ground.transform.position+new Vector3(.59f,-.03f,.84f));
    Box(dark,0,.36f,0,.13f,.72f,.13f);
    Box(dark,0,.08f,0,.44f,.16f,.42f);
    Box(brass,0,.75f,0,.44f,.12f,.4f);
    Box(brass,0,1.18f,0,.44f,.1f,.4f);
    Box(brass,0,1.28f,0,.22f,.13f,.22f);
    foreach(float x in new[]{-.18f,.18f})
    {
        Box(brass,x,.98f,-.16f,.04f,.39f,.04f);
        Box(brass,x,1.37f,0,.025f,.17f,.025f);
    }
    Box(brass,0,1.45f,0,.38f,.025f,.025f);
    Disc(brass,0,.72f,-.22f,.21f,.04f);
    Disc(dark,0,.72f,-.25f,.15f,.02f);
    Box(amber,0,.72f,-.27f,.02f,.12f,.02f,32);
    Finish(stand,"LanternFrame");
    Box(glass,0,.96f,0,.32f,.34f,.29f);
    var pane = Finish(stand,"LanternGlass");
    var glow = Child(stand,"Warm pool",new Vector3(0,1,-.3f)).gameObject.AddComponent<Light>();
    glow.type = LightType.Point;
    glow.range = 3f;
    glow.color = Tint("FFC477");
    glow.enabled = false;
    var lantern = stand.gameObject.AddComponent<CheckpointLantern>();
    Set(lantern,"token",token.GetComponent<TokenHealth>());
    Set(lantern,"zone",GameObject.Find(prefix+" Checkpoint Trigger").GetComponent<RetryZone>());
    Set(lantern,"glow",glow);
    Set(lantern,"glass",pane);
    Set(lantern,"lit",amber);
}

var distance = Paint("Distance","FFFFFF",0,true);
distance.shader = Shader.Find("CaveOfGold/Distance");
var backdrop = root.gameObject.AddComponent<KroskowBackdrop>();
Set(backdrop,"view",view);
var settings = new SerializedObject(backdrop);
settings.FindProperty("origin").vector3Value = view.transform.position;
settings.ApplyModifiedPropertiesWithoutUndo();
var sky = Child(root,"far");
var mid = Child(root,"middle");
var near = Child(root,"near");
var points = new List<Vector3>();
var colors = new List<Color>();
var triangles = new List<int>();
void Face(Color color, params Vector3[] vertices)
{
    int first = points.Count;
    points.AddRange(vertices);
    foreach(var v in vertices) colors.Add(color);
    for(int i=2;i<vertices.Length;i++) triangles.AddRange(new[]{first,first+i-1,first+i});
}
void Panel(Color color,float x,float y,float z,float width,float height)
{
    Face(color,new Vector3(x,y,z),new Vector3(x+width,y,z),
        new Vector3(x+width,y+height,z),new Vector3(x,y+height,z));
}
void Band(Transform parent,string name)
{
    var mesh = new Mesh {indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
    mesh.SetVertices(points);
    mesh.SetColors(colors);
    mesh.SetTriangles(triangles,0);
    var layer = Child(parent,name);
    float drop = parent == sky ? 6.4f : parent == mid ? 4.5f : 3.2f;
    if(name == "ClockTowers" || name == "Fortress") drop += 1.8f;
    layer.localPosition = Vector3.down*drop;
    layer.gameObject.AddComponent<MeshFilter>().sharedMesh = Save(mesh,name);
    var renderer = layer.gameObject.AddComponent<MeshRenderer>();
    renderer.sharedMaterial = distance;
    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    points.Clear();
    triangles.Clear();
    colors.Clear();
}
var random = new System.Random(471);
float Jitter() => (float)random.NextDouble();
Set(backdrop,"far",sky);
Panel(Tint("ADBBC5").linear,-30,-10,23,340,22);
Panel(Tint("ADBBC5").linear,-30,12,23,340,15);
colors[colors.Count-1] = colors[colors.Count-2] = Tint("394F70").linear;
for(int i=0;i<55;i++)
{
    float x = i*6-28;
    float y = 11+Jitter()*5;
    var haze = Tint("93A7BD").linear;
    Face(haze,new Vector3(x-6,y,22),new Vector3(x+10,y,22),
        new Vector3(x+4,y+.55f,22),new Vector3(x-2,y+.68f,22));
    colors[colors.Count-1] = colors[colors.Count-2] = Tint("697E99").linear;
}
void Hills(Transform parent,float z,float end,float height,string hex)
{
    var color = Tint(hex).linear;
    float previous = height;
    for(float x=-28;x<end;x+=3)
    {
        float next = height+Mathf.Sin(x*.18f)*1.3f+Jitter()*.8f;
        Face(color,new Vector3(x,-14,z),new Vector3(x+3,-14,z),
            new Vector3(x+3,next,z),new Vector3(x,previous,z));
        colors[colors.Count-1] = colors[colors.Count-2] = color*.8f;
        previous = next;
    }
}
Hills(sky,20,300,10.8f,"8398AC");
Band(sky,"CloudsAndHills");
Set(backdrop,"middle",mid);
Set(backdrop,"near",near);
void Town(Transform parent,float z,float factor,float height,string wall,string tile)
{
    var masonry = Tint(wall).linear;
    var roof = Tint(tile).linear;
    for(float x=-20;x<240*factor;)
    {
        float width = 3.1f+Jitter()*3.7f;
        float top = height+Jitter()*1.5f;
        float ridge = top+.8f+Jitter()*.9f;
        float back = z+Jitter()*.5f;
        Panel(masonry,x,-9,back,width+.04f,top+9);
        colors[colors.Count-4] = colors[colors.Count-3] = Tint("253849").linear;
        Panel(roof,x-.12f,top-.14f,back-.05f,width+.24f,.22f);
        Face(roof,new Vector3(x-.1f,top,back),new Vector3(x+width+.1f,top,back),
            new Vector3(x+width*.73f,ridge,back),new Vector3(x+width*.27f,ridge,back));
        Panel(roof,x+width*.68f,ridge-.8f,back+.02f,.46f,1.45f);
        Panel(roof,x+width*.68f-.06f,ridge+.55f,back+.02f,.58f,.12f);
        for(float y=top-1.4f;y>top-5.6f;y-=1.86f)
        for(float w=.47f;w<width-.5f;w+=1.15f)
        {
            Panel(roof,x+w,y,back-.04f,.55f,.88f);
            Panel(roof,x+w-.08f,y-.055f,back-.04f,.71f,.06f);
            if(Jitter()<.13f) Panel(Tint("D9B178").linear,x+w+.08f,y+.1f,back-.06f,.38f,.68f);
            Panel(masonry,x+w+.23f,y,back-.08f,.06f,.88f);
        }
        x+=width;
    }
    Band(parent,parent.name+"Town");
}
void Forest(Transform parent,float z,float factor,float height,string hex)
{
    var green = Tint(hex).linear;
    for(float x=228*factor;x<302*factor;x+=.46f)
    {
        float baseY = height+Mathf.Sin(x*.24f)*.75f;
        float top = baseY+Jitter()*3.4f;
        float depth = z+Jitter()*.7f;
        green = Tint(hex).linear*(.9f+.15f*Jitter());
        Panel(green,x-.08f,-10,depth,.16f,top+8f);
        for(int i=0;i<4;i++)
        {
            float y = top-i*.79f;
            float width = .35f+i*.15f;
            Face(green,new Vector3(x-width,y-1.4f,depth),new Vector3(x+width,y-1.4f,depth),
                new Vector3(x,y,depth));
        }
        Panel(green,x,-10,depth+.8f,.48f,baseY+9.5f);
        colors[colors.Count-4] = colors[colors.Count-3] = Tint("1D3444").linear;
    }
    Band(parent,parent.name+"Forest");
}
Town(mid,15,.7f,6.3f,"758A9C","5E7389");
Town(near,10,.4f,4.1f,"536A7D","354C63");
Forest(mid,15,.7f,6.5f,"607C81");
Forest(near,10,.4f,3.4f,"354F56");
var blue = Tint("455B73").linear;
var slate = Tint("60758B").linear;
foreach(float x in new[]{5f,23f,86f,144f})
{
    Panel(slate,x-1.45f,5,13,2.9f,7.3f);
    Panel(blue,x-1.65f,12.1f,12.9f,3.3f,.3f);
    Panel(blue,x-1.55f,9.6f,12.9f,3.1f,.22f);
    Face(blue,new Vector3(x-1.6f,12.4f,13),new Vector3(x+1.6f,12.4f,13),new Vector3(x,15.6f,13));
    Panel(blue,x-.05f,15.5f,13,.1f,.75f);
    for(int i=0;i<32;i++)
    {
        Vector3 center = new Vector3(x,10.98f,12.8f);
        Vector3 Radial(int n) => new Vector3(Mathf.Cos(n*Mathf.PI/16),Mathf.Sin(n*Mathf.PI/16),0);
        Face(Tint("F4D49B").linear,center,center+Radial(i),center+Radial(i+1));
        if(i%4==0) Face(blue,center+Radial(i)*.8f-Vector3.forward*.03f,
            center+Radial(i)*.96f-Vector3.forward*.03f,center+Radial(i+1)*.9f-Vector3.forward*.03f);
    }
    Panel(blue,x-.06f,10.98f,12.72f,.12f,.74f);
    Panel(blue,x-.58f,10.92f,12.72f,.64f,.12f);
}
Band(mid,"ClockTowers");
foreach(float x in new[]{37f,114f,195f,239f})
{
    Panel(slate,x-5,6,18,10,5.4f);
    for(int i=0;i<12;i++) Panel(slate,x-5+i*.82f,11.4f,18,.44f,.5f);
    foreach(float dx in new[]{-4.7f,0f,4.7f})
    {
        float top = dx==0 ? 14.2f : 12.8f;
        Panel(blue,x+dx-1,9,17.9f,2,top-9);
        Face(blue,new Vector3(x+dx-1.15f,top,17.9f),new Vector3(x+dx+1.15f,top,17.9f),
            new Vector3(x+dx,top+2,17.9f));
        Panel(Tint("D2A354").linear,x+dx-.14f,top-1.2f,17.8f,.28f,.69f);
    }
}
Band(sky,"Fortress");
RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
RenderSettings.ambientSkyColor = Tint("95AEC9");
RenderSettings.ambientEquatorColor = Tint("8294A9");
RenderSettings.ambientGroundColor = Tint("665D59");
RenderSettings.fog = true;
RenderSettings.fogMode = FogMode.Linear;
RenderSettings.fogStartDistance = 13f;
RenderSettings.fogEndDistance = 37f;
RenderSettings.fogColor = Tint("91A8B8");
var sun = GameObject.Find("Directional Light").GetComponent<Light>();
sun.color = Tint("D7E3FF");
sun.intensity = 1.04f;
sun.shadows = LightShadows.None;
sun.shadowStrength = 1f;
AssetDatabase.SaveAssets();
EditorSceneManager.MarkSceneDirty(scene);
return "Review before saving. "+root.GetComponentsInChildren<Renderer>().Length+" renderers.";
