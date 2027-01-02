using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using Object = UnityEngine.Object;

var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (!EditorApplication.isPlaying || scene.name != "Kroskow") throw new Exception("Run in Kroskow Play Mode.");
var town = GameObject.Find("Kroskow Town");
var objects = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
var camera = Camera.main;
var token = objects.Single(t => t.name == "Token");
var start = token.position;
var cameraStart = camera.transform.position;
var target = camera.targetTexture;
var active = RenderTexture.active;
var output = Path.GetFullPath("../../KroskowTownReview");
Directory.CreateDirectory(output);
var anchors = objects.Where(t => t.name == "Anchor marker").OrderBy(t => t.position.x).ToArray();
if (anchors.Length != 10 || town.GetComponentsInChildren<Collider>().Length != 0 ||
    !camera.orthographic || camera.orthographicSize != 5) throw new Exception("Unexpected gameplay setup.");
var surfaces = town.GetComponentsInChildren<Renderer>().Where(r => r.name == "SM_Landing" || r.name == "SM_Street").ToArray();
foreach (var tile in surfaces)
{
    var top = tile.bounds.max.y;
    var center = tile.bounds.center;
    var hits = Physics.RaycastAll(new Vector3(center.x, top+.02f, 0), Vector3.down, .03f,
        ~0, QueryTriggerInteraction.Ignore);
    if (!hits.Any(h => Mathf.Abs(h.point.y-top) < .001f))
        throw new Exception("Missing surface at "+center+" "+top);
}
var rt = new RenderTexture(1920, 1080, 24);
var photo = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
try
{
    camera.targetTexture = rt;
    var hook = token.GetComponent<CaveOfGold.Hook.HookSwing>();
    var body = token.GetComponent<Rigidbody>();
    var bodyStart = body.position;
    var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
    var findAnchor = hook.GetType().GetMethod("FindAnchor", flags);
    var launch = new[] {
        new Vector2(31,3), new Vector2(46,5.7f), new Vector2(65,5.7f),
        new Vector2(102,3.6f), new Vector2(116.5f,6.3f), new Vector2(181,2.6f),
        new Vector2(194.5f,5.85f), new Vector2(222.5f,2.6f), new Vector2(257,2.6f),
        new Vector2(266.2f,2.6f)
    };
    try
    {
        for (int i = 0; i < anchors.Length; i++)
        {
            body.position = launch[i];
            camera.transform.position = cameraStart + body.position-start;
            var cursor = (Vector2)camera.WorldToScreenPoint(anchors[i].position);
            var selected = findAnchor.Invoke(hook, new object[]{cursor, 1f});
            if (selected == null || ((Transform)selected.GetType().GetField("Point").GetValue(selected)).position != anchors[i].position)
                throw new Exception("Anchor selection failed at "+anchors[i].position);
        }
    }
    finally
    {
        body.position = bodyStart;
    }
    var boxes = objects.Select(t => t.GetComponent<BoxCollider>()).Where(c => c && c.enabled).ToArray();
    var covers = boxes.Where(c => c.name == "Opening Cover" || c.name == "Street Cover").ToArray();
    if (covers.Length != 3) throw new Exception("Expected three street covers.");
    foreach (var cover in covers)
    {
        var b = cover.bounds;
        var low = b.center - Vector3.right;
        var high = new Vector3(low.x,b.max.y+.15f,0);
        if (!cover.Raycast(new Ray(low,Vector3.right),out _,2) ||
            Physics.Raycast(high,Vector3.right,2,~0,QueryTriggerInteraction.Ignore))
            throw new Exception("Cover check failed at "+b.center);
    }
    foreach (var point in new[]{new Vector3(13.4f,1,0),new Vector3(163.5f,1.6f,0),
        new Vector3(143.2f,1.62f,0),new Vector3(248.6f,1.62f,0)})
    {
        if (Physics.CheckCapsule(point+Vector3.up*.5f,point-Vector3.up*.5f,.47f,~0,QueryTriggerInteraction.Ignore))
            throw new Exception("Blocked pickup or checkpoint at "+point);
    }
    void Capture(string name, float x, float y)
    {
        token.position = new Vector3(x, y, 0);
        camera.transform.position = cameraStart + token.position-start;
        camera.Render();
        camera.Render();
        RenderTexture.active = rt;
        photo.ReadPixels(new Rect(0,0,1920,1080),0,0);
        File.WriteAllBytes(Path.Combine(output,name+".png"),photo.EncodeToPNG());
    }
    Capture("Opening",0,1);
    Capture("Car",13.5f,1);
    Capture("FirstRoof",36,4.7f);
    Capture("Crossing",51,5.8f);
    Capture("Historic",89.5f,1.6f);
    Capture("Interior",103,2.6f);
    Capture("Shield",143,1.6f);
    Capture("Service",181.5f,1.6f);
    Capture("Upper",211,4.55f);
    Capture("Approach",245,1.6f);
    return surfaces.Length+" surface probes matched. Ten anchor selections, three covers, four access checks. "+output;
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
