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

        private InputAction interact;
        private bool inRange;
        internal bool CanInteract => inRange && isActiveAndEnabled && !playerWeapons.HasSmg;
        internal event System.Action Collected;

        private void Awake()
        {
            interact = inputActions.FindAction("Player/Interact", throwIfNotFound: true).Clone();
        }

        private void OnEnable() => interact.Enable();

        private void OnDisable() => interact.Disable();

        private void OnDestroy() => interact.Dispose();

        private void Update()
        {
            if (Menu.GameMenu.InputBlocked) return;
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
                Collected?.Invoke();
            }
        }
    }
}
