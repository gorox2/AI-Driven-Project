using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveOfGold.Combat
{
    public sealed class PlayerWeapons : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField, Min(.01f)] private float minimumAimRadius = 1f;
        [SerializeField] private LineRenderer shotTrace;
        [SerializeField, Min(0.01f)] private float shotRange = 20f;
        [SerializeField, Min(0f)] private float shotInterval = 0.25f;
        [SerializeField, Min(0.01f)] private float smgShotInterval = 0.125f;
        [SerializeField, Min(0f)] private float traceDuration = 0.10f;
        [SerializeField, Min(0.01f)] private float switchAnimationDuration = 0.25f;
        [Tooltip("Enable when the switch clip sends OnWeaponSwitchReady on TokenAnimation.")]
        [SerializeField] private bool useSwitchAnimationEvent;
        private float switchEndTime;

        private Vector2 aimScreenPoint;
        internal Vector2 CrosshairPosition => AimLocked ? (Vector2)aimCamera.WorldToScreenPoint(AimPoint) : aimScreenPoint;
        private Vector3 lastAimOffset;
        private Rigidbody body;
        private float facing = 1f;
        internal bool AimLocked { get; private set; }
        private bool isAiming;
        [SerializeField, Min(1)] private int revolverDamage = 40;
        [SerializeField, Min(1)] private int smgDamage = 20;

        private bool smgEquipped;
        private bool smgTriggerHeld;
        private float nextShotTime;
        private const int SmgLightInterval = 3;
        [SerializeField, Min(.01f)] private float pythonTraceLength = 2.6f;
        [SerializeField, Min(.01f)] private float smgTraceLength = 1.8f;
        private int smgLightCounter;
        private Vector3 traceStart, traceEnd;
        private CombatEffects.Weapon traceWeapon;
        private bool shotRequested;
        internal bool UsesPosedMuzzle { get; set; }

        internal bool HasSmg { get; private set; }
        internal bool HasAimIntent => isAiming;
        internal bool IsAiming => isAiming && !IsSwitching;
        internal bool SmgSelected => smgEquipped;
        internal bool IsSwitching { get; private set; }
        internal float SwitchAnimationDuration => switchAnimationDuration;
        internal event System.Action SwitchStarted;
        internal event System.Action WeaponReady;
        internal event System.Action ShotFired;
        internal LineRenderer ShotTrace => shotTrace;
        internal Vector3 AimDirection { get; private set; }
        internal float LastShotTime { get; private set; } = float.NegativeInfinity;

        internal void UnlockSmg() => HasSmg = true;

#if UNITY_EDITOR
        public bool EditorSmg
        {
            get => HasSmg;
            set
            {
                HasSmg = value;
                if (value || !smgEquipped) return;
                smgTriggerHeld = shotRequested = false;
                CompleteSwitch();
                SelectWeapon(false, Time.time);
                CompleteSwitch();
            }
        }
#endif

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            CombatEffects.Install(this);
            CombatEffects.PrepareLine(shotTrace);
            shotTrace.useWorldSpace = true;
            shotTrace.positionCount = 2;
            shotTrace.enabled = false;
        }

        private void SelectWeapon(bool selectSmg, float now)
        {
            if (IsSwitching || selectSmg == smgEquipped || (selectSmg && !HasSmg)) return;

            smgEquipped = selectSmg;
            IsSwitching = true;
            switchEndTime = now + switchAnimationDuration;
            SwitchStarted?.Invoke();
        }

        internal void CompleteSwitch()
        {
            if (!IsSwitching) return;
            IsSwitching = false;
            WeaponReady?.Invoke();
        }

        private void UpdateSwitch(float now)
        {
            // Existing scenes have no switch clip. Never race a bound animation event.
            if (IsSwitching && !useSwitchAnimationEvent && now >= switchEndTime)
                CompleteSwitch();
        }

        private bool WantsShot(bool pressed, bool held)
        {
            smgTriggerHeld = smgEquipped && held && (pressed || smgTriggerHeld || IsSwitching);
            return !IsSwitching && (smgEquipped ? smgTriggerHeld : pressed);
        }

        private void Update()
        {
            if (Menu.GameMenu.InputBlocked) return;
            shotRequested = false;
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            UpdateSwitch(Time.time);
            if (keyboard != null)
            {
                if (keyboard.digit1Key.wasPressedThisFrame)
                {
                    SelectWeapon(false, Time.time);
                }
                else if (keyboard.digit2Key.wasPressedThisFrame)
                {
                    SelectWeapon(true, Time.time);
                }
            }

            bool wasAiming = isAiming;
            isAiming = false;
            if (body && Mathf.Abs(body.linearVelocity.x) > .05f)
                facing = Mathf.Sign(body.linearVelocity.x);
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

            UpdateAim(cursorRay.GetPoint(distance) - origin, wasAiming && !keyboard.leftCtrlKey.wasPressedThisFrame);
            isAiming = true;
            bool wantsShot = !Menu.GameMenu.FireBlocked &&
                WantsShot(mouse.leftButton.wasPressedThisFrame, mouse.leftButton.isPressed);
            if (wantsShot && Time.time >= nextShotTime)
            {
                if (UsesPosedMuzzle) shotRequested = true;
                else Fire(origin, AimDirection);
            }
        }

        private void UpdateAim(Vector3 pointerOffset, bool wasAiming)
        {
            float radius = minimumAimRadius;
            if (pointerOffset.sqrMagnitude > radius * radius)
            {
                lastAimOffset = pointerOffset;
                AimLocked = false;
            }
            else
            {
                if (lastAimOffset == Vector3.zero)
                    lastAimOffset = Vector3.right * (facing * radius);
                else if (wasAiming && !AimLocked)
                {
                    // Solve the entry point on the segment between samples, even if
                    // the pointer crossed the entire first half of the circle in one frame.
                    Vector3 back = (lastAimOffset - pointerOffset).normalized;
                    float along = Vector3.Dot(pointerOffset, back);
                    float discriminant = along * along + radius * radius - pointerOffset.sqrMagnitude;
                    lastAimOffset = pointerOffset + back * (Mathf.Sqrt(Mathf.Max(0f, discriminant)) - along);
                }
                // Ctrl re-entry inside restores the previous visible offset without resampling.
                AimLocked = true;
            }
            AimDirection = lastAimOffset.normalized;
        }

        // The orthographic camera looks down at the gameplay plane. Preserve screen
        // coordinates when projecting an offset wrist or muzzle onto that plane.
        internal Vector3 OnShotPlane(Vector3 point)
        {
            Vector3 view = aimCamera.transform.forward;
            return point + view * ((transform.position.z - point.z) / view.z);
        }

        internal Vector3 AimPoint => AimLocked ? transform.position + lastAimOffset
            : OnShotPlane(aimCamera.ScreenToWorldPoint(aimScreenPoint));

        internal void FireFromPose(Vector3 grip, Vector3 muzzle)
        {
            if (!shotRequested || !isActiveAndEnabled || IsSwitching) return;
            shotRequested = false;
            Vector3 origin = OnShotPlane(muzzle);
            Vector3 cursor = AimPoint;
            // Include the barrel in the obstruction check when standing against a wall.
            Vector3 direction = (cursor - origin).normalized;
            float barrel = Mathf.Max(0f, Vector3.Dot(origin - OnShotPlane(grip), direction));
            Fire(origin, direction, barrel, muzzle);
        }

        private void Fire(Vector3 origin, Vector3 direction, float barrel = 0f, Vector3? muzzle = null)
        {
            LastShotTime = Time.time;
            ShotFired?.Invoke();
            float endDistance = shotRange;
            ShotTarget hitTarget = null;
            Collider surface = null;
            // Practice targets use triggers so they do not interfere with traversal.
            foreach (RaycastHit hit in Physics.RaycastAll(origin - direction * barrel, direction, shotRange + barrel,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                if (hit.distance - barrel >= endDistance || hit.collider.transform.IsChildOf(transform))
                {
                    continue;
                }

                ShotTarget target = hit.collider.GetComponentInParent<ShotTarget>();
                if (hit.collider.isTrigger && !target)
                {
                    continue;
                }

                endDistance = hit.distance - barrel;
                hitTarget = target;
                surface = hit.collider;
            }

            Vector3 contact = origin + direction * endDistance;
            bool character = false;
            if (hitTarget)
            {
                character = hitTarget.GetComponent<FirearmSoldier>() || hitTarget.GetComponent<ShieldSoldier>();
                if (hitTarget.GetComponentInParent<ShieldSoldier>() && !hitTarget.GetComponent<ShieldSoldier>())
                    GameAudio.Cue("Guard", .55f, origin + direction * endDistance);
                hitTarget.ReceiveHit(smgEquipped ? smgDamage : revolverDamage);
            }
            else if (surface)
            {
                var shield = surface.GetComponentInParent<ShieldSoldier>();
                string cue = shield ? "Guard" : surface.GetComponentInParent<ShieldPassageGate>()
                    ? "Impact_Metal" : "Impact_Solid";
                GameAudio.Cue(cue, .37f, origin + direction * endDistance);
            }

            if (surface) CombatEffects.Impact(surface, contact, direction, character);
            traceWeapon = smgEquipped ? CombatEffects.Weapon.Mp5 : CombatEffects.Weapon.Python;
            bool illuminate = !smgEquipped || ++smgLightCounter % SmgLightInterval == 0;
            CombatEffects.Muzzle(traceWeapon, muzzle ?? origin, direction, illuminate);

            traceStart = origin - direction * (endDistance < 0f ? barrel : 0f);
            traceEnd = contact;
            shotTrace.SetPosition(0, traceStart);
            shotTrace.SetPosition(1, traceEnd);
            shotTrace.enabled = true;
            nextShotTime = Time.time + (smgEquipped ? smgShotInterval : shotInterval);
        }

        private void LateUpdate()
        {
            if (shotTrace.enabled)
                CombatEffects.Trace(shotTrace, traceWeapon, traceStart, traceEnd, Time.time - LastShotTime,
                    traceDuration, traceWeapon == CombatEffects.Weapon.Mp5 ? smgTraceLength : pythonTraceLength);
        }

        private void OnDisable()
        {
            smgLightCounter = 0;
            AimLocked = false;
            lastAimOffset = Vector3.zero;
            shotRequested = false;
            IsSwitching = false;
            isAiming = false;
            smgTriggerHeld = false;
            shotTrace.enabled = false;
        }
    }
}
