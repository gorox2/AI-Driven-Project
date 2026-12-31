using CaveOfGold.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveOfGold.Movement
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.5f;
        [SerializeField] private LayerMask groundLayers = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0f)] private float releaseAirAcceleration = 14f;

        private Rigidbody body;
        private CapsuleCollider capsule;
        private int horizontalInput;
        private bool jumpRequested;
        private bool swingControlsMovement;
        internal bool HasMoved { get; private set; }
        internal bool HasJumped { get; private set; }
        private bool preservingReleaseMomentum;
        private bool falling;

        public void BeginSwing()
        {
            swingControlsMovement = true;
            preservingReleaseMomentum = false;
            jumpRequested = false;
        }

        public void EndSwing()
        {
            swingControlsMovement = false;
            preservingReleaseMomentum = true;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            capsule = GetComponent<CapsuleCollider>();
            body.constraints |= RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }

        private void Update()
        {
            if (Menu.GameMenu.InputBlocked) return;
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                horizontalInput = 0;
                jumpRequested = false;
                return;
            }

            int left = keyboard.aKey.isPressed ? 1 : 0;
            int right = keyboard.dKey.isPressed ? 1 : 0;
            horizontalInput = right - left;

            if (!swingControlsMovement && keyboard.spaceKey.wasPressedThisFrame && IsGrounded())
            {
                jumpRequested = true;
            }
        }

        private void FixedUpdate()
        {
            falling = body.linearVelocity.y < -1f;
            if (swingControlsMovement)
            {
                return;
            }

            Vector3 velocity = body.linearVelocity;
            if (preservingReleaseMomentum && IsGrounded())
            {
                preservingReleaseMomentum = false;
            }

            if (!preservingReleaseMomentum)
            {
                velocity.x = horizontalInput * moveSpeed;
            }
            else if (horizontalInput != 0)
            {
                velocity.x = Mathf.MoveTowards(velocity.x, horizontalInput * moveSpeed,
                    releaseAirAcceleration * Time.fixedDeltaTime);
            }

            if (jumpRequested && IsGrounded())
            {
                HasJumped = true;
                GameAudio.Cue("Voice_Effort", .61f);
                velocity.y = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);
            }

            jumpRequested = false;
            if (horizontalInput != 0 && Mathf.Abs(velocity.x) > 0f) HasMoved = true;
            body.linearVelocity = velocity;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!falling || collision.contactCount == 0) return;
            var contact = collision.GetContact(0);
            if (contact.normal.y <= .5f) return;
            CombatEffects.Landing(contact.point);
            falling = false;
        }

        private void OnDisable()
        {
            falling = false;
            preservingReleaseMomentum = false;
            horizontalInput = 0;
            jumpRequested = false;
        }

        internal bool IsGrounded()
        {
            if (body.linearVelocity.y > 0.01f)
            {
                return false;
            }

            // Start inside the upright capsule and sweep down just beyond its feet.
            Bounds bounds = capsule.bounds;
            float radius = Mathf.Min(bounds.extents.x, bounds.extents.z) * 0.9f;
            float distance = bounds.extents.y - radius + 0.05f;
            return Physics.SphereCast(
                bounds.center, radius, Vector3.down, out RaycastHit hit,
                distance, groundLayers, QueryTriggerInteraction.Ignore)
                && hit.normal.y > 0.5f;
        }
    }
}
