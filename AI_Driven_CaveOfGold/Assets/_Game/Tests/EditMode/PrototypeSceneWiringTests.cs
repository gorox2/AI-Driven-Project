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
        public void KroskowCheckpointsResetOnlyTheirOwnEncountersAndPickups()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Kroskow.unity");
            try
            {
                var behaviours = scene.GetRootGameObjects()
                    .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)).ToArray();
                Assert.That(behaviours, Has.None.Null);
                MonoBehaviour[] OfType(string name) => behaviours.Where(b => b.GetType().Name == name)
                    .OrderBy(b => b.transform.position.x).ToArray();

                var lamps = OfType("CheckpointLantern");
                Assert.That(lamps, Has.Length.EqualTo(4));
                var token = OfType("TokenHealth").Single();
                var segments = new Component[lamps.Length + 1];
                using var health = new SerializedObject(token);
                segments[0] = (Component)health.FindProperty("openingEncounter").objectReferenceValue;
                for (int i = 0; i < lamps.Length; i++)
                {
                    using var lamp = new SerializedObject(lamps[i]);
                    Assert.That(lamp.FindProperty("token").objectReferenceValue, Is.EqualTo(token));
                    segments[i + 1] = (Component)lamp.FindProperty("zone").objectReferenceValue;
                }
                Assert.That(segments, Is.Unique);
                var boss = OfType("MinigunBoss").Single();
                for (int i = 0; i < segments.Length; i++)
                {
                    using var zone = new SerializedObject(segments[i]);
                    if (i > 0)
                    {
                        Assert.That(zone.FindProperty("<IsCheckpoint>k__BackingField").boolValue, Is.True);
                        Assert.That(zone.FindProperty("destination").objectReferenceValue, Is.Not.Null);
                    }
                    float start = i == 0 ? float.NegativeInfinity : segments[i].transform.position.x;
                    float end = i == lamps.Length ? float.PositiveInfinity : segments[i + 1].transform.position.x;
                    Assert.That(start, Is.LessThan(end));
                    void CheckResetList(string type, string field)
                    {
                        var expected = OfType(type).Where(actor => actor.transform.position.x >= start
                            && actor.transform.position.x < end);
                        var entries = zone.FindProperty(field);
                        var actual = Enumerable.Range(0, entries.arraySize)
                            .Select(index => entries.GetArrayElementAtIndex(index).objectReferenceValue);
                        Assert.That(actual, Is.EquivalentTo(expected), $"{segments[i].name} {field}");
                    }

                    CheckResetList("FirearmSoldier", "encounter");
                    CheckResetList("ShieldSoldier", "shieldEncounter");
                    CheckResetList("HealthPickup", "pickups");
                    Assert.That(zone.FindProperty("boss").objectReferenceValue,
                        Is.EqualTo(i == lamps.Length ? boss : null));
                }

                Assert.That(OfType("EncounterGate"), Has.Length.EqualTo(2));
                Assert.That(OfType("ShieldPassageGate"), Has.Length.EqualTo(1));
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
