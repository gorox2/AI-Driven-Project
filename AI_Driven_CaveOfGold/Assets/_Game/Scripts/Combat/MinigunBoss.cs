using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(ShotTarget))]
    public sealed class MinigunBoss : MonoBehaviour
    {
        private enum Phase { Idle, Warning, Firing, Pause, Defeated }

        [SerializeField] private TokenHealth player;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private Transform shotOrigin;
        [SerializeField] private Transform minigun;
        [SerializeField] private LineRenderer attackLine;
        [SerializeField, Min(1)] private int maxHealth = 1000;
        [SerializeField, Min(1)] private int minigunDamage = 10;
        [SerializeField, Range(0f, 1f)] private float armorBreakFraction = 0.3f;
        [SerializeField, Min(0.01f)] private float attackRange = 9f;
        [SerializeField, Min(0.01f)] private float warningDuration = 0.75f;
        [SerializeField, Min(0.01f)] private float burstDuration = 1.5f;
        [SerializeField, Min(0.01f)] private float pauseDuration = 2.5f;
        [SerializeField, Min(0.01f)] private float shotInterval = 0.45f;
        [SerializeField, Min(0f)] private float trackingDegreesPerSecond = 32f;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock lineColor;
        private ShotTarget target;
        private Phase phase;
        private int health;
        private bool armorThresholdReached;
        private float phaseEndsAt;
        private float nextShotAt;
        private float hideTraceAt;
        private Vector3 direction;

        internal bool IsDefeated => phase == Phase.Defeated;

        public int CurrentHealth => health;
        public int MaxHealth => maxHealth;
        public event System.Action<int> HealthChanged;
        public event System.Action HealthReset;

        public event System.Action ArmorThresholdReached;

        private void Awake()
        {
            target = GetComponent<ShotTarget>();
            lineColor = new MaterialPropertyBlock();
            attackLine.positionCount = 2;
            attackLine.useWorldSpace = true;
            ResetEncounter();
        }

        private void OnEnable() => target.Hit += TakeHit;

        private void OnDisable()
        {
            target.Hit -= TakeHit;
            attackLine.enabled = false;
        }

        internal void ResetEncounter()
        {
            phase = Phase.Idle;
            health = maxHealth;
            armorThresholdReached = false;
            phaseEndsAt = nextShotAt = hideTraceAt = 0f;
            Aim(Vector3.left);
            target.ClearFlash();
            attackLine.enabled = false;
            gameObject.SetActive(true);
            HealthReset?.Invoke();
        }

        private void TakeHit(int damage)
        {
            health = Mathf.Max(0, health - damage);
            HealthChanged?.Invoke(health);
            if (!armorThresholdReached && health <= maxHealth * armorBreakFraction)
            {
                armorThresholdReached = true;
                ArmorThresholdReached?.Invoke();
            }
            if (health == 0)
            {
                phase = Phase.Defeated;
                gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            float now = Time.time;
            Vector3 offset = playerCollider.bounds.center - shotOrigin.position;
            switch (phase)
            {
                case Phase.Idle:
                    if (offset.sqrMagnitude <= attackRange * attackRange &&
                        Trace(offset.normalized, out RaycastHit sight) && sight.collider == playerCollider)
                    {
                        BeginWarning(offset.normalized, now);
                    }
                    break;
                case Phase.Warning:
                    if (now >= phaseEndsAt)
                    {
                        phase = Phase.Firing;
                        phaseEndsAt = now + burstDuration;
                        Fire(now);
                    }
                    break;
                case Phase.Firing:
                    if (now >= phaseEndsAt)
                    {
                        phase = Phase.Pause;
                        phaseEndsAt = now + pauseDuration;
                        attackLine.enabled = false;
                        break;
                    }

                    Aim(Vector3.RotateTowards(direction, offset.normalized,
                        trackingDegreesPerSecond * Mathf.Deg2Rad * Time.deltaTime, 0f));
                    if (now >= nextShotAt)
                    {
                        Fire(now);
                    }
                    else if (now >= hideTraceAt)
                    {
                        attackLine.enabled = false;
                    }
                    break;
                case Phase.Pause:
                    if (now >= phaseEndsAt)
                    {
                        BeginWarning(offset.normalized, now);
                    }
                    break;
            }
        }

        private void BeginWarning(Vector3 aim, float now)
        {
            phase = Phase.Warning;
            phaseEndsAt = now + warningDuration;
            Aim(aim);
            DrawLine(ShotEnd(out _), new Color(1f, 0.42f, 0.15f), 0.025f);
        }

        private void Aim(Vector3 aim)
        {
            direction = aim;
            float angle = Mathf.Atan2(-aim.y, -aim.x) * Mathf.Rad2Deg;
            minigun.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        private void Fire(float now)
        {
            nextShotAt = now + shotInterval;
            hideTraceAt = now + 0.13f;
            Vector3 end = ShotEnd(out Collider hit);
            if (hit == playerCollider)
            {
                player.ReceiveWeaponShot(minigunDamage);
            }
            DrawLine(end, new Color(1f, 0.9f, 0.55f), 0.075f);
        }

        private Vector3 ShotEnd(out Collider hitCollider)
        {
            if (Trace(direction, out RaycastHit hit))
            {
                hitCollider = hit.collider;
                return hit.point;
            }

            hitCollider = null;
            return shotOrigin.position + direction * attackRange;
        }

        private bool Trace(Vector3 aim, out RaycastHit hit) =>
            Physics.Raycast(shotOrigin.position, aim, out hit, attackRange,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        private void DrawLine(Vector3 end, Color color, float width)
        {
            Vector3 offset = Vector3.back * 0.65f;
            lineColor.SetColor(BaseColor, color);
            attackLine.SetPropertyBlock(lineColor);
            attackLine.widthMultiplier = width;
            attackLine.SetPosition(0, shotOrigin.position + offset);
            attackLine.SetPosition(1, end + offset);
            attackLine.enabled = true;
        }

        private void OnGUI()
        {
            if (phase == Phase.Idle || Mathf.Abs(player.transform.position.x - transform.position.x) > attackRange)
            {
                return;
            }

            string status = phase switch
            {
                Phase.Warning => "Warning",
                Phase.Firing => "Firing",
                _ => "Pause"
            };
            GUI.Box(new Rect(Screen.width - 192f, 16f, 176f, 28f), $"Boss {health}/{maxHealth} · {status}");
        }
    }
}
