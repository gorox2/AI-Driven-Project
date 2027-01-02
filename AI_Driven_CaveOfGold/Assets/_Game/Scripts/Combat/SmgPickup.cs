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
        private MeshRenderer pickupMesh;
        private bool inRange;
        internal bool CanInteract => inRange && isActiveAndEnabled && !playerWeapons.HasSmg;
        internal event System.Action Collected;

        private void Awake()
        {
            interact = inputActions.FindAction("Player/Interact", throwIfNotFound: true).Clone();
        }

        private void Start()
        {
            pickupMesh = CombatEffects.PickupMesh(marker);
            if (!pickupMesh) return;
            // Lift the dark metal against the passage wall without changing the equipped weapon.
            var properties = new MaterialPropertyBlock();
            pickupMesh.GetPropertyBlock(properties);
            properties.SetColor("_BaseColor", new Color(2f, 1.9f, 1.7f));
            pickupMesh.SetPropertyBlock(properties);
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
                CombatEffects.Gold(pickupMesh ? pickupMesh.bounds.center : marker.transform.position);
                marker.SetActive(false);
                inRange = false;
                Collected?.Invoke();
            }
        }
    }
}
