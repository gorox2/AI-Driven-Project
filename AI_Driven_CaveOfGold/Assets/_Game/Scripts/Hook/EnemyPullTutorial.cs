using CaveOfGold.Combat;
using UnityEngine;

namespace CaveOfGold.Hook
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class EnemyPullTutorial : MonoBehaviour
    {
        [SerializeField] private HookSwing playerHook;
        internal event System.Action Unlocked;

        private void OnTriggerEnter(Collider other)
        {
            if (playerHook.HasEnemyPull || !playerHook.HasHook || !playerHook.isActiveAndEnabled ||
                !other.attachedRigidbody || other.attachedRigidbody.gameObject != playerHook.gameObject)
            {
                return;
            }

            playerHook.UnlockEnemyPull();
            CombatEffects.Gold(other.bounds.center);
            Unlocked?.Invoke();
        }
    }
}
