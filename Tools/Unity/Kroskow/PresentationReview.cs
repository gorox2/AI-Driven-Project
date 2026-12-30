using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using Object = UnityEngine.Object;

var root = GameObject.Find("Kroskow Presentation");
var gate = GameObject.Find("Minigun-locked escape gate");
if (!EditorApplication.isPlaying || !root || !gate || Time.frameCount<30) throw new Exception("Use fresh Kroskow Play Mode.");
var sections = root.GetComponentsInChildren<MeshRenderer>().Concat(gate.transform.Find("PF_EscapeGate").GetComponentsInChildren<MeshRenderer>());
if(root.GetComponentsInChildren<Collider>().Length!=0) throw new Exception("New collider");
if (sections.Any(r=>r.GetComponent<Collider>() || r.sharedMaterials.Any(m=>!m)))
    throw new Exception("Unexpected collider or missing material.");
var camera = Camera.main;
var token = GameObject.Find("Token").transform;
var start = token.position;
var cameraStart = camera.transform.position;
var target = camera.targetTexture;
var active = RenderTexture.active;
var output = Path.GetFullPath("../../KroskowCycles/Unity");
Directory.CreateDirectory(output);
var rt = new RenderTexture(1920,1080,24);
var photo = new Texture2D(1920,1080,TextureFormat.RGB24,false);
try
{
    void Capture(string name, float x, float y)
    {
        token.position = new Vector3(x,y,0);
        camera.transform.position = cameraStart+token.position-start;
        var request = new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest { destination = rt };
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,request);
        RenderTexture.active = rt;
        photo.ReadPixels(new Rect(0,0,1920,1080),0,0);
        File.WriteAllBytes(Path.Combine(output,name+".png"),photo.EncodeToPNG());
    }
    var layers = new[]{"near","middle","far"}.Select(n=>root.transform.Find(n)).ToArray();
    var factors = new[]{.6f,.3f,.1f};
    var reference = layers.Select(t=>t.position).ToArray();
    void Probe(float x,float y)
    {
        camera.transform.position = cameraStart+new Vector3(x,y,0);
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,
            new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest {destination=rt});
        for(int i=0;i<layers.Length;i++)
        {
            float screenTravel = camera.WorldToViewportPoint(layers[i].position).x -
                camera.WorldToViewportPoint(reference[i]+camera.transform.position-cameraStart).x;
            float metres = screenTravel * 2 * camera.orthographicSize * camera.aspect;
            if(Mathf.Abs(metres+x*factors[i])>.001f)
                throw new Exception("Screen parallax "+layers[i].name+" at "+x+" moved "+metres);
        }
    }
    foreach(float x in new[]{0f,10f,46.6f,56.6f,46.6f,143.2f,153.2f,248.6f,258.6f,281f,248.6f,143.2f,0f})
        Probe(x,0);
    Capture("Car",11.2f,1);
    Capture("Roof",46.6f,4.7f);
    Capture("Upper",211,4.55f);
    Capture("Street",145,1.6f);
    Capture("Tunnel",232,1.6f);
    Capture("Bridge",265.9f,1.6f);
    Capture("Gate",273,1.6f);
    Capture("Approach",248,1.6f);
    return "13 screen-space parallax checks, no new colliders or missing materials. "+output;
}
finally
{
    token.position = start;
    camera.transform.position = cameraStart;
    camera.targetTexture = target;
    RenderTexture.active = active;
    Object.DestroyImmediate(rt);
    Object.DestroyImmediate(photo);
}
