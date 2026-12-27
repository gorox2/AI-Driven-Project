using CaveOfGold.Hook;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(ShotTarget))]
    public sealed class FirearmSoldier : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly Vector3 TraceOffset = Vector3.back * 0.65f;

        [SerializeField] private Transform shotOrigin;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private ShotTarget playerTarget;
        [SerializeField] private LineRenderer attackLine;
        [SerializeField, Min(1)] private int hitPoints = 100;
        [SerializeField, Min(1)] private int rifleDamage = 15;
        [SerializeField, Min(0.01f)] private float attackRange = 12f;
        [SerializeField, Min(0.01f)] private float warningDuration = 0.6f;
        [SerializeField, Min(0f)] private float shotInterval = 1.5f;
        [SerializeField, Min(0f)] private float traceDuration = 0.10f;

        private ShotTarget shotTarget;
        private HookPullTarget pullTarget;
        private TokenHealth playerHealth;
        private MaterialPropertyBlock attackColor;
        private int remainingHitPoints;
        private bool warning;
        private Vector3 lockedDirection;
        private float fireAt;
        private float nextWarningAt;
        private float hideTraceAt;

        public int CurrentHealth => remainingHitPoints;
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
            warning = false;
            attackLine.enabled = false;
        }

        internal void ResetEncounter()
        {
            remainingHitPoints = hitPoints;
            warning = false;
            lockedDirection = Vector3.zero;
            fireAt = 0f;
            nextWarningAt = 0f;
            hideTraceAt = 0f;
            attackLine.enabled = false;
            shotTarget.ClearFlash();
            if (pullTarget)
            {
                pullTarget.ResetPosition();
            }
            gameObject.SetActive(true);
            HealthReset?.Invoke();
        }

        private void TakeHit(int damage)
        {
            remainingHitPoints = Mathf.Max(0, remainingHitPoints - damage);
            HealthChanged?.Invoke(remainingHitPoints);
            if (remainingHitPoints == 0)
            {
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (pullTarget && pullTarget.IsReacting)
            {
                warning = false;
                attackLine.enabled = false;
                return;
            }

            float now = Time.time;
            if (!warning && now >= hideTraceAt)
            {
                attackLine.enabled = false;
            }

            if (!warning && now < nextWarningAt)
            {
                return;
            }

            Vector3 origin = shotOrigin.position;
            Vector3 offset = playerCollider.bounds.center - origin;
            bool seesPlayer = offset.sqrMagnitude <= attackRange * attackRange
                && Trace(origin, offset.normalized, out RaycastHit sightHit)
                && sightHit.collider == playerCollider;

            if (warning)
            {
                if (!seesPlayer)
                {
                    warning = false;
                    attackLine.enabled = false;
                }
                else if (now >= fireAt)
                {
                    Fire(origin, now);
                }
                return;
            }

            if (seesPlayer)
            {
                warning = true;
                fireAt = now + warningDuration;
                lockedDirection = offset.normalized;
                DrawLine(origin, origin + offset, new Color(1f, 0.35f, 0.12f), 0.025f);
            }
        }

        private void Fire(Vector3 origin, float now)
        {
            warning = false;
            nextWarningAt = now + Mathf.Max(0f, shotInterval - warningDuration);
            hideTraceAt = now + traceDuration;
            Vector3 end = origin + lockedDirection * attackRange;
            if (Trace(origin, lockedDirection, out RaycastHit hit))
            {
                end = hit.point;
                if (hit.collider == playerCollider)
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
            }
            DrawLine(origin, end, new Color(1f, 0.85f, 0.55f), 0.065f);
        }

        private bool Trace(Vector3 origin, Vector3 direction, out RaycastHit hit) =>
            Physics.Raycast(origin, direction, out hit, attackRange,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        private void DrawLine(Vector3 origin, Vector3 end, Color color, float width)
        {
            attackColor.SetColor(BaseColor, color);
            attackLine.SetPropertyBlock(attackColor);
            attackLine.widthMultiplier = width;
            attackLine.SetPosition(0, origin + TraceOffset);
            attackLine.SetPosition(1, end + TraceOffset);
            attackLine.enabled = true;
        }
    }
}
