using UnityEngine;

namespace CaveOfGold.Hook
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DeadEndHookReminder : MonoBehaviour
    {
        internal bool Showing => delivered && Time.unscaledTime < reminderUntil;

        [SerializeField] private HookPickup carPickup;
        [SerializeField, Min(0.1f)] private float reminderDuration = 4f;

        private bool delivered;
        private float reminderUntil;

        private void OnTriggerEnter(Collider other)
        {
            if (delivered || !other.attachedRigidbody ||
                !other.attachedRigidbody.TryGetComponent(out HookSwing playerHook) || playerHook.HasHook)
            {
                return;
            }

            delivered = true;
            reminderUntil = Time.unscaledTime + reminderDuration;
            carPickup.enabled = true;
        }
    }
}
