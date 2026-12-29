// Editor-only script for Unity Pipeline. See README.md for replay and integration limits.
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Playables;
using UnityEngine.Animations;
using System.IO;
using System.Linq;
using System;
using System.Collections.Generic;
using Object = UnityEngine.Object;

if (EditorApplication.isPlayingOrWillChangePlaymode)
    throw new Exception("Edit mode required");
const string A = "Assets/Art/Characters/", D = A + "IronWarden/Animations/AN_Warden_", P = A + "Shared/PF_IronWardenVisual.prefab";
var R = Path.GetFullPath("../../WardenTracking-" + Guid.NewGuid().ToString("N")) + Path.DirectorySeparatorChar;
Directory.CreateDirectory(R);
var names = new[]
{
    "SpinUp",
    "Fire"
};
var scene = EditorSceneManager.NewPreviewScene();
var graph = PlayableGraph.Create("Warden");
graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
GameObject Make(string n)
{
    var o = new GameObject(n);
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(o, scene);
    return o;
}

var rt = RenderTexture.GetTemporary(1920, 1080, 24, RenderTextureFormat.ARGB32);
var saved = RenderTexture.active;
var tex = new Texture2D(1820, 558, TextureFormat.RGB24, false);
var temp = new List<Mesh>();
var skins = new List<SkinnedMeshRenderer>();
var bakers = new List<Mesh>();
try
{
    var cam = Make("Lens").AddComponent<Camera>();
    cam.enabled = false;
    cam.scene = scene;
    cam.targetTexture = rt;
    cam.orthographic = true;
    cam.orthographicSize = 5f;
    cam.clearFlags = CameraClearFlags.SolidColor;
    cam.backgroundColor = new Color(.19215687f, .3019608f, .4745098f);
    cam.transform.rotation = Quaternion.Euler(7, 0, 0);
    cam.transform.position = new Vector3(0, 2.15f, 0) - cam.transform.forward * 10;
    var light = Make("Kroskow key").AddComponent<Light>();
    light.type = LightType.Directional;
    light.transform.rotation = new Quaternion(.3649717f, -.2778159f, .115075134f, .88111955f);
    light.intensity = 1;
    var rigs = new List<Dictionary<string, Transform>>();
    var mixes = new List<AnimationMixerPlayable>();
    var plays = new List<AnimationClipPlayable[]>();
    foreach (int sign in new[]
    {
        -1,
        1
    }

    )
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(P), scene);
        var anim = go.GetComponent<Animator>();
        if (!anim.avatar.isValid || !anim.isHuman)
            throw new Exception("Avatar");
        anim.applyRootMotion = false;
        anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var b = go.GetComponentsInChildren<Transform>(true).ToDictionary(t => t.name);
        rigs.Add(b);
        foreach (var n in new[]
        {
            "ShoulderL",
            "ShoulderR",
            "Chest",
            "ThighL",
            "ThighR"
        }

        )
            b[n].gameObject.SetActive(sign < 0);
        foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            r.updateWhenOffscreen = true;
            r.localBounds = new Bounds(Vector3.zero, Vector3.one * 8);
        }

        go.transform.rotation = Quaternion.Euler(0, 90, 0);
        go.transform.position = new Vector3(sign * 4.21f, 0, 0);
        // Compensate the prefab scale once when presenting the baked skin.
        foreach (var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var obj = Make("Preview skin");
            obj.transform.SetParent(skin.transform, false);
            obj.transform.localScale = Vector3.one / go.transform.localScale.x;
            var mesh = new Mesh();
            temp.Add(mesh);
            skins.Add(skin);
            bakers.Add(mesh);
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterials = skin.sharedMaterials;
            skin.enabled = false;
        }

        var output = AnimationPlayableOutput.Create(graph, "Pose", anim);
        var mix = AnimationMixerPlayable.Create(graph, names.Length);
        mixes.Add(mix);
        output.SetSourcePlayable(mix);
        var clips = new AnimationClipPlayable[names.Length];
        plays.Add(clips);
        for (int j = 0; j < names.Length; j++)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(D + names[j] + ".anim");
            if (!clip || !clip.humanMotion || clip.frameRate != 30 || clip.isLooping != (j == 1))
                throw new Exception(names[j]);
            clips[j] = AnimationClipPlayable.Create(graph, clip);
            clips[j].SetApplyFootIK(false);
            graph.Connect(clips[j], 0, mix, j);
        }
    }

    graph.Play();
    var rows = new List<string>
    {
        "frame,armor,tx,ty,mx,my,ex,ey,grip,belt,miss,turn"
    };
    var inlet = new Vector3[2];
    var outlet = new Vector3[2];
    float smooth(float x) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(x));
    Quaternion yaw(float v) => Quaternion.AngleAxis(v, Vector3.up);
    void reach(Transform upper, Transform mid, Transform end, Vector3 goal, Quaternion rotation, Vector3 pole)
    {
        var v = goal - upper.position;
        var n = v.normalized;
        float a = (upper.position - mid.position).magnitude, b = (mid.position - end.position).magnitude;
        float d = Mathf.Clamp(v.magnitude, Mathf.Abs(a - b) + .00001f, a + b - .00001f);
        float f = (a * a - b * b + d * d) / (2 * d);
        var bend = n * f + Vector3.ProjectOnPlane(pole, n).normalized * Mathf.Sqrt(Mathf.Max(0, a * a - f * f));
        upper.rotation = Quaternion.FromToRotation(mid.position - upper.position, bend) * upper.rotation;
        mid.rotation = Quaternion.FromToRotation(end.position - mid.position, goal - mid.position) * mid.rotation;
        end.rotation = rotation;
    }

    // Call once after a fresh Humanoid evaluation. Only the preview supplies the trajectory.
    void ApplyTracking(Dictionary<string, Transform> b, Vector3 targetOffset, float progress, float turn, float liftWeight)
    {
        var root = b["SK_Soldier"].parent;
        var spine = b["spine_01"];
        var muzzle = b["Muzzle"];
        var barrel = b["BarrelAssembly"];
        // Alternate planted and swinging legs through three 60-degree steps per foot.
        var pelvis = b["pelvis"];
        float step = progress * 6;
        float bodyTurn = step * 30;
        var spineQ = spine.rotation;
        var ankles = new[]
        {
            b["foot_r"],
            b["foot_l"]
        };
        var initial = ankles.Select(z => new Pose(z.position, z.rotation)).ToArray();
        pelvis.rotation = yaw(bodyTurn) * pelvis.rotation;
        for (int k = 0; k < 2; k++)
        {
            string side = k == 0 ? "r" : "l";
            float phase = Mathf.Clamp(step - k, 0, 6);
            float swing = 0, lift = 0;
            for (int stride = 0; stride < 3; stride++)
            {
                float part = Mathf.Clamp01(phase - 2 * stride);
                swing += 60 * smooth(part);
                lift += .093f * Mathf.Sin(part * Mathf.PI);
            }

            var goal = root.position + yaw(swing) * (initial[k].position - root.position) + Vector3.up * lift;
            reach(b["thigh_" + side], b["calf_" + side], ankles[k], goal, yaw(swing) * initial[k].rotation, yaw(swing) * root.forward);
        }

        var right = yaw(turn) * root.right;
        float elev = Mathf.Atan2(targetOffset.y - 1.14f, Mathf.Abs(targetOffset.x)) * Mathf.Rad2Deg;
        float lean = 36 * liftWeight;
        spine.rotation = Quaternion.AngleAxis(-lean, right) * yaw(turn) * spineQ;
        b["Head"].rotation = Quaternion.AngleAxis(-.36f * elev, right) * b["Head"].rotation;
        var pivot = b["BeltInlet"].position;
        var delta = Quaternion.identity;
        // Aim the bore at the target, compensating for the offset of the belt inlet.
        for (int it = 0; it < 9; it++)
        {
            var front = delta * (muzzle.position - barrel.position);
            var center = pivot + delta * (barrel.position - pivot);
            delta = Quaternion.FromToRotation(front, root.position + targetOffset - center) * delta;
        }

        foreach (var side in new[]
        {
            "r",
            "l"
        }

        )
        {
            var top = b["upperarm_" + side];
            var mid = b["lowerarm_" + side];
            var hand = b["hand_" + side];
            reach(top, mid, hand, pivot + delta * (hand.position - pivot), delta * hand.rotation, mid.position - top.position);
        }
    }

    Vector3 screen(Vector3 v) => cam.WorldToScreenPoint(v) - new Vector3(50, 261, 0);
    // Measure the two sockets in belt space at the fitted Fire reference pose.
    foreach (var mix in mixes)
        mix.SetInputWeight(1, 1);
    graph.Evaluate(0);
    for (int h = 0; h < 2; h++)
    {
        var b = rigs[h];
        inlet[h] = b["FeedBelt"].InverseTransformPoint(b["BeltInlet"].position);
        outlet[h] = b["FeedBelt"].InverseTransformPoint(b["BeltOutlet"].position);
    }

    for (int i = 0; i <= 330; i++)
    {
        float t = i / 60f;
        float u = Mathf.Clamp01((t - 1.05f) / 3.6f);
        float arc = Mathf.PI * u;
        var targetOffset = new Vector3(3.15f * Mathf.Cos(arc), 1.14f + 3.15f * Mathf.Sin(arc), 0);
        float progress = Mathf.Clamp01((t - 2.05f) / 1.6f);
        float turn = 180 * smooth(progress);
        int clip = i < 90 ? 0 : 1;
        for (int h = 0; h < 2; h++)
        {
            mixes[h].SetInputWeight(0, clip == 0 ? 1 : 0);
            mixes[h].SetInputWeight(1, clip == 1 ? 1 : 0);
            plays[h][clip].SetTime(clip == 0 ? i / 60.0 : ((i - 90) % 60) / 60.0);
        }

        graph.Evaluate(0);
        for (int h = 0; h < 2; h++)
        {
            var b = rigs[h];
            var muzzle = b["Muzzle"];
            var barrel = b["BarrelAssembly"];
            var root = b["SK_Soldier"].parent;
            var target = root.position + targetOffset;
            ApplyTracking(b, targetOffset, progress, turn, Mathf.Sin(arc));
            var ray = (muzzle.position - barrel.position).normalized;
            var grip = Mathf.Max(Vector3.Distance(b["Grip_l"].position, b["SupportGrip"].position), Vector3.Distance(b["Grip_r"].position, b["RearGrip"].position)) * 1000;
            var belt = Mathf.Max(Vector3.Distance(b["FeedBelt"].TransformPoint(inlet[h]), b["BeltInlet"].position), Vector3.Distance(b["FeedBelt"].TransformPoint(outlet[h]), b["BeltOutlet"].position)) * 1000;
            var distance = Vector3.Dot(target - muzzle.position, ray);
            if (distance <= 0)
                throw new Exception("Target behind muzzle");
            var end = muzzle.position + ray * distance;
            var m = screen(muzzle.position);
            var e = screen(end);
            var q = screen(target);
            float miss = Vector3.Distance(end, target);
            rows.Add(FormattableString.Invariant($"{i},{h},{q.x},{q.y},{m.x},{m.y},{e.x},{e.y},{grip},{belt},{miss},{turn}"));
        }

        if (i % 2 == 0)
        {
            for (int q = 0; q < skins.Count; q++)
            {
                skins[q].BakeMesh(bakers[q], false);
                bakers[q].RecalculateBounds();
            }

            cam.Render();
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(50, 261, 1820, 558), 0, 0);
            tex.Apply();
            File.WriteAllBytes(R + i + ".png", tex.EncodeToPNG());
        }
    }

    File.WriteAllLines(R + "trace.csv", rows);
    return R;
}
finally
{
    graph.Destroy();
    foreach (var m in temp)
        Object.DestroyImmediate(m);
    RenderTexture.active = saved;
    EditorSceneManager.ClosePreviewScene(scene);
    RenderTexture.ReleaseTemporary(rt);
    Object.DestroyImmediate(tex);
}
