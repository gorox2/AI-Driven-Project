using System;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RetryZone : MonoBehaviour
    {
        [field: SerializeField] internal bool IsCheckpoint { get; private set; }
        [SerializeField] private Transform destination;
        [SerializeField] private FirearmSoldier[] encounter;
        [SerializeField] private ShieldSoldier[] shieldEncounter = Array.Empty<ShieldSoldier>();

        [SerializeField] private MinigunBoss boss;
        [SerializeField] private HealthPickup[] pickups = Array.Empty<HealthPickup>();

        internal Vector3 Destination => destination.position;

#if UNITY_EDITOR
        public bool IsStartPoint => IsCheckpoint && destination;
#endif

        private void OnTriggerEnter(Collider other)
        {
            if (other.attachedRigidbody && other.attachedRigidbody.TryGetComponent(out TokenHealth token))
            {
                token.EnterZone(this);
            }
        }

        internal void ResetEncounter()
        {
            foreach (var pickup in pickups) pickup.gameObject.SetActive(true);
            if (boss)
            {
                boss.ResetEncounter();
            }

            foreach (FirearmSoldier soldier in encounter)
            {
                soldier.ResetEncounter();
            }

            foreach (ShieldSoldier soldier in shieldEncounter)
            {
                soldier.ResetEncounter();
            }
        }
    }
}
