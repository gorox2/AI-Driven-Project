using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.Linq;
using System.Collections.Generic;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
const string folder = "Assets/Art/Environments/Kroskow/";
const string rootName = "Kroskow Tunnel and Bridge";
if (scene.name != "Kroskow" || scene.isDirty || EditorApplication.isPlaying)
    throw new Exception("Use clean Kroskow Edit Mode.");

var prior = GameObject.Find(rootName);
var gate = GameObject.Find("Minigun-locked escape gate");
var oldDoor = gate.transform.Find("PF_EscapeGate");
var original = scene.GetRootGameObjects().Where(o => o != prior)
    .SelectMany(o => o.GetComponentsInChildren<Renderer>(true))
    .Where(r => !oldDoor || !r.transform.IsChildOf(oldDoor)).ToArray();
var hidden = new HashSet<Renderer>();
Bounds Replace(string name)
{
    var source = original.Single(r => r.name == name);
    hidden.Add(source);
    return source.bounds;
}

var floor = Replace("Service tunnel floor");
var ceiling = Replace("Main service roof and tunnel ceiling");
var wall = Replace("Tunnel back wall");
var entrance = Replace("Tunnel entrance pier");
var exit = Replace("Tunnel exit pier");
var crates = Replace("Secret tunnel foreground crates");
var bay = Replace("Recessed future pickup bay");
var deck = Replace("Boss arena and exit street");
var ledge = Replace("Service firing ledge");
var support = Replace("Ledge rear support");
var cover = Replace("Arena cover block");
var shutter = Replace(gate.name);
var lintel = Replace("Escape gate overhead wall");
var pier = Replace("Escape frame rear pier");
var marker = Replace("Escape ending marker");
Replace("Arena rear masonry");
Replace("Town end boundary");
var anchors = original.Where(r => r.name == "Anchor crossbar" && r.bounds.center.x > deck.min.x)
    .Select(r => r.bounds).ToArray();
if (anchors.Length != 2) throw new Exception("Check bridge anchors.");

Material Shared(string name) => AssetDatabase.LoadAssetAtPath<Material>(
    "Assets/Art/Environments/Shared/M_Kroskow_" + name + ".mat");
var brick = Shared("Brick");
var stone = Shared("Stone");
var timber = Shared("Shutter");
var dark = Shared("Recess");
var trim = Shared("Trim");
var glass = Shared("Glass");
var steel = AssetDatabase.LoadAssetAtPath<Material>(folder+"M_BridgeSteel.mat");
if (!steel)
{
    steel = new Material(dark);
    steel.color = new Color(.25f, .32f, .34f);
    steel.SetFloat("_Smoothness", .28f);
    AssetDatabase.CreateAsset(steel, folder+"M_BridgeSteel.mat");
}

var root = new GameObject(rootName);
var sections = new List<GameObject>();
var parts = new Dictionary<Material,List<CombineInstance>>();
var temporary = new List<Mesh>();
var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
Vector3 origin = Vector3.zero;
void Add(Material material, Mesh mesh, Matrix4x4 matrix)
{
    if (!parts.ContainsKey(material)) parts.Add(material, new List<CombineInstance>());
    parts[material].Add(new CombineInstance { mesh = mesh, transform = matrix });
}

void Box(Material material, Vector3 center, Vector3 size, Quaternion rotation)
{
    var shape = cube;
    if (material == stone || material == timber)
    {
        shape = Object.Instantiate(cube);
        temporary.Add(shape);
        var uv = shape.uv;
        var normals = shape.normals;
        for (int i=0; i<uv.Length; i++)
        {
            var normal = normals[i];
            float u = Mathf.Abs(normal.x)>.5f ? size.z : size.x;
            float v = Mathf.Abs(normal.y)>.5f ? size.z : size.y;
            uv[i] = Vector2.Scale(uv[i],new Vector2(u,v)/2);
        }
        shape.uv = uv;
    }
    Add(material, shape, Matrix4x4.TRS(center-origin, rotation, size));
}

void Block(Material material, float x, float y, float z, float width, float height, float depth)
{
    Box(material, new Vector3(x,y,z), new Vector3(width,height,depth), Quaternion.identity);
}

void Beam(Material material, Vector3 start, Vector3 end, float width, float depth)
{
    var delta = end-start;
    Box(material, (start+end)/2, new Vector3(delta.magnitude,width,depth),
        Quaternion.FromToRotation(Vector3.right,delta));
}

var faces = new Dictionary<Material,(List<Vector3> vertices,List<Vector2> uv,List<int> indices)>();
void Surface(Material material, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 uv, Vector2 scale)
{
    if (!faces.ContainsKey(material))
        faces.Add(material, (new List<Vector3>(),new List<Vector2>(),new List<int>()));
    var batch = faces[material];
    int startIndex = batch.vertices.Count;
    batch.vertices.AddRange(new[]{a-origin,b-origin,c-origin,d-origin});
    batch.uv.AddRange(new[]{uv,uv+Vector2.right*scale.x,uv+scale,uv+Vector2.up*scale.y});
    batch.indices.AddRange(new[]{startIndex,startIndex+2,startIndex+1,startIndex,startIndex+3,startIndex+2});
}

void Strip(string kit, string module, Bounds bounds)
{
    var source = AssetDatabase.LoadAssetAtPath<GameObject>(folder+"PF_"+kit+".prefab")
        .transform.Find("SM_"+module);
    var filter = source.GetComponent<MeshFilter>();
    var renderer = source.GetComponent<MeshRenderer>();
    for (int i=0; i<Mathf.CeilToInt(bounds.size.x); i++)
    {
        float width = Mathf.Min(1,bounds.size.x-i);
        var position = new Vector3(bounds.min.x+i,bounds.max.y,bounds.min.z);
        var matrix = Matrix4x4.TRS(position-origin,source.localRotation,
            new Vector3(width,bounds.size.z/3,bounds.size.y/.5f));
        for (int j=0; j<filter.sharedMesh.subMeshCount; j++)
        {
            var material = renderer.sharedMaterials[j];
            Add(material,filter.sharedMesh,matrix);
            var instances = parts[material];
            var instance = instances.Last();
            instance.subMeshIndex = j;
            instances[instances.Count-1] = instance;
        }
    }
}

void Finish(string name, Transform parent)
{
    foreach (var group in faces)
    {
        var mesh = new Mesh();
        temporary.Add(mesh);
        mesh.SetVertices(group.Value.vertices);
        mesh.SetUVs(0,group.Value.uv);
        mesh.SetTriangles(group.Value.indices,0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        Add(group.Key,mesh,Matrix4x4.identity);
    }
    faces.Clear();
    var section = new GameObject("PF_"+name);
    string stem = "SM_"+name;
    string path = folder+stem+".asset";
    var saved = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToArray();
    bool first = saved.Length == 0;
    foreach (var group in parts)
    {
        var meshName = group.Key.name;
        var piece = new Mesh { name = first || group.Key == parts.Keys.First() ? stem : meshName };
        piece.indexFormat = group.Value.Sum(p=>p.mesh.vertexCount)>65535
            ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        piece.CombineMeshes(group.Value.ToArray());
        var existing = saved.SingleOrDefault(m=>m.name == piece.name);
        if (existing)
        {
            EditorUtility.CopySerialized(piece,existing);
            Object.DestroyImmediate(piece);
            piece = existing;
        }
        else if (first)
        {
            AssetDatabase.CreateAsset(piece,path);
            first = false;
        }
        else AssetDatabase.AddObjectToAsset(piece,path);
        var child = new GameObject(meshName);
        child.transform.SetParent(section.transform,false);
        child.AddComponent<MeshFilter>().sharedMesh = piece;
        child.AddComponent<MeshRenderer>().sharedMaterial = group.Key;
    }
    AssetDatabase.SaveAssets();
    var prefab = PrefabUtility.SaveAsPrefabAsset(section,folder+section.name+".prefab");
    Object.DestroyImmediate(section);
    var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
    instance.transform.position = origin;
    instance.transform.SetParent(parent,true);
    sections.Add(instance);
    parts.Clear();
    foreach (var piece in temporary) Object.DestroyImmediate(piece);
    temporary.Clear();
}

origin = new Vector3(floor.min.x,floor.max.y,0);
Strip("Facade_A","Street",floor);
var cutaway = ceiling;
cutaway.SetMinMax(new Vector3(ceiling.min.x,ceiling.min.y,.22f),ceiling.max);
Strip("FirstRoof","Landing",cutaway);
float baseY = floor.max.y;
float crown = ceiling.min.y;
float back = wall.min.z;
const float radius = .95f;
float spring = crown-radius;
float length = floor.size.x;
float left = floor.min.x;
float right = floor.max.x;
// Lay staggered courses along the rear wall and around the vault.
float rise = spring-baseY;
float arcLength = radius*Mathf.PI/2;
float run = rise+arcLength;
int rows = Mathf.CeilToInt(run/.115f);
int columns = Mathf.CeilToInt(length/.34f);
float pitchX = length/columns;
Vector3 CoursePoint(float x, float distance, float inset)
{
    if (distance <= rise) return new Vector3(x,baseY+distance,back+inset);
    float angle = (distance-rise)/radius;
    return new Vector3(x,spring+(radius+inset)*Mathf.Sin(angle),
        back-radius+(radius+inset)*Mathf.Cos(angle));
}

void CourseFace(Material material, float x0, float x1, float d0, float d1, float inset)
{
    Surface(material,CoursePoint(x0,d0,inset),CoursePoint(x1,d0,inset),
        CoursePoint(x1,d1,inset),CoursePoint(x0,d1,inset),
        new Vector2((x0-left)/3,d0/3),new Vector2((x1-x0)/3,(d1-d0)/3));
}
for (int row=0; row<rows; row++)
{
    float d0 = row*run/rows;
    float d1 = (row+1)*run/rows;
    CourseFace(trim,left,right,d0,d1,.02f);
    for (int col=0; col<=columns; col++)
    {
        float x = left+(col-(row%2)*.5f)*pitchX;
        float x0 = Mathf.Max(left,x+.007f);
        float x1 = Mathf.Min(right,x+pitchX-.007f);
        if (x1>x0) CourseFace(brick,x0,x1,d0+.006f,d1-.006f,0);
    }
}
Block(stone,(left+right)/2,baseY+.11f,back-.05f,length,.22f,.1f);
Block(stone,(left+right)/2,crown+.14f,back-.25f,length,.28f,.5f);
Block(stone,(ceiling.max.x+right)/2,crown+.14f,.25f,right-ceiling.max.x,.28f,1.5f);
Block(stone,ceiling.center.x,crown+.06f,cutaway.min.z-.05f,ceiling.size.x,.12f,.1f);
foreach (var portal in new[]{entrance,exit})
{
    float depth = portal.min.z-cutaway.min.z+.05f;
    Block(stone,portal.center.x,portal.center.y,portal.min.z-depth/2,portal.size.x,portal.size.y,depth);
    float sign = Mathf.Sign(floor.center.x-portal.center.x);
    float edge = portal.center.x+sign*portal.extents.x;
    for (int i=0; i<6; i++)
    {
        float angle = (i+.5f)*Mathf.PI/12;
        Box(stone,new Vector3(edge+sign*.95f*(1-Mathf.Cos(angle)),crown-.95f+.95f*Mathf.Sin(angle),cutaway.min.z-.16f),
            new Vector3(.27f,.24f,.22f),Quaternion.Euler(0,0,-sign*angle*Mathf.Rad2Deg));
    }

    Block(stone,portal.center.x,portal.center.y,cutaway.min.z-.16f,portal.size.x,portal.size.y,.22f);
    // Fill the spandrel behind the curved stones, up to the underside of the landing.
    for (int i=0; i<6; i++)
    {
        Vector3 Point(int index)
        {
            float angle = index*Mathf.PI/12;
            return new Vector3(edge+sign*radius*(1-Mathf.Cos(angle)),
                spring+radius*Mathf.Sin(angle)-.025f,cutaway.min.z-.08f);
        }
        var p = Point(i);
        var q = Point(i+1);
        if (sign<0) (p,q) = (q,p);
        Surface(stone,p,q,new Vector3(q.x,crown,q.z),new Vector3(p.x,crown,p.z),
            new Vector2(p.x/2,p.y/2),new Vector2((q.x-p.x)/2,(crown-p.y)/2));
    }
    Block(stone,portal.center.x,spring,cutaway.min.z-.16f,portal.size.x+.12f,.16f,.26f);
    Block(stone,portal.center.x,baseY+.18f,cutaway.min.z-.16f,portal.size.x+.12f,.16f,.26f);
    foreach (float y in new[]{baseY+.18f,spring})
        Block(stone,portal.center.x,y,portal.min.z-.13f,portal.size.x+.12f,.16f,.26f);
}
var pipe = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
Add(trim,pipe,Matrix4x4.TRS(new Vector3((left+right)/2,spring-.16f,back-.1f)-origin,
    Quaternion.Euler(0,0,90),new Vector3(.12f,length/2,.12f)));
Block(dark,(left+right)/2,spring-.32f,back-.04f,length,.035f,.04f);
int lamps = Mathf.Max(1,Mathf.RoundToInt(length/4));
for (int i=0; i<lamps; i++)
{
    float x = left+(i+.5f)*length/lamps;
    Block(dark,x,spring-.58f,back-.11f,.32f,.44f,.16f);
    Block(glass,x,spring-.58f,back-.21f,.22f,.31f,.08f);
    Block(trim,x,spring-.58f,back-.26f,.025f,.32f,.025f);
    Block(trim,x,spring-.78f,back-.18f,.32f,.045f,.22f);
    Block(trim,x,spring-.36f,back-.18f,.4f,.08f,.26f);
}
Block(stone,bay.center.x,bay.center.y,bay.center.z,bay.size.x,bay.size.y,bay.size.z);
Block(trim,bay.center.x,bay.max.y-.025f,bay.min.z-.02f,bay.size.x,.05f,.04f);
for (int i=0; i<2; i++)
{
    float x = crates.min.x+(i+.5f)*crates.size.x/2;
    Block(timber,x,crates.center.y,crates.center.z,crates.size.x/2-.02f,crates.size.y,crates.size.z);
    foreach (float y in new[]{crates.min.y+.07f,crates.max.y-.07f})
        Block(trim,x,y,crates.min.z-.02f,crates.size.x/2-.02f,.1f,.04f);
}
Finish("BrickTunnel",root.transform);

origin = new Vector3(deck.min.x,deck.max.y,0);
Block(stone,deck.center.x,deck.center.y,deck.center.z,deck.size.x,deck.size.y,deck.size.z);
Block(steel,deck.center.x,deck.min.y+.16f,deck.min.z-.035f,deck.size.x,.32f,.07f);
Block(steel,marker.center.x,marker.center.y,marker.center.z,marker.size.x,marker.size.y,marker.size.z);
foreach (float x in new[]{marker.min.x+.12f,marker.max.x-.12f})
    Block(dark,x,marker.center.y,marker.center.z,.09f,marker.size.y+.01f,marker.size.z);
Block(dark,deck.center.x,deck.min.y+.35f,deck.min.z-.045f,deck.size.x,.06f,.09f);
float start = deck.min.x;
float end = deck.max.x;
float top = anchors.Max(r=>r.max.y)+.8f;
float rail = deck.max.y+.84f;
float rear = deck.max.z+.38f;
float front = deck.min.z-.14f;
float beamY = deck.min.y-.24f;
int spans = Mathf.CeilToInt((end-start)/4.5f);
float span = (end-start)/spans;
foreach (float z in new[]{rear,front})
{
    Block(steel,deck.center.x,beamY,z,deck.size.x,.46f,.22f);
    Block(dark,deck.center.x,beamY-.25f,z,deck.size.x,.08f,.34f);
}
Block(steel,deck.center.x,top,rear,deck.size.x,.34f,.32f);
Block(steel,deck.center.x,top,front,deck.size.x,.34f,.32f);
Block(steel,deck.center.x,rail,rear,deck.size.x,.1f,.14f);
Block(steel,deck.center.x,deck.max.y-.06f,rear,deck.size.x,.12f,.16f);
Block(steel,deck.center.x,deck.max.y-.1f,(rear+deck.max.z)/2,deck.size.x,.2f,rear-deck.max.z);
for (int i=0; i<=spans; i++)
{
    float x = start+i*span;
    Block(steel,x,(top+beamY)/2,rear,.31f,top-beamY,.32f);
    Block(steel,x,top,(front+rear)/2,.26f,.3f,rear-front);
    Block(steel,x,beamY,(front+rear)/2,.26f,.38f,rear-front);
    Block(dark,x,rail-.42f,rear-.18f,.1f,.84f,.14f);
    Block(dark,x,beamY+.15f,rear-.17f,.62f,.61f,.08f);
    Block(dark,x,top-.12f,rear-.17f,.62f,.6f,.08f);
    Block(steel,x,deck.min.y+.16f,deck.min.z-.08f,.28f,.34f,.07f);
    foreach (float y in new[]{beamY-.1f,beamY+.1f})
        foreach (float offset in new[]{-.08f,.08f})
            Block(dark,x+offset,y,front-.12f,.05f,.05f,.04f);
    if (i%3==0 || i==spans)
        Block(stone,x,beamY-4.5f,0,1.5f,8.5f,3.2f);
    if (i==spans) break;
    float next = x+span;
    var low = new Vector3(x,beamY,rear);
    var high = new Vector3(next,top,rear);
    Beam(steel,i%2==0 ? low : new Vector3(x,top,rear),
        i%2==0 ? high : new Vector3(next,beamY,rear),.24f,.22f);
    Beam(steel,new Vector3(x,top,front),high,.14f,.14f);
    for (int j=1; j<4; j++)
        Block(steel,x+j*span/4,rail-.48f,rear,.06f,.96f,.08f);
}
foreach (var anchor in anchors)
{
    Block(steel,anchor.center.x,(anchor.center.y+top)/2,anchor.center.z,.18f,top-anchor.center.y,.18f);
    Block(steel,anchor.center.x,top,(front+rear)/2,.25f,.26f,rear-front);
}
Block(stone,ledge.center.x,ledge.center.y,0,ledge.size.x,ledge.size.y,ledge.size.z);
Block(steel,ledge.center.x,ledge.min.y+.13f,ledge.min.z-.04f,ledge.size.x,.26f,.08f);
Block(steel,ledge.center.x,ledge.max.y-.035f,ledge.min.z-.035f,ledge.size.x,.07f,.07f);
Block(dark,ledge.center.x,ledge.min.y+.06f,ledge.min.z-.09f,ledge.size.x,.09f,.08f);
for (int i=0; i<5; i++)
    Block(steel,ledge.min.x+i*ledge.size.x/4,ledge.max.y+.37f,ledge.max.z,.06f,.74f,.06f);
Block(steel,ledge.center.x,ledge.max.y+.74f,ledge.max.z,ledge.size.x,.07f,.08f);
Block(steel,support.center.x,support.center.y,support.center.z,support.size.x,support.size.y,support.size.z);
foreach (float x in new[]{ledge.min.x+.3f,ledge.max.x-.3f})
    Box(steel,new Vector3(x,(ledge.min.y+deck.max.y)/2,.1f),
        new Vector3(.2f,.2f,Vector3.Distance(new Vector3(0,ledge.min.y,-1.3f),new Vector3(0,deck.max.y,1.5f))),
        Quaternion.FromToRotation(Vector3.forward,new Vector3(0,deck.max.y-ledge.min.y,2.8f)));
Block(stone,cover.center.x,cover.center.y-.08f,0,cover.size.x,cover.size.y-.16f,cover.size.z);
Block(stone,cover.center.x,cover.max.y-.08f,0,cover.size.x,.16f,cover.size.z);
foreach (float x in new[]{cover.min.x+.07f,cover.max.x-.07f})
    Block(steel,x,cover.center.y,cover.min.z-.016f,.14f,cover.size.y,.032f);
Block(dark,cover.center.x,cover.max.y-.16f,cover.min.z-.02f,cover.size.x-.28f,.035f,.04f);
Block(stone,pier.center.x,pier.center.y,pier.center.z,pier.size.x,pier.size.y,pier.size.z);
Block(stone,lintel.center.x,lintel.center.y,0,lintel.size.x,lintel.size.y,lintel.size.z);
Block(steel,lintel.center.x,lintel.center.y,lintel.min.z-.04f,lintel.size.x,.95f,.08f);
Block(dark,lintel.center.x,lintel.min.y+.64f,lintel.min.z-.05f,lintel.size.x+.15f,.22f,.1f);
Block(steel,lintel.center.x,lintel.min.y+.24f,0,lintel.size.x+.18f,.48f,lintel.size.z+.18f);
Block(steel,lintel.center.x,lintel.min.y+.24f,lintel.min.z-.1f,lintel.size.x+.3f,.28f,.08f);
Finish("Bridge",root.transform);

origin = shutter.center;
int slats = Mathf.CeilToInt(shutter.size.y/.2f);
float pitch = shutter.size.y/slats;
for (int i=0; i<slats; i++)
    Block(steel,origin.x,shutter.min.y+(i+.5f)*pitch,origin.z,shutter.size.x,pitch,shutter.size.z);
for (int i=1; i<slats; i++)
    Block(dark,origin.x,shutter.min.y+i*pitch,shutter.min.z-.01f,shutter.size.x,.025f,.02f);
foreach (float x in new[]{shutter.min.x+.06f,shutter.max.x-.06f})
    Block(dark,x,origin.y,shutter.min.z-.03f,.12f,shutter.size.y,.06f);
Finish("EscapeGate",gate.transform);
if (prior) Object.DestroyImmediate(prior);
if (oldDoor) Object.DestroyImmediate(oldDoor.gameObject);
foreach (var renderer in hidden) renderer.enabled = false;
AssetDatabase.SaveAssets();
EditorSceneManager.MarkSceneDirty(scene);
return string.Join("\n",sections.Select(s=>s.name+" "+s.GetComponentsInChildren<Renderer>().Length))+
    "\nHidden "+hidden.Count+" renderers. Review before saving.";
