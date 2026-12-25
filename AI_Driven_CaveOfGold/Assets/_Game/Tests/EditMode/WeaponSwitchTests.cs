using System;
using System.Reflection;
using NUnit.Framework;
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
