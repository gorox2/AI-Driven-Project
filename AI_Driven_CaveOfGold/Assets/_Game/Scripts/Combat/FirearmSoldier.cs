using CaveOfGold.Hook;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(ShotTarget))]
    public sealed class FirearmSoldier : MonoBehaviour, IHealthSource
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        [SerializeField] private Transform sightOrigin;
        [SerializeField] private Transform shotOrigin;
        [SerializeField] private SoldierVisual visual;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private ShotTarget playerTarget;
        [SerializeField] private LineRenderer attackLine;
        [SerializeField, Min(1)] private int hitPoints = 100;
        [SerializeField, Min(1)] private int rifleDamage = 15;
        [SerializeField, Min(0.01f)] private float attackRange = 12f;
        [SerializeField, Min(0.01f)] private float warningDuration = 1.45f;
        [SerializeField, Min(0f)] private float aimLockDuration = 1f;
        [SerializeField, Min(0f)] private float interruptionImmunity = 1.5f;
        [SerializeField, Min(0f)] private float shotInterval = 1.5f;
        [SerializeField, Min(0f)] private float traceDuration = 0.10f;

        private ShotTarget shotTarget;
        private HookPullTarget pullTarget;
        private TokenHealth playerHealth;
        private MaterialPropertyBlock attackColor;
        private int remainingHitPoints;
        private bool warning;
        private float immuneUntil;
        private float fireAt;
        private float nextWarningAt;
        private float hideTraceAt;

        public int CurrentHealth => remainingHitPoints;
        public bool IsPreparing => warning;
        internal event System.Action<Vector3, float> AimUpdated;
        public bool IsAimLocked { get; private set; }
        public Vector3 AimPoint { get; private set; }
        public float PreparationProgress => warning ? Mathf.Clamp01(1f - (fireAt - Time.time) / warningDuration) : 0f;
        public bool IsInterruptionImmune => Time.time < immuneUntil;
        public event System.Action Fired;
        public event System.Action Interrupted;
        public int MaxHealth => hitPoints;
        public event System.Action<int> HealthChanged;
        public event System.Action HealthReset;

        private void Awake()
        {
            shotTarget = GetComponent<ShotTarget>();
            pullTarget = GetComponent<HookPullTarget>();
            playerHealth = playerTarget.GetComponent<TokenHealth>();
            attackColor = new MaterialPropertyBlock();
            remainingHitPoints = hitPoints;
            attackLine.useWorldSpace = true;
            attackLine.positionCount = 2;
            attackLine.enabled = false;
        }

        private void OnEnable() => shotTarget.Hit += TakeHit;

        private void OnDisable()
        {
            shotTarget.Hit -= TakeHit;
            ClearAttack();
        }

        internal void ResetEncounter()
        {
            remainingHitPoints = hitPoints;
            ClearAttack();
            immuneUntil = 0f;
            fireAt = 0f;
            nextWarningAt = 0f;
            shotTarget.ClearFlash();
            if (pullTarget)
            {
                pullTarget.ResetPosition();
            }
            gameObject.SetActive(true);
            if (visual) visual.ResetPose();
            HealthReset?.Invoke();
        }

        private void ClearAttack()
        {
            warning = false;
            IsAimLocked = false;
            AimPoint = Vector3.zero;
            hideTraceAt = 0f;
            attackLine.enabled = false;
        }

        private void TakeHit(int damage) => ApplyDamage(damage, Time.time);

        private void ApplyDamage(int damage, float now)
        {
            remainingHitPoints = Mathf.Max(0, remainingHitPoints - damage);
            HealthChanged?.Invoke(remainingHitPoints);
            if (remainingHitPoints == 0)
            {
                if (visual) visual.PlayDeath();
                gameObject.SetActive(false);
            }
            else if (warning && !IsAimLocked && now >= immuneUntil)
            {
                immuneUntil = now + interruptionImmunity;
                CancelPreparation();
            }
        }

        private void CancelPreparation()
        {
            ClearAttack();
            Interrupted?.Invoke();
        }

        private void Update()
        {
            if (Time.timeScale > 0f) Tick(Time.time);
        }

        private void Tick(float now)
        {
            if (pullTarget && pullTarget.IsReacting)
            {
                if (warning)
                {
                    CancelPreparation();
                }
                else
                {
                    attackLine.enabled = false;
                }
                return;
            }

            if (!warning && now >= hideTraceAt)
            {
                attackLine.enabled = false;
            }

            if (!warning && now < nextWarningAt)
            {
                return;
            }

            if (!IsAimLocked)
            {
                Vector3 target = playerCollider.bounds.center;
                Vector3 offset = target - sightOrigin.position;
                bool seesPlayer = offset.sqrMagnitude <= attackRange * attackRange
                    && Trace(sightOrigin.position, offset.normalized, out RaycastHit sightHit)
                    && sightHit.collider == playerCollider;
                if (!seesPlayer)
                {
                    if (warning)
                    {
                        CancelPreparation();
                    }
                    return;
                }

                if (!warning)
                {
                    warning = true;
                    fireAt = now + warningDuration;
                }
                AimPoint = target;
                IsAimLocked = now >= fireAt - aimLockDuration;
            }

            // Evaluate the pose before reading the rifle's fixed local forward axis.
            float tracking = warningDuration - aimLockDuration;
            float raise = IsAimLocked ? 1f : Mathf.Clamp01((now - fireAt + warningDuration) / tracking);
            AimUpdated?.Invoke(AimPoint, raise);
            Vector3 origin = shotOrigin.position;
            Vector3 direction = shotOrigin.forward;
            if (now >= fireAt)
            {
                Fire(origin, direction, now);
                return;
            }

            Vector3 end = origin + direction * Mathf.Min(attackRange, Vector3.Distance(origin, AimPoint));
            if (MuzzleTouchesPlayer(origin))
            {
                end = origin;
            }
            else if (Trace(origin, direction, out RaycastHit obstruction))
            {
                end = obstruction.point;
            }
            DrawLine(origin, end, new Color(1f, 0.35f, 0.12f), 0.025f);
        }

        private void Fire(Vector3 origin, Vector3 direction, float now)
        {
            warning = false;
            IsAimLocked = false;
            nextWarningAt = now + Mathf.Max(0f, shotInterval - warningDuration);
            hideTraceAt = now + traceDuration;
            Vector3 end = origin + direction * attackRange;
            bool hitPlayer = MuzzleTouchesPlayer(origin);
            if (hitPlayer)
            {
                end = origin;
            }
            else if (Trace(origin, direction, out RaycastHit hit))
            {
                end = hit.point;
                hitPlayer = hit.collider == playerCollider;
            }
            if (hitPlayer)
            {
                if (playerHealth)
                {
                    playerHealth.ReceiveWeaponShot(rifleDamage);
                }
                else
                {
                    playerTarget.ReceiveHit(rifleDamage);
                }
            }
            DrawLine(origin, end, new Color(1f, 0.85f, 0.55f), 0.065f);
            Fired?.Invoke();
        }

        // A ray starting inside Token's capsule cannot hit its enclosing surface.
        private bool MuzzleTouchesPlayer(Vector3 origin) =>
            playerCollider.enabled && playerCollider.gameObject.activeInHierarchy
            && playerCollider.ClosestPoint(origin) == origin;

        private bool Trace(Vector3 origin, Vector3 direction, out RaycastHit hit) =>
            Physics.Raycast(origin, direction, out hit, attackRange,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        private void DrawLine(Vector3 origin, Vector3 end, Color color, float width)
        {
            attackColor.SetColor(BaseColor, color);
            attackLine.SetPropertyBlock(attackColor);
            attackLine.widthMultiplier = width;
            attackLine.SetPosition(0, origin);
            attackLine.SetPosition(1, end);
            attackLine.enabled = true;
        }
    }
}
