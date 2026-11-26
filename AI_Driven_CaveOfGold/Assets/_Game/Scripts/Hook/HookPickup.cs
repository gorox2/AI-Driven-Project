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
        [SerializeField, Min(0f)] private float confirmationDuration = 1.5f;

        private InputAction interact;
        private bool inRange;
        private float confirmationUntil;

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
                confirmationUntil = Time.unscaledTime + confirmationDuration;
            }
        }

        private void OnGUI()
        {
            string prompt = enemyPullUpgrade ? "E — Learn enemy pull" : "E — Pick up hook";
            string confirmation = enemyPullUpgrade ? "Enemy pull unlocked" : "Hook acquired";
            string message = inRange ? prompt : Time.unscaledTime < confirmationUntil ? confirmation : null;
            if (message != null)
            {
                GUI.Box(new Rect((Screen.width - 200f) / 2f, Screen.height - 75f, 200f, 28f), message);
            }
        }
    }
}
