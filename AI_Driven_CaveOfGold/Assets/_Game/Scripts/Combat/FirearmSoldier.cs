using CaveOfGold.Hook;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(ShotTarget))]
    public sealed class FirearmSoldier : MonoBehaviour, IHealthSource
    {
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
        private Vector3 traceStart, traceEnd;
        [SerializeField, Min(.01f)] private float traceLength = 2.4f;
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
            remainingHitPoints = hitPoints;
            attackLine.useWorldSpace = true;
            attackLine.positionCount = 2;
            attackLine.enabled = false;
        }

        private void Start() => CombatEffects.PrepareLine(attackLine);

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

            if (!warning && attackLine.enabled)
                CombatEffects.Trace(attackLine, CombatEffects.Weapon.Rifle, traceStart, traceEnd,
                    now - hideTraceAt + traceDuration, traceDuration, traceLength);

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
            CombatEffects.Warning(attackLine, origin, end, Mathf.Clamp01(1 - (fireAt - now) / warningDuration), false);
        }

        private void Fire(Vector3 origin, Vector3 direction, float now)
        {
            warning = false;
            IsAimLocked = false;
            nextWarningAt = now + Mathf.Max(0f, shotInterval - warningDuration);
            hideTraceAt = now + traceDuration;
            Vector3 end = origin + direction * attackRange;
            bool hitPlayer = MuzzleTouchesPlayer(origin);
            Collider contact = hitPlayer ? playerCollider : null;
            if (hitPlayer)
            {
                end = origin;
            }
            else if (Trace(origin, direction, out RaycastHit hit))
            {
                end = hit.point;
                contact = hit.collider;
                hitPlayer = contact == playerCollider;
            }
            int previousHealth = playerHealth ? playerHealth.CurrentHealth : 0;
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
            if (!hitPlayer || !playerHealth || previousHealth > playerHealth.CurrentHealth)
                CombatEffects.Impact(contact, end, direction, hitPlayer);
            CombatEffects.Muzzle(CombatEffects.Weapon.Rifle, origin, direction, true);
            traceStart = origin;
            traceEnd = end;
            CombatEffects.Trace(attackLine, CombatEffects.Weapon.Rifle, origin, end, 0, traceDuration, traceLength);
            Fired?.Invoke();
        }

        // A ray starting inside Token's capsule cannot hit its enclosing surface.
        private bool MuzzleTouchesPlayer(Vector3 origin) =>
            playerCollider.enabled && playerCollider.gameObject.activeInHierarchy
            && playerCollider.ClosestPoint(origin) == origin;

        private bool Trace(Vector3 origin, Vector3 direction, out RaycastHit hit) =>
            Physics.Raycast(origin, direction, out hit, attackRange,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

    }
}
