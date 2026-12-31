using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.Linq;
if (Application.isPlaying || UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().isDirty)
    throw new System.Exception("Open clean scene before building");
var path = System.IO.Path.GetFullPath("Temp/T10BC-Windows/CaveOfGold.exe");
var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
    scenes = EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
    target = BuildTarget.StandaloneWindows64,
    locationPathName = path,
    options = BuildOptions.None
});
return report.summary.result+" "+report.summary.totalErrors+" errors, "+report.summary.totalWarnings+" warnings, "+report.summary.totalSize+" bytes";
