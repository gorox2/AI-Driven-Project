using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveOfGold.Combat
{
    public sealed class PlayerWeapons : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private LineRenderer shotTrace;
        [SerializeField, Min(0.01f)] private float shotRange = 20f;
        [SerializeField, Min(0f)] private float shotInterval = 0.25f;
        [SerializeField, Min(0.01f)] private float smgShotInterval = 0.125f;
        [SerializeField, Min(0f)] private float traceDuration = 0.10f;

        private Vector2 aimScreenPoint;
        private bool isAiming;
        private bool smgEquipped;
        private bool smgTriggerHeld;
        private float nextShotTime;
        private float traceUntil;

        internal bool HasSmg { get; private set; }
        internal bool IsAiming => isAiming;
        internal LineRenderer ShotTrace => shotTrace;
        internal Vector3 AimDirection { get; private set; }
        internal float LastShotTime { get; private set; } = float.NegativeInfinity;

        internal void UnlockSmg() => HasSmg = true;

        private void Awake()
        {
            shotTrace.useWorldSpace = true;
            shotTrace.positionCount = 2;
            shotTrace.enabled = false;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            bool wasSmgEquipped = smgEquipped;
            if (keyboard != null)
            {
                if (keyboard.digit1Key.wasPressedThisFrame)
                {
                    smgEquipped = false;
                }
                else if (HasSmg && keyboard.digit2Key.wasPressedThisFrame)
                {
                    smgEquipped = true;
                }
            }

            bool weaponChanged = smgEquipped != wasSmgEquipped;
            isAiming = false;
            if (mouse == null || keyboard?.leftCtrlKey.isPressed != true)
            {
                smgTriggerHeld = false;
                return;
            }

            aimScreenPoint = mouse.position.ReadValue();
            if (!aimCamera.pixelRect.Contains(aimScreenPoint))
            {
                smgTriggerHeld = false;
                return;
            }

            Vector3 origin = transform.position;
            var aimPlane = new Plane(Vector3.forward, origin);
            Ray cursorRay = aimCamera.ScreenPointToRay(aimScreenPoint);
            if (!aimPlane.Raycast(cursorRay, out float distance))
            {
                smgTriggerHeld = false;
                return;
            }

            isAiming = true;
            bool freshPress = !weaponChanged && mouse.leftButton.wasPressedThisFrame;
            smgTriggerHeld = smgEquipped && !weaponChanged && mouse.leftButton.isPressed
                && (freshPress || smgTriggerHeld);
            bool wantsShot = smgEquipped ? smgTriggerHeld : freshPress;
            Vector3 direction = cursorRay.GetPoint(distance) - origin;
            AimDirection = direction.normalized;
            if (wantsShot && Time.time >= nextShotTime
                && direction.sqrMagnitude > 0.000001f)
            {
                Fire(origin, direction.normalized);
            }
        }

        private void Fire(Vector3 origin, Vector3 direction)
        {
            LastShotTime = Time.time;
            float endDistance = shotRange;
            ShotTarget hitTarget = null;
            // Practice targets use triggers so they do not interfere with traversal.
            foreach (RaycastHit hit in Physics.RaycastAll(origin, direction, shotRange,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                if (hit.distance >= endDistance || hit.collider.transform.IsChildOf(transform))
                {
                    continue;
                }

                ShotTarget target = hit.collider.GetComponentInParent<ShotTarget>();
                if (hit.collider.isTrigger && !target)
                {
                    continue;
                }

                endDistance = hit.distance;
                hitTarget = target;
            }

            if (hitTarget)
            {
                hitTarget.ReceiveHit();
            }

            // Render toward the camera so the trace remains visible over the graybox props.
            Vector3 displayOffset = Vector3.back * 0.65f;
            shotTrace.SetPosition(0, origin + displayOffset);
            shotTrace.SetPosition(1, origin + direction * endDistance + displayOffset);
            shotTrace.enabled = true;
            traceUntil = Time.time + traceDuration;
            nextShotTime = Time.time + (smgEquipped ? smgShotInterval : shotInterval);
        }

        private void LateUpdate()
        {
            if (Time.time >= traceUntil)
            {
                shotTrace.enabled = false;
            }
        }

        private void OnDisable()
        {
            isAiming = false;
            smgTriggerHeld = false;
            shotTrace.enabled = false;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(16f, 16f, 106f, 28f), smgEquipped ? "SMG" : "Revolver");
            if (!isAiming || Event.current.type != EventType.Repaint)
            {
                return;
            }

            float x = aimScreenPoint.x;
            float y = Screen.height - aimScreenPoint.y;
            GUI.DrawTexture(new Rect(x - 7f, y - 1f, 14f, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(x - 1f, y - 7f, 2f, 14f), Texture2D.whiteTexture);
        }
    }
}
