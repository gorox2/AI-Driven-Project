using UnityEngine;

namespace CaveOfGold.Hook
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DeadEndHookReminder : MonoBehaviour
    {
        private const string Reminder = "i left my hook in the car, better go grab it";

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

        private void OnGUI()
        {
            if (!delivered || Time.unscaledTime >= reminderUntil)
            {
                return;
            }

            float width = Mathf.Min(460f, Screen.width - 24f);
            var style = new GUIStyle(GUI.skin.box) { wordWrap = true };
            GUI.Box(new Rect((Screen.width - width) / 2f, Screen.height - 130f, width, 36f),
                Reminder, style);
        }
    }
}
