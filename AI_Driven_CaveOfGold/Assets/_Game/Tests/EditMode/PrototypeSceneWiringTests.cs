using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CaveOfGold.Tests
{
    public sealed class PrototypeSceneWiringTests
    {
        [Test]
        public void SavedPrototypeHasOneActiveTokenAndCameraTracksIt()
        {
            const string path = "Assets/Scenes/Tests and Placeholders.unity";
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                var tokens = roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                    .Where(candidate => candidate.name == "Token" && candidate.gameObject.activeInHierarchy)
                    .ToArray();
                Assert.That(tokens, Has.Length.EqualTo(1), "The fixture should have one active Token.");

                var cameras = roots.SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>())
                    .Where(component => component && component.isActiveAndEnabled &&
                        component.GetType().FullName == "Unity.Cinemachine.CinemachineCamera")
                    .ToArray();
                Assert.That(cameras, Has.Length.EqualTo(1), "The fixture should have one active Cinemachine camera.");

                using var camera = new SerializedObject(cameras[0]);
                var target = camera.FindProperty("Target.TrackingTarget");
                Assert.That(target, Is.Not.Null, "The Cinemachine tracking field should be available.");
                Assert.That(target.objectReferenceValue, Is.EqualTo(tokens[0]));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
