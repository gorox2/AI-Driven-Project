using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CaveOfGold.Tests
{
    public sealed class IronWardenTests
    {
        // The test asmdef cannot reference Assembly-CSharp.
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private GameObject root, player, wall;
        private Component boss;
        private Type type;
        private Vector3 origin;

        private void Call(string name, params object[] args) => type.GetMethod(name, Private).Invoke(boss, args);
        private T Read<T>(string name) => (T)type.GetProperty(name).GetValue(boss);
        private string Phase => Read<object>("AttackPhase").ToString();
        private void Tick(float now, float dt = .02f)
        {
            Physics.SyncTransforms();
            Call("Tick", now, dt);
        }

        [SetUp]
        public void SetUp()
        {
            root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Game/Prefabs/PF_IronWarden.prefab"), Vector3.up * 500, Quaternion.identity);
            boss = root.GetComponent("MinigunBoss");
            type = boss.GetType();
            Call("Awake");
            origin = ((Transform)type.GetField("shotOrigin", Private).GetValue(boss)).position;
            player = new GameObject("Sight target", typeof(BoxCollider));
            player.transform.position = origin + Vector3.left * 6;
            type.GetField("playerCollider", Private).SetValue(boss, player.GetComponent<BoxCollider>());
            wall = new GameObject("Cover", typeof(BoxCollider));
            wall.transform.position = origin + Vector3.left * 3;
            wall.transform.localScale = new Vector3(1, 8, 1);
            wall.SetActive(false);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(wall);
        }

        [Test]
        public void VisualUsesApprovedClipsWithoutAddingGameplayColliders()
        {
            var animator = root.GetComponentInChildren<Animator>();
            Assert.That(animator.applyRootMotion, Is.False);
            Assert.That(animator.GetComponentsInChildren<Collider>(true), Is.Empty);
            var visual = animator.GetComponent("WardenVisual");
            var clips = (AnimationClip[])visual.GetType().GetField("clips", Private).GetValue(visual);
            var names = new[] { "Brace", "SpinUp", "Fire", "Recover", "Death" };
            Assert.That(clips.Length, Is.EqualTo(names.Length));
            for (int i = 0; i < names.Length; i++)
            {
                Assert.That(clips[i].name, Is.EqualTo("AN_Warden_" + names[i]));
                Assert.That(clips[i].isLooping, Is.EqualTo(i == 0 || i == 2));
            }
        }

        [Test]
        public void CoverBlocksAcquisitionAndShotsButNeverCancelsTheCycle()
        {
            wall.SetActive(true);
            Tick(0);
            Assert.That(Phase, Is.EqualTo("Idle"));
            wall.SetActive(false);
            Tick(1);
            wall.SetActive(true);
            player.transform.position += Vector3.up * 3;
            Tick(2.49f);
            Assert.That(Phase, Is.EqualTo("SpinUp"));
            Tick(2.5f);
            Assert.That(Read<bool>("IsFiring"), Is.True);
            Assert.That(root.GetComponentInChildren<LineRenderer>().GetPosition(1).x,
                Is.EqualTo(origin.x - 2.5f).Within(.001f));
            Tick(6.49f);
            Assert.That(Read<Vector3>("AimDirection"), Is.EqualTo(Vector3.left));
            Tick(6.5f);
            Assert.That(Phase, Is.EqualTo("Recovery"));
            Tick(8.99f);
            Assert.That(Phase, Is.EqualTo("Recovery"));
            Tick(9);
            Assert.That(Phase, Is.EqualTo("Idle"));
            wall.SetActive(false);
            Tick(9.1f);
            Assert.That(Phase, Is.EqualTo("SpinUp"));
        }

        [Test]
        public void TrackingIsCappedDuringSpinUpAndReacquisition()
        {
            Tick(0);
            player.transform.position += Vector3.up * 3;
            Tick(.1f, .1f);
            Assert.That(Vector3.Angle(Vector3.left, Read<Vector3>("AimDirection")), Is.EqualTo(3.2f).Within(.01f));
            wall.SetActive(true);
            player.transform.position -= Vector3.up * 6;
            Tick(1.5f, 1.4f);
            var before = Read<Vector3>("AimDirection");
            Assert.That(before.y, Is.GreaterThan(.4f));
            wall.SetActive(false);
            Tick(1.6f, .1f);
            var after = Read<Vector3>("AimDirection");
            Assert.That(after.y, Is.LessThan(before.y));
            Assert.That(Vector3.Angle(before, after), Is.EqualTo(3.2f).Within(.01f));
        }

        [TestCase(700)]
        [TestCase(720)]
        public void ArmorSignalsOnceWithoutInterruptingAndRearmsOnRetry(int damage)
        {
            int count = 0;
            type.GetEvent("ArmorThresholdReached").AddEventHandler(boss, new Action(() => count++));
            Tick(0);
            wall.SetActive(true);
            Tick(1.5f);
            Call("TakeHit", 680);
            Assert.That(count, Is.Zero);
            Call("TakeHit", damage - 680);
            Assert.That(count, Is.EqualTo(1));
            Call("TakeHit", 40);
            Assert.That(count, Is.EqualTo(1));
            Assert.That(Read<int>("CurrentHealth"), Is.EqualTo(960 - damage));
            Assert.That(Read<bool>("IsFiring"), Is.True);
            Call("ResetEncounter");
            Assert.That(Phase, Is.EqualTo("Idle"));
            Assert.That(Read<int>("CurrentHealth"), Is.EqualTo(1000));
            Call("TakeHit", damage);
            Assert.That(count, Is.EqualTo(2));
        }

        [TestCase("Idle")]
        [TestCase("SpinUp")]
        [TestCase("Firing")]
        [TestCase("Recovery")]
        public void OnlyLethalDamageCancelsEachPhase(string phase)
        {
            if (phase != "Idle") Tick(0);
            wall.SetActive(true);
            if (phase == "Firing" || phase == "Recovery") Tick(1.5f);
            if (phase == "Recovery") Tick(5.5f);
            Call("TakeHit", 40);
            Assert.That(Phase, Is.EqualTo(phase));
            Call("TakeHit", 960);
            Assert.That(Phase, Is.EqualTo("Defeated"));
            Assert.That(Read<bool>("IsFiring"), Is.False);
            Assert.That(root.activeSelf, Is.False);
            Assert.That(root.GetComponentInChildren<LineRenderer>(true).enabled, Is.False);
        }
    }
}
