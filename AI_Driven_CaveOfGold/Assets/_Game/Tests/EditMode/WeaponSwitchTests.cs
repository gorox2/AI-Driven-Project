using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using UnityEngine;

namespace CaveOfGold.Tests
{
    public sealed class WeaponSwitchTests
    {
        // The Editor test assembly cannot reference Assembly-CSharp directly.
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly Type type = Type.GetType("CaveOfGold.Combat.PlayerWeapons, Assembly-CSharp", true);
        private GameObject token;
        private Component weapons;

        [SetUp]
        public void SetUp()
        {
            token = new GameObject("Weapon test");
            token.SetActive(false);
            weapons = token.AddComponent(type);
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(token);

        private object Call(string name, params object[] args) => type.GetMethod(name, Members).Invoke(weapons, args);
        private bool State(string name) => (bool)type.GetProperty(name, Members).GetValue(weapons);
        private bool Trigger(bool pressed, bool held) => (bool)Call("WantsShot", pressed, held);

        private Vector3 AimAt(Vector3 offset, bool continuing)
        {
            Call("UpdateAim", offset, continuing);
            return (Vector3)type.GetProperty("AimPoint", Members).GetValue(weapons) - token.transform.position;
        }

        [Test]
        public void AimFreezesAtSegmentEntryAndFollowsTokenUntilExit()
        {
            Call("UpdateAim", new Vector3(2f, .6f), false);
            var entry = new Vector3(.8f, .6f);
            Assert.Less(Vector3.Distance(entry, AimAt(new Vector3(-.2f, .6f), true)), .0001f);
            token.transform.position = new Vector3(3f, -1f);
            Assert.Less(Vector3.Distance(entry, AimAt(Vector3.down * .9f, true)), .0001f);
            Assert.Less(Vector3.Distance(entry, AimAt(Vector3.zero, false)), .0001f);
            Call("UpdateAim", Vector3.left * 1.01f, true);
            Assert.IsFalse(State("AimLocked"));
            Assert.Less(Vector3.Distance(Vector3.left * 1.01f, AimAt(Vector3.zero, false)), .0001f);
        }

        [TestCase(1f)]
        [TestCase(-1f)]
        public void FirstAimInsideUsesFacingAndConfiguredRadius(float facing)
        {
            type.GetField("facing", Members).SetValue(weapons, facing);
            type.GetField("minimumAimRadius", Members).SetValue(weapons, 1.25f);
            Assert.AreEqual(Vector3.right * (1.25f * facing), AimAt(Vector3.up * 1.1f, false));
        }

        [TestCase(.68f, .24f, .5f)]
        [TestCase(-.68f, .24f, .5f)]
        [TestCase(.78f, .475f, .25f)]
        [TestCase(-.78f, .475f, .25f)]
        [TestCase(.68f, .24f, 1f)]
        public void LockedShotUsesMuzzleAndBoundaryDespiteMouseInside(float x, float barrel, float fraction)
        {
            var center = new Vector3(600f, 600f, 0f);
            token.transform.position = center;
            var camera = new GameObject("Close aim camera").AddComponent<Camera>();
            camera.transform.SetParent(token.transform);
            camera.orthographic = true;
            camera.transform.rotation = Quaternion.Euler(15f, 0f, 0f);
            camera.transform.position = center - camera.transform.forward * 10f;
            var trace = token.AddComponent<LineRenderer>();
            trace.useWorldSpace = true;
            trace.positionCount = 2;
            var muzzle = center + new Vector3(x, .36f, -.14f);
            Vector2 cursor = camera.WorldToScreenPoint(center + Vector3.right * Mathf.Sign(x));
            type.GetField("aimCamera", Members).SetValue(weapons, camera);
            type.GetField("shotTrace", Members).SetValue(weapons, trace);
            Vector2 raw = camera.WorldToScreenPoint(center + Vector3.right * (x * fraction));
            type.GetField("aimScreenPoint", Members).SetValue(weapons, raw);
            token.SetActive(true);
            Call("UpdateAim", Vector3.right * Mathf.Sign(x) * 2f, false);
            Call("UpdateAim", Vector3.right * (x * fraction), true);
            type.GetField("shotRequested", Members).SetValue(weapons, true);
            Call("FireFromPose", muzzle - Vector3.right * Mathf.Sign(x) * barrel, muzzle);

            Vector2 start = camera.WorldToScreenPoint(trace.GetPosition(0));
            Vector2 end = camera.WorldToScreenPoint(trace.GetPosition(1));
            Assert.Less(Vector2.Distance(start, camera.WorldToScreenPoint(muzzle)), .1f);
            Assert.Greater((end.x - cursor.x) * Mathf.Sign(x), 0f);
            Assert.Less(Mathf.Abs(Vector2.Dot(cursor - start, Vector2.Perpendicular((end - start).normalized))), .1f);
            Assert.AreEqual(20f, Vector3.Distance(trace.GetPosition(0), trace.GetPosition(1)), .001f);
        }

        [TestCase(1.31f, false)]
        [TestCase(1.12f, true)]
        public void TiltedCameraTraceUsesCursorAndOnlyStopsWhenIntercepted(float cursorHeight, bool blocked)
        {
            // Isolate the test line from any colliders in the open scene.
            var origin = new Vector3(600f, 600f, 0f);
            token.transform.position = origin;
            var camera = new GameObject("Tilted camera").AddComponent<Camera>();
            camera.transform.SetParent(token.transform);
            camera.orthographic = true;
            camera.transform.rotation = Quaternion.Euler(15f, 0f, 0f);
            camera.transform.position = origin - camera.transform.forward * 10f;
            var trace = token.AddComponent<LineRenderer>();
            trace.positionCount = 2;
            trace.useWorldSpace = true;
            var cover = new GameObject("Cover");
            try
            {
                cover.transform.position = origin + new Vector3(4f, .64f, 0f);
                cover.AddComponent<BoxCollider>().size = new Vector3(.75f, 1.28f, 3f);
                Physics.SyncTransforms();
                Vector2 cursor = camera.WorldToScreenPoint(origin + new Vector3(4f, cursorHeight, 0f));
                type.GetField("aimCamera", Members).SetValue(weapons, camera);
                type.GetField("shotTrace", Members).SetValue(weapons, trace);
                type.GetField("aimScreenPoint", Members).SetValue(weapons, cursor);
                token.SetActive(true);
                type.GetField("shotRequested", Members).SetValue(weapons, true);
                var muzzle = origin + new Vector3(.68f, 1.48f, -.14f);
                Call("FireFromPose", muzzle - Vector3.right * .24f, muzzle);
                Vector2 start = camera.WorldToScreenPoint(trace.GetPosition(0));
                Vector2 end = camera.WorldToScreenPoint(trace.GetPosition(1));
                Assert.Less(Vector2.Distance(start, camera.WorldToScreenPoint(muzzle)), .1f);
                Assert.Less(Mathf.Abs(Vector2.Dot(cursor - start, Vector2.Perpendicular((end - start).normalized))), .1f);
                if (blocked) Assert.AreEqual(origin.x + 3.625f, trace.GetPosition(1).x, .001f);
                else Assert.Greater(trace.GetPosition(1).x, origin.x + 4.375f);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(cover);
            }
        }

        [Test]
        public void KroskowBindsBothGripsAndAnIsolatedSwitchClip()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Kroskow.unity");
            try
            {
                var rig = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                    .Single(component => component && component.GetType().FullName == "CaveOfGold.Movement.WeaponPose");
                using var pose = new SerializedObject(rig);
                using var player = new SerializedObject(rig.GetComponentInParent(type));
                Assert.IsTrue(player.FindProperty("useSwitchAnimationEvent").boolValue);
                var python = (Transform)pose.FindProperty("python").objectReferenceValue;
                var mp5 = (Transform)pose.FindProperty("mp5").objectReferenceValue;
                Assert.IsTrue(python.Find("Grip/Muzzle") && mp5.Find("Grip/Muzzle") && mp5.Find("Grip/SupportGrip"));
                Assert.IsTrue(python.gameObject.activeSelf && !mp5.gameObject.activeSelf);
                var controller = (UnityEditor.Animations.AnimatorController)rig.GetComponent<Animator>().runtimeAnimatorController;
                var layer = controller.layers.Single(item => item.name == "Weapon switch");
                Assert.IsFalse(layer.avatarMask.GetHumanoidBodyPartActive(AvatarMaskBodyPart.Root));
                var clip = (AnimationClip)layer.stateMachine.states.Single(item => item.state.name == "Exchange").state.motion;
                Assert.AreEqual(.25f, clip.length, .001f);
                Assert.AreEqual(new[] { "ExchangeModel", "OnWeaponSwitchReady" }, clip.events.Select(evt => evt.functionName));
                Assert.AreEqual(clip.length, clip.events[1].time, .001f);
                Assert.AreEqual(pose.FindProperty("switchMotion").objectReferenceValue,
                    rig.transform.Find(AnimationUtility.GetCurveBindings(clip).Single().path));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void LockedAndRepeatedSelectionsDoNotChangeOrExtendSwitch()
        {
            Call("SelectWeapon", true, 0f);
            Assert.IsFalse(State("IsSwitching"));
            Call("UnlockSmg");
            Call("SelectWeapon", true, 1f);
            Call("SelectWeapon", false, 1.1f);
            Assert.IsTrue(State("SmgSelected"));
            Assert.IsFalse(Trigger(false, true));
            Call("UpdateSwitch", 1.249f);
            Assert.IsTrue(State("IsSwitching"));
            Call("UpdateSwitch", 1.25f);
            Assert.IsTrue(Trigger(false, true));
            Call("SelectWeapon", true, 2f);
            Assert.IsFalse(State("IsSwitching"));
        }

        [Test]
        public void AnimationEventControlsReadinessAndRestoresHeldAimOnce()
        {
            int starts = 0, ready = 0;
            type.GetEvent("SwitchStarted", Members).GetAddMethod(true).Invoke(weapons, new object[] { (Action)(() => starts++) });
            type.GetEvent("WeaponReady", Members).GetAddMethod(true).Invoke(weapons, new object[] { (Action)(() => ready++) });
            type.GetField("useSwitchAnimationEvent", Members).SetValue(weapons, true);
            type.GetField("isAiming", Members).SetValue(weapons, true);
            Call("UnlockSmg");
            Call("SelectWeapon", true, 0f);
            Call("UpdateSwitch", 2f);
            Assert.IsTrue(State("HasAimIntent"));
            Assert.IsFalse(State("IsAiming"));
            Assert.IsFalse(Trigger(true, true));
            var relay = token.AddComponent(Type.GetType("CaveOfGold.Movement.TokenAnimation, Assembly-CSharp", true));
            relay.GetType().GetField("weapons", Members).SetValue(relay, weapons);
            var signal = relay.GetType().GetMethod("OnWeaponSwitchReady");
            signal.Invoke(relay, null);
            signal.Invoke(relay, null);
            Assert.AreEqual(1, starts);
            Assert.AreEqual(1, ready);
            Assert.IsTrue(State("IsAiming"));
            Assert.IsTrue(Trigger(false, true));
        }

        [Test]
        public void RevolverDiscardsTransitionClicksAndRequiresNewPress()
        {
            Call("UnlockSmg");
            Call("SelectWeapon", true, 0f);
            Call("UpdateSwitch", .25f);
            Call("SelectWeapon", false, 1f);
            Assert.IsFalse(Trigger(true, true));
            Call("UpdateSwitch", 1.25f);
            Assert.IsFalse(Trigger(false, true));
            Assert.IsTrue(Trigger(true, true));
            Assert.IsFalse(Trigger(false, true));
        }

        [Test]
        public void DisableClearsPendingFireButRetainsSelectionAndUnlock()
        {
            type.GetField("shotTrace", Members).SetValue(weapons, token.AddComponent<LineRenderer>());
            Call("UnlockSmg");
            Call("SelectWeapon", true, 0f);
            Assert.IsFalse(Trigger(true, true));
            Call("OnDisable");
            Assert.IsTrue(State("HasSmg"));
            Assert.IsTrue(State("SmgSelected"));
            Assert.IsFalse(State("IsSwitching"));
            Assert.IsFalse(Trigger(false, true));
        }
    }
}
