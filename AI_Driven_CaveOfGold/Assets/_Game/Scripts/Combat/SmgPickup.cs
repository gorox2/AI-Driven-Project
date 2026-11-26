using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveOfGold.Combat
{
    public sealed class SmgPickup : MonoBehaviour
    {
        [SerializeField] private PlayerWeapons playerWeapons;
        [SerializeField] private GameObject marker;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField, Min(0f)] private float pickupRange = 1.5f;
        [SerializeField, Min(0f)] private float confirmationDuration = 1.5f;

        private InputAction interact;
        private bool inRange;
        private float confirmationUntil;

        private void Awake()
        {
            interact = inputActions.FindAction("Player/Interact", throwIfNotFound: true).Clone();
        }

        private void OnEnable() => interact.Enable();

        private void OnDisable() => interact.Disable();

        private void OnDestroy() => interact.Dispose();

        private void Update()
        {
            if (playerWeapons.HasSmg)
            {
                return;
            }

            Vector2 offset = playerWeapons.transform.position - marker.transform.position;
            inRange = offset.sqrMagnitude <= pickupRange * pickupRange;
            if (inRange && interact.WasPressedThisFrame())
            {
                playerWeapons.UnlockSmg();
                marker.SetActive(false);
                inRange = false;
                confirmationUntil = Time.unscaledTime + confirmationDuration;
            }
        }

        private void OnGUI()
        {
            string message = inRange ? "E — Pick up SMG" :
                Time.unscaledTime < confirmationUntil ? "SMG unlocked · 2 to equip" : null;
            if (message != null)
            {
                GUI.Box(new Rect((Screen.width - 200f) / 2f, Screen.height - 75f, 200f, 28f), message);
            }
        }
    }
}
