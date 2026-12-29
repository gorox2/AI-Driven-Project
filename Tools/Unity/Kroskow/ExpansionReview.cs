using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (!EditorApplication.isPlaying || scene.name!="Kroskow")
    throw new Exception("Kroskow Play Mode required");
var roots=scene.GetRootGameObjects();
var objects=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
var token=objects.Single(t=>t.name=="Token");
var camera=Camera.main;
var start=token.position;
var cameraStart=camera.transform.position;
var target=camera.targetTexture;
var active=RenderTexture.active;
var output=Path.GetFullPath("../../KroskowFamilyReview");
Directory.CreateDirectory(output);
if (!camera.orthographic || camera.orthographicSize!=5) throw new Exception("Gameplay lens");
var anchorPositions=objects.Where(o=>o.name=="Anchor marker").ToDictionary(o=>o,o=>o.position);
if (anchorPositions.Count!=10) throw new Exception("Expected ten anchors");
var hidden=new List<Renderer>();
var instances=new List<GameObject>();
var images=new List<string>();
var rt=new RenderTexture(1920,1080,24);
var photo=new Texture2D(1920,1080,TextureFormat.RGB24,false);
try
{
    camera.targetTexture=rt;
    GameObject Place(string key, Vector3 origin)
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Environments/Kroskow/PF_Facade_"+key+".prefab");
        var obj=Object.Instantiate(asset,origin,Quaternion.identity);
        instances.Add(obj);
        if (obj.GetComponentsInChildren<Collider>().Length!=0) throw new Exception("Unexpected collider");
        return obj;
    }
    Renderer Existing(string name)
    {
        return objects.Single(o=>o.name==name).GetComponent<Renderer>();
    }
    void Hide(Renderer r)
    {
        if (r.enabled) hidden.Add(r);
        r.enabled=false;
    }
    void Capture(string name, Vector3 focus)
    {
        token.position=focus;
        camera.transform.position=cameraStart+focus-start;
        camera.Render();
        camera.Render();
        RenderTexture.active=rt;
        photo.ReadPixels(new Rect(0,0,1920,1080),0,0);
        var path=Path.Combine(output,name+".png");
        File.WriteAllBytes(path,photo.EncodeToPNG());
        images.Add(path);
    }
    // Use the existing street tile on the greybox floor for this comparison.
    var streetMesh=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Environments/Shared/SM_Street.fbx");
    void Surface(float startX, float length, float y)
    {
        for(int i=0;i<Mathf.CeilToInt(length);i++)
        {
            var tile=Object.Instantiate(streetMesh);
            instances.Add(tile);
            tile.transform.position=new Vector3(startX+i,y,-1.5f);
            tile.transform.localRotation=Quaternion.Euler(0,180,0)*streetMesh.transform.localRotation;
            tile.transform.localScale=new Vector3(Mathf.Min(1,length-i),1,1);
            var renderer=tile.GetComponentInChildren<MeshRenderer>();
            renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>
                AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Shared/M_Kroskow_"+m.name+".mat")).ToArray();
        }
    }
    var car=Existing("Car-side Building");
    var opposite=Existing("Opposite Building");
    Place("B",car.bounds.min);
    var second=Place("B",opposite.bounds.min);
    // Fit the 6.5 m frontage using the same pieces with a different entrance.
    foreach (Transform child in second.transform)
    {
        var p=child.localPosition;
        var name=child.name;
        var scale=child.localScale;
        if (name.StartsWith("SM_Shopfront") || name.StartsWith("SM_Window")) child.gameObject.SetActive(false);
        else if (name.StartsWith("SM_Door")) child.localPosition=new Vector3(p.x-3.35f,p.y,p.z);
        else if (name.StartsWith("SM_Gable") || name.StartsWith("SM_RoofSide") ||
                 name.StartsWith("SM_CornerStone") || name.StartsWith("SM_Pipe"))
        {
            if (p.x>6.4f) child.localPosition=new Vector3(p.x-.7f,p.y,p.z);
        }
        else if (name.StartsWith("SM_Wall") && p.x>6.5f && p.z>0)
            child.localPosition=new Vector3(6.5f,p.y,p.z);
        else if (name.StartsWith("SM_Wall") && p.x>6.5f && p.y<3)
        {
            child.localPosition=new Vector3(6.25f,p.y,p.z);
            child.localScale=new Vector3(.25f,scale.y,scale.z);
        }
        else if (name.StartsWith("SM_Wall") && p.x==0 && p.y<3)
            child.localScale=new Vector3(.25f,scale.y,scale.z);
        else if (p.x>=6.5f) child.gameObject.SetActive(false);
        else if (p.x>=6f && p.x<6.5f)
            child.localScale=new Vector3(.5f,scale.y,scale.z);
    }
    var window = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Environments/Shared/SM_Window.fbx");
    var bay = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Environments/Shared/SM_WindowBay.fbx");
    void AddOpening(GameObject part,Vector3 position)
    {
        var obj=Object.Instantiate(part,second.transform);
        obj.transform.localPosition=position;
        obj.transform.localRotation=Quaternion.Euler(0,180,0)*part.transform.localRotation;
        var renderer=obj.GetComponentInChildren<MeshRenderer>();
        renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>
            AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Shared/M_Kroskow_"+m.name+".mat")).ToArray();
    }
    AddOpening(bay,new Vector3(3.25f,0,0));
    AddOpening(window,new Vector3(4.19f,1,0));
    var street=Existing("Continuous Street");
    Hide(street);
    Surface(4,19,street.bounds.max.y);
    var right=second.GetComponentsInChildren<Renderer>().Where(r=>r.name.StartsWith("SM_Parapet"))
        .OrderBy(r=>r.bounds.min.x).ToArray();
    if (Math.Abs(right.First().bounds.min.x-opposite.bounds.min.x)>.001f ||
        Math.Abs(right.Last().bounds.max.x-opposite.bounds.max.x)>.001f)
        throw new Exception("Opposite building fit");
    Hide(car);
    Hide(opposite);
    Capture("Commercial",new Vector3(13.5f,1,0));
    var facade=Existing("Street Facade");
    Place("C",facade.bounds.min);
    var fightFloor=Existing("Street and Interior Floor");
    Hide(fightFloor);
    Surface(80,19,fightFloor.bounds.max.y);
    Hide(facade);
    Capture("Historic",new Vector3(89.5f,1.6f,0));
    var rear=Existing("Service court rear wall");
    var roof=Existing("First service roof");
    var service=Place("D",rear.bounds.min);
    var serviceFloor=Existing("Climb launch pavement");
    Hide(serviceFloor);
    Surface(serviceFloor.bounds.min.x,serviceFloor.bounds.size.x,serviceFloor.bounds.max.y);
    Hide(rear);
    Hide(roof);
    var ledges=service.GetComponentsInChildren<Renderer>()
        .Where(r=>r.name.StartsWith("SM_Landing")).OrderBy(r=>r.bounds.min.x).ToArray();
    if (ledges.Length!=13 || ledges.Any(r=>Math.Abs(r.bounds.max.y-roof.bounds.max.y)>.001f) ||
        Math.Abs(ledges.First().bounds.min.x-roof.bounds.min.x)>.001f ||
        Math.Abs(ledges.Last().bounds.max.x-roof.bounds.max.x)>.001f ||
        ledges.Zip(ledges.Skip(1),(a,b)=>Math.Abs(a.bounds.max.x-b.bounds.min.x)).Any(g=>g>.001f))
        throw new Exception("Landing fit");
    Capture("Industrial",new Vector3(181.5f,1.6f,0));
    if (anchorPositions.Any(a=>a.Key.position!=a.Value)) throw new Exception("Anchor moved");
    return "Three views, ten anchors preserved, 13 roof modules fit. "+output;
}
finally
{
    token.position=start;
    camera.transform.position=cameraStart;
    camera.targetTexture=target;
    RenderTexture.active=active;
    foreach (var renderer in hidden) renderer.enabled=true;
    foreach (var obj in instances) Object.DestroyImmediate(obj);
    Object.DestroyImmediate(rt);
    Object.DestroyImmediate(photo);
}
