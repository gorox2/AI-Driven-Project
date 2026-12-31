using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveOfGold.Hook
{
    public sealed class HookPickup : MonoBehaviour
    {
        [SerializeField] private HookSwing playerHook;
        [SerializeField] private bool enemyPullUpgrade;
        [SerializeField] private GameObject marker;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField, Min(0f)] private float pickupRange = 1.5f;

        private InputAction interact;
        private bool inRange;
        internal bool CanInteract => inRange && isActiveAndEnabled && !IsCollected;
        internal bool IsPullUpgrade => enemyPullUpgrade;
        internal event System.Action Collected;

        private void Awake()
        {
            interact = inputActions.FindAction("Player/Interact", throwIfNotFound: true).Clone();
        }

        private bool IsCollected => enemyPullUpgrade ? playerHook.HasEnemyPull : playerHook.HasHook;

        private void Start() => marker.SetActive(!IsCollected);

        private void OnEnable() => interact.Enable();

        private void OnDisable() => interact.Disable();

        private void OnDestroy() => interact.Dispose();

        private void Update()
        {
            if (Menu.GameMenu.InputBlocked) return;
            if (IsCollected || (enemyPullUpgrade && !playerHook.HasHook))
            {
                return;
            }

            Vector2 offset = playerHook.transform.position - marker.transform.position;
            inRange = offset.sqrMagnitude <= pickupRange * pickupRange;
            if (inRange && interact.WasPressedThisFrame())
            {
                if (enemyPullUpgrade)
                {
                    playerHook.UnlockEnemyPull();
                }
                else
                {
                    playerHook.AcquireHook();
                }
                marker.SetActive(false);
                inRange = false;
                Collected?.Invoke();
            }
        }
    }
}
