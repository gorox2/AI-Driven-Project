using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using Object = UnityEngine.Object;

var root = GameObject.Find("Kroskow Tunnel and Bridge");
var gate = GameObject.Find("Minigun-locked escape gate");
if (!EditorApplication.isPlaying || !root || !gate) throw new Exception("Use fresh Kroskow Play Mode.");
var sections = root.GetComponentsInChildren<MeshRenderer>().Concat(gate.transform.Find("PF_EscapeGate").GetComponentsInChildren<MeshRenderer>());
var meshes = sections.Select(r=>r.GetComponent<MeshFilter>().sharedMesh).ToArray();
if (sections.Any(r=>r.GetComponent<Collider>() || r.sharedMaterials.Any(m=>!m)))
    throw new Exception("Unexpected collider or missing material.");
var camera = Camera.main;
var token = GameObject.Find("Token").transform;
var start = token.position;
var cameraStart = camera.transform.position;
var target = camera.targetTexture;
var active = RenderTexture.active;
var output = Path.GetFullPath("../../KroskowFinaleReview");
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
    Capture("Tunnel",232,1.6f);
    Capture("Bridge",265.9f,1.6f);
    Capture("Gate",273,1.6f);
    Capture("Entrance",224,1.6f);
    return string.Join(", ",meshes.Select(m=>m.name+" "+m.vertexCount))+" "+output;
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
