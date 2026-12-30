using UnityEngine;
using CaveOfGold;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using System.Linq;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.name!="Kroskow" || EditorApplication.isPlaying || scene.isDirty)
    throw new Exception("Use clean Kroskow Edit Mode.");
const string folder="Assets/Art/Environments/Kroskow/";
var root=GameObject.Find("Kroskow Presentation").transform;
var town=GameObject.Find("Kroskow Town").transform;
// Keep the developer's placement and lights when refreshing the presentation.
if(!town.Find("Token's starting building"))
{
    var residence=town.Cast<Transform>().First(t=>t.name=="Residential" && t.position.x<0);
    var entrance=new GameObject("Token's starting building").transform;
    entrance.SetParent(town,false);
    entrance.position=new Vector3(-5.51f,0,-1.39f);

    void EntrancePart(string name,Vector3 position,bool side=false)
    {
        var source=residence.Cast<Transform>().First(t=>t.name=="SM_"+name &&
            (name!="Wall" || t.localEulerAngles.y>150));
        var part=Object.Instantiate(source.gameObject,entrance).transform;
        part.name=source.name;
        part.localPosition=position;
        if(side)
        {
            part.localRotation=Quaternion.Euler(0,-90,0)*source.localRotation;
            part.localScale=Vector3.Scale(source.localScale,new Vector3(.8f,1,1));
        }
    }
    // The side entrance faces Token's spawn.
    EntrancePart("DoorBay",Vector3.zero,true);
    EntrancePart("Door",new Vector3(0,0,.72f),true);
    EntrancePart("WindowBay",new Vector3(0,3,0),true);
    EntrancePart("Window",new Vector3(0,4,.752f),true);
    for(int i=0;i<3;i++) EntrancePart("Wall",new Vector3(0,6,i*.8f),true);
    for(int i=0;i<7;i++) EntrancePart("CornerStone",new Vector3(-.4f,i,0));
    for(int i=0;i<2;i++)
    {
        EntrancePart("WindowBay",new Vector3(-3-i*3,0,0));
        EntrancePart("Window",new Vector3(-2.06f-i*3,1,0));
        EntrancePart("WindowBay",new Vector3(-3-i*3,3,0));
        EntrancePart("Window",new Vector3(-2.06f-i*3,4,0));
    }
    for(int i=1;i<=6;i++)
    {
        EntrancePart("Wall",new Vector3(-i,6,0));
        EntrancePart("Cornice",new Vector3(-i,7,0));
        EntrancePart("Parapet",new Vector3(-i,7,0));
        EntrancePart("Roof",new Vector3(-i,7.4f,.35f));
    }
    EntrancePart("Gable",new Vector3(-.18f,7.4f,.35f));
    EntrancePart("RoofSide",new Vector3(-.18f,7,.35f));
    EntrancePart("RoofSide",new Vector3(-.18f,7,1.35f));
    foreach(float height in new[]{5f,1.9f})
    {
        var lamp=new GameObject("Warm accent").AddComponent<Light>();
        lamp.transform.SetParent(entrance,false);
        lamp.transform.localPosition=new Vector3(-1.5f,height,-.45f);
        lamp.type=LightType.Point;
        lamp.color=new Color(1f,.702f,.353f);
        lamp.intensity=1.2f;
        lamp.range=3.1f;
    }
}
var view=Camera.main;
var plane=Resources.GetBuiltinResource<Mesh>("Quad.fbx");
var valley=Shader.Find("CaveOfGold/Valley");
if(!valley || !valley.isSupported) throw new Exception("Missing valley shader.");
var textures=new[]{"Far","Mid","Near","RavineMid","RavineNear","Clock","Fortress"}
    .ToDictionary(name=>name,name=>AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"BG_Roof_"+name+".png"));
if(textures.Values.Any(t=>!t)) throw new Exception("Missing Cycles render.");
var old=root.Find("Roof accents");
if(old) Object.DestroyImmediate(old.gameObject);
var trim=new GameObject("Roof accents").transform;
trim.SetParent(root,false);
foreach(var name in new[]{"near","middle","far"})
{
    var layer=root.Find(name);
    foreach(Transform child in layer.Cast<Transform>().ToArray()) Object.DestroyImmediate(child.gameObject);
}
var oldVolume=root.Find("Blue hour");
if(oldVolume) Object.DestroyImmediate(oldVolume.gameObject);
var volume=new GameObject("Blue hour").AddComponent<Volume>();
volume.transform.SetParent(root,false);
volume.isGlobal=true;
var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(folder+"KroskowBlueHour.asset");
if(!profile)
{
    profile=ScriptableObject.CreateInstance<VolumeProfile>();
    AssetDatabase.CreateAsset(profile,folder+"KroskowBlueHour.asset");
}
volume.sharedProfile=profile;
T Override<T>() where T:VolumeComponent
{
    if(profile.TryGet<T>(out var item)) return item;
    item=profile.Add<T>(false);
    AssetDatabase.AddObjectToAsset(item,profile);
    return item;
}
var grade=Override<ColorAdjustments>();
grade.contrast.Override(12f);
grade.saturation.Override(2f);
grade.postExposure.Override(.28f);
var bloom=Override<Bloom>();
bloom.threshold.Override(1.05f);
bloom.intensity.Override(.23f);
bloom.scatter.Override(.56f);
var white=Override<WhiteBalance>();
white.temperature.Override(-2f);
var split=Override<ShadowsMidtonesHighlights>();
split.shadows.Override(new Vector4(.93f,.98f,1.08f,0));
split.highlights.Override(new Vector4(1.035f,1f,.95f,0));
foreach(var item in profile.components) EditorUtility.SetDirty(item);
EditorUtility.SetDirty(profile);
view.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing=true;
Material MaterialFor(string name,Shader shader)
{
    var path=folder+"M_"+name+".mat";
    var material=AssetDatabase.LoadAssetAtPath<Material>(path);
    if(!material)
    {
        material=new Material(shader);
        AssetDatabase.CreateAsset(material,path);
    }
    material.shader=shader;
    EditorUtility.SetDirty(material);
    return material;
}
void Band(string name,string parent,float factor,float vertical,float depth,float cameraX=46.6f)
{
    bool landmark=name=="Clock"||name=="Fortress";
    var material=MaterialFor("BG_"+name,valley);
    material.mainTexture=textures[name];
    if(landmark)
    {
        material.SetFloat("_Width",40);
        material.SetTexture("_Forest",textures[name]);
        material.SetFloat("_Transition",600);
    }
    else
    {
        material.SetFloat("_Width",512);
        material.SetTexture("_Forest",name=="Far"?textures[name]:textures["Ravine"+name]);
        material.SetFloat("_Transition",name=="Far"?600:(236f-46.6f)*factor);
    }
    material.renderQueue=3000+(int)(32-depth);
    var item=new GameObject(name).transform;
    item.SetParent(root.Find(parent),false);
    item.localPosition=new Vector3(cameraX*factor,9.22f-3.7f*vertical,-9.14f)+view.transform.forward*depth;
    item.localRotation=view.transform.rotation;
    item.localScale=new Vector3(landmark?40:512,24,1);
    if(name=="Fortress" && cameraX>240) item.localPosition+=Vector3.down*1.4f;
    item.gameObject.AddComponent<MeshFilter>().sharedMesh=plane;
    var renderer=item.gameObject.AddComponent<MeshRenderer>();
    renderer.sharedMaterial=material;
    renderer.shadowCastingMode=ShadowCastingMode.Off;
    renderer.receiveShadows=false;
}
Band("Far","far",KroskowBackdrop.FarSpeed,.3f,32);
Band("Mid","middle",KroskowBackdrop.MiddleSpeed,.2f,30);
Band("Near","near",KroskowBackdrop.NearSpeed,.1f,28);
foreach(float x in new[]{6f,46.6f,114f,211f}) Band("Clock","middle",KroskowBackdrop.MiddleSpeed,.2f,29,x);
foreach(float x in new[]{46.6f,245f}) Band("Fortress","far",KroskowBackdrop.FarSpeed,.3f,31,x);
Color Tint(string value){ColorUtility.TryParseHtmlString("#"+value,out var c);return c;}
var sun=GameObject.Find("Directional Light").GetComponent<Light>();
sun.color=Tint("C7DBFF");
sun.intensity=.36f;
sun.transform.rotation=Quaternion.Euler(40,116,0);
sun.shadows=LightShadows.Soft;
sun.shadowStrength=.68f;
// Keep the thousands of facade pieces out of the shadow pass.
foreach(var renderer in town.GetComponentsInChildren<MeshRenderer>())
    renderer.shadowCastingMode=ShadowCastingMode.Off;
RenderSettings.ambientSkyColor=Tint("9CBADD");
RenderSettings.ambientEquatorColor=Tint("8194B2");
RenderSettings.ambientGroundColor=Tint("55566B");
RenderSettings.fog=true;
RenderSettings.fogMode=FogMode.Linear;
RenderSettings.fogStartDistance=12f;
RenderSettings.fogEndDistance=35f;
RenderSettings.fogColor=Tint("859BB5");
foreach(var house in town.Cast<Transform>().Where(t=>t.name=="Residential" && new[]{47.8f,67f,118.5f}.Any(x=>Mathf.Abs(x-t.position.x)<.05f)))
    house.position=new Vector3(house.position.x,-3.6f,house.position.z);
void Warm(float x,float y,float z,float power,float range)
{
    var lamp=new GameObject("Warm accent").AddComponent<Light>();
    lamp.transform.SetParent(trim);
    lamp.transform.position=new Vector3(x,y,z);
    lamp.type=LightType.Point;
    lamp.color=Tint("FFB35A");
    lamp.intensity=power;
    lamp.range=range;
}
foreach(var window in town.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name=="SM_Window"&&r.bounds.center.z<3))
{
    var p=window.bounds.center;
    if(p.x<0 || p.y<0 || p.x>220) continue;
    if(Mathf.RoundToInt(p.x)%3==0) continue;
    Warm(p.x,p.y,p.z-.48f,.85f,2.65f);
}
var shared="Assets/Art/Environments/Shared/M_Kroskow_";
Material Kit(string name)=>AssetDatabase.LoadAssetAtPath<Material>(shared+name+".mat");
var timber=Kit("Trim");
var stone=Kit("Stone");
var tile=Kit("Tile");
var dark=Kit("Recess");
var glass=MaterialFor("DormerGlass",Shader.Find("Universal Render Pipeline/Lit"));
glass.color=Tint("E49655");
glass.EnableKeyword("_EMISSION");
glass.SetColor("_EmissionColor",new Color(1.2f,.46f,.08f));
var cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
var pieces=new System.Collections.Generic.Dictionary<Material,System.Collections.Generic.List<CombineInstance>>();
void Block(Material material,float x,float y,float z,float w,float h,float d,float angle=0)
{
    if(!pieces.ContainsKey(material)) pieces.Add(material,new System.Collections.Generic.List<CombineInstance>());
    pieces[material].Add(new CombineInstance {mesh=cube,transform=Matrix4x4.TRS(new Vector3(x,y,z),Quaternion.Euler(0,0,angle),new Vector3(w,h,d))});
}
void Finish(string name)
{
    var submeshes=pieces.Values.Select(list=>{
        var mesh=new Mesh();
        mesh.CombineMeshes(list.ToArray());
        return new CombineInstance {mesh=mesh,transform=Matrix4x4.identity};
    }).ToArray();
    var finalMesh=new Mesh();
    finalMesh.CombineMeshes(submeshes,false);
    if(name=="StreetFoundation")
        finalMesh.uv=finalMesh.vertices.Select(p=>new Vector2(p.x,p.y)*.5f).ToArray();
    foreach(var sub in submeshes) Object.DestroyImmediate(sub.mesh);
    string path=folder+"SM_"+name+".asset";
    var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
    if(existing)
    {
        existing.Clear();
        existing.vertices=finalMesh.vertices;
        existing.normals=finalMesh.normals;
        existing.uv=finalMesh.uv;
        existing.subMeshCount=finalMesh.subMeshCount;
        for(int i=0;i<finalMesh.subMeshCount;i++) existing.SetTriangles(finalMesh.GetTriangles(i),i);
        Object.DestroyImmediate(finalMesh);
        finalMesh=existing;
        EditorUtility.SetDirty(existing);
    }
    else AssetDatabase.CreateAsset(finalMesh,path);
    var child=new GameObject(name);
    child.transform.SetParent(trim,false);
    child.AddComponent<MeshFilter>().sharedMesh=finalMesh;
    child.AddComponent<MeshRenderer>().sharedMaterials=pieces.Keys.ToArray();
    pieces.Clear();
}
void Dormer(float x,float baseY)
{
    float y=baseY+1.58f;
    Block(timber,x,y-.06f,1.95f,1.44f,1.53f,.87f);
    Block(dark,x,y,1.48f,1.16f,1.35f,.12f);
    Block(glass,x,y,1.4f,.91f,1.12f,.06f);
    Block(timber,x,y,1.33f,.06f,1.2f,.07f);
    Block(timber,x,y+.18f,1.33f,1.04f,.065f,.07f);
    Block(stone,x,y-.62f,1.46f,1.38f,.1f,.25f);
    Block(timber,x,y+.74f,1.8f,1.53f,.18f,1.28f);
    foreach(int sign in new[]{-1,1})
    {
        Block(tile,x+sign*.41f,y+1,1.76f,1.13f,.14f,1.36f,-sign*32);
        Block(timber,x+sign*.34f,y+.92f,1.14f,.85f,.11f,.1f,-sign*32);
    }
    Warm(x,y,1.08f,1.2f,3.1f);
}
// Static contact shade under the vehicles and along the roof eaves.
var shade=MaterialFor("ContactShade",Shader.Find("Universal Render Pipeline/Unlit"));
var shadowTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"T_ContactShade.asset");
if(!shadowTexture)
{
    shadowTexture=new Texture2D(64,64,TextureFormat.RGBA32,true);
    shadowTexture.wrapMode=TextureWrapMode.Clamp;
    for(int y=0;y<64;y++)
    for(int x=0;x<64;x++)
    {
        var delta=new Vector2((x-31.5f)/32f,(y-31.5f)/32f);
        float falloff=Mathf.Clamp01(1f-delta.sqrMagnitude);
        shadowTexture.SetPixel(x,y,new Color(.06f,.08f,.12f,falloff*falloff*.58f));
    }
    shadowTexture.Apply();
    AssetDatabase.CreateAsset(shadowTexture,folder+"T_ContactShade.asset");
}
shade.mainTexture=shadowTexture;
shade.SetFloat("_Surface",1);
shade.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
shade.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
shade.SetFloat("_ZWrite",0);
shade.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
shade.renderQueue=3010;
void Contact(string name,Vector3 position,float width,float depth)
{
    var item=new GameObject(name).transform;
    item.SetParent(trim,false);
    item.position=position;
    item.rotation=Quaternion.Euler(90,0,0);
    item.localScale=new Vector3(width,depth,1);
    item.gameObject.AddComponent<MeshFilter>().sharedMesh=plane;
    var r=item.gameObject.AddComponent<MeshRenderer>();
    r.sharedMaterial=shade;
    r.shadowCastingMode=ShadowCastingMode.Off;
}
Contact("Sedan contact",new Vector3(12,.009f,.87f),5.4f,2.3f);
Contact("Transport contact",new Vector3(151,.609f,.8f),6.1f,2.5f);
var lampGlass=MaterialFor("StreetGlass",Shader.Find("Universal Render Pipeline/Lit"));
lampGlass.color=Tint("FFCF8B");
lampGlass.EnableKeyword("_EMISSION");
lampGlass.SetColor("_EmissionColor",new Color(3.6f,1.45f,.32f));
void StreetLamp(float x,float pavement)
{
    const float z=1.13f;
    float y=pavement+2.86f;
    Block(dark,x,pavement+.12f,z,.34f,.24f,.34f);
    Block(dark,x,pavement+.48f,z,.18f,.72f,.18f);
    Block(dark,x,pavement+1.65f,z,.095f,1.96f,.095f);
    Block(dark,x,y-.31f,z,.25f,.11f,.25f);
    Block(lampGlass,x,y,z,.34f,.51f,.34f);
    foreach(float side in new[]{-1f,1f})
    {
        Block(dark,x+side*.18f,y,z-.18f,.035f,.56f,.04f);
        Block(dark,x+side*.18f,y,z+.18f,.035f,.56f,.04f);
        Block(dark,x+side*.11f,y+.36f,z,.31f,.08f,.47f,-side*29);
    }
    Block(dark,x,y+.26f,z,.45f,.07f,.45f);
    Block(dark,x,y+.48f,z,.085f,.15f,.085f);
    Contact("Lamp base",new Vector3(x,pavement+.012f,z),.94f,.65f);
    Warm(x,y-.32f,z-.68f,4.8f,5.8f);
    Finish("StreetLamp"+Mathf.RoundToInt(x));
}
foreach(float x in new[]{-.8f,8.2f,19.2f,27.6f}) StreetLamp(x,0);
foreach(float x in new[]{83.2f,95.9f,135.6f,146.3f,174.6f,180.2f,220.6f,241.4f})
    StreetLamp(x,.6f);
// Close the street cutaway below the deck without adding collision.
foreach(var section in town.Cast<Transform>())
{
    var street=section.GetComponentsInChildren<MeshRenderer>()
        .Where(r=>r.name=="SM_Street").ToArray();
    if(street.Length==0) continue;
    float left=street.Min(r=>r.bounds.min.x);
    float right=street.Max(r=>r.bounds.max.x);
    float bottom=street.Min(r=>r.bounds.min.y);
    Block(stone,(left+right)*.5f,bottom-1.5f,0,right-left,3.01f,2.96f);
}
var tunnel=GameObject.Find("Kroskow Tunnel and Bridge").GetComponentsInChildren<MeshRenderer>()
    .Single(r=>r.name=="M_Kroskow_Cobbles").bounds;
Block(stone,tunnel.center.x,tunnel.min.y-1.5f,0,tunnel.size.x,3.01f,2.96f);
Finish("StreetFoundation");
foreach(var roof in town.Cast<Transform>().Where(t=>t.name=="Terrace"))
{
    var modules=roof.GetComponentsInChildren<MeshRenderer>();
    float width=modules.Where(r=>r.name=="SM_Landing").Sum(r=>r.bounds.size.x);
    var start=roof.position;
    if(modules.Any(r=>r.name=="SM_Roof"))
    {
        Contact("Eave shade",start+new Vector3(width*.5f,.012f,1.25f),width*1.5f,1.35f);
        Dormer(start.x+width*.35f,start.y);
        if(width>10) Dormer(start.x+width*.7f,start.y);
        Block(dark,start.x+width*.5f,start.y+.38f,1.68f,width,.09f,.17f);
    }
    for(float x=0;x<width;x+=.5f)
    {
        float step=Mathf.Min(.5f,width-x);
        Block(tile,start.x+x+step*.5f,start.y-.14f,-1.56f,step-.01f,.13f,.19f);
    }
    Finish("RoofTrim"+Mathf.RoundToInt(start.x));
}
foreach(var anchor in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name=="Anchor marker"))
{
    Vector3 p=anchor.position;
    if(p.x<40 || p.x>130) continue;
    var platform=town.Cast<Transform>().Where(t=>t.name=="Terrace"&&t.position.x>p.x)
        .OrderBy(t=>t.position.x).FirstOrDefault();
    if(!platform || platform.position.x-p.x>5f) continue;
    float right=platform.position.x+.26f;
    float top=p.y+.69f;
    float baseY=platform.position.y;
    Contact("Post contact",new Vector3(right,baseY+.012f,.15f),1.05f,1.05f);
    Block(dark,right,(top+baseY)*.5f,.15f,.17f,top-baseY,.19f);
    Block(dark,(p.x+right)*.5f,top,.15f,right-p.x+.24f,.15f,.2f);
    Block(dark,right-.7f,top-.7f,.15f,1.94f,.11f,.13f,-45);
    Block(dark,p.x,top-.32f,.15f,.07f,.66f,.07f);
    Block(timber,right,baseY+.16f,.15f,.45f,.33f,.46f);
    Block(timber,right,top,.15f,.28f,.28f,.28f);
    Finish("AnchorSupport"+Mathf.RoundToInt(p.x));
}
AssetDatabase.SaveAssets();
EditorSceneManager.MarkSceneDirty(scene);
return "Scene staged. "+trim.GetComponentsInChildren<Light>().Length+" lights. "+trim.GetComponentsInChildren<Renderer>().Length+" assemblies.";
