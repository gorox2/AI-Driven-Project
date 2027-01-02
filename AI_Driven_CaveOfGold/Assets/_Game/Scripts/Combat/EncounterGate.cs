using UnityEngine;

namespace CaveOfGold.Combat
{
    public sealed class EncounterGate : MonoBehaviour
    {
        [SerializeField] private FirearmSoldier[] rifles;
        [SerializeField] private ShieldSoldier[] shields;
        [SerializeField] private GameObject shutter;

        internal Transform RemainingGuard { get; private set; }

        private Transform FindGuard()
        {
            foreach (var rifle in rifles)
                if (rifle.CurrentHealth > 0) return rifle.transform;
            foreach (var shield in shields)
                if (shield.CurrentHealth > 0) return shield.transform;
            return null;
        }

        private void LateUpdate()
        {
            RemainingGuard = FindGuard();
            bool closed = RemainingGuard != null;
            if (shutter.activeSelf == closed) return;
            shutter.SetActive(closed);
            if (!closed) GameAudio.Cue("Gate", .48f, transform.position);
        }
    }
}
