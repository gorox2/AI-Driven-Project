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
                AssertOneActiveTokenAndCamera(roots);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void SavedKroskowHasOneActiveTokenItsFollowCameraAndAnExitLinkedToTheBoss()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Kroskow.unity");
            try
            {
                var roots = scene.GetRootGameObjects();
                AssertOneActiveTokenAndCamera(roots);

                var behaviours = roots.SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                    .Where(component => component)
                    .ToArray();
                var bosses = behaviours.Where(component => component.GetType().FullName ==
                    "CaveOfGold.Combat.MinigunBoss").ToArray();
                var exits = behaviours.Where(component => component.GetType().FullName ==
                    "CaveOfGold.Combat.EscapeExit").ToArray();
                Assert.That(bosses, Has.Length.EqualTo(1), "Kroskow should have one boss.");
                Assert.That(exits, Has.Length.EqualTo(1), "Kroskow should have one escape trigger.");
                using var exit = new SerializedObject(exits[0]);
                Assert.That(exit.FindProperty("boss").objectReferenceValue, Is.EqualTo(bosses[0]));
                Assert.That(exit.FindProperty("gate").objectReferenceValue, Is.Not.Null);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void BuildStartsAtTheMenuAndRegistersKroskow()
        {
            var enabled = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path);
            Assert.That(enabled, Is.EqualTo(new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Kroskow.unity"
            }));
        }

        private static void AssertOneActiveTokenAndCamera(GameObject[] roots)
        {
            var tokens = roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Where(candidate => candidate.name == "Token" && candidate.gameObject.activeInHierarchy)
                .ToArray();
            Assert.That(tokens, Has.Length.EqualTo(1), "The scene should have one active Token.");

            var cameras = roots.SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>())
                .Where(component => component && component.isActiveAndEnabled &&
                    component.GetType().FullName == "Unity.Cinemachine.CinemachineCamera")
                .ToArray();
            Assert.That(cameras, Has.Length.EqualTo(1), "The scene should have one active Cinemachine camera.");

            using var camera = new SerializedObject(cameras[0]);
            var target = camera.FindProperty("Target.TrackingTarget");
            Assert.That(target, Is.Not.Null, "The Cinemachine tracking field should be available.");
            Assert.That(target.objectReferenceValue, Is.EqualTo(tokens[0]));
        }
    }
}
