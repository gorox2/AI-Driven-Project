using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(ShotTarget))]
    public sealed class MinigunBoss : MonoBehaviour
    {
        public enum Phase { Idle, SpinUp, Firing, Recovery, Defeated }

        [SerializeField] private TokenHealth player;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private Transform shotOrigin;
        private WardenVisual visual;
        [SerializeField] private LineRenderer attackLine;
        [SerializeField, Min(1)] private int maxHealth = 1000;
        [SerializeField, Min(1)] private int minigunDamage = 10;
        [SerializeField, Range(0f, 1f)] private float armorBreakFraction = 0.3f;
        [SerializeField, Min(0.01f)] private float attackRange = 9f;
        [SerializeField, Min(0.01f)] private float warningDuration = 1.5f;
        [SerializeField, Min(0.01f)] private float burstDuration = 4f;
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
        private Vector3 lastVisiblePoint;

        public Phase AttackPhase => phase;
        public bool IsFiring => phase == Phase.Firing;
        public Vector3 AimDirection => direction;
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
            if (Application.isPlaying)
            {
                visual = GetComponentInChildren<WardenVisual>();
                visual.Initialize(this);
            }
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
            lastVisiblePoint = default;
            direction = Vector3.left;
            target.ClearFlash();
            attackLine.enabled = false;
            gameObject.SetActive(true);
            HealthReset?.Invoke();
        }

        private void TakeHit(int damage)
        {
            health = Mathf.Max(0, health - damage);
            if (health == 0)
            {
                phase = Phase.Defeated;
                attackLine.enabled = false;
            }
            HealthChanged?.Invoke(health);
            if (!armorThresholdReached && health <= maxHealth * armorBreakFraction)
            {
                armorThresholdReached = true;
                ArmorThresholdReached?.Invoke();
            }
            if (health == 0)
            {
                if (visual) visual.PlayDeath();
                gameObject.SetActive(false);
            }
        }

        private void Update() => Tick(Time.time, Time.deltaTime);

        private void Tick(float now, float deltaTime)
        {
            if (phase == Phase.Recovery && now >= phaseEndsAt)
            {
                phase = Phase.Idle;
            }


            switch (phase)
            {
                case Phase.Idle:
                    if (ObservePlayer())
                    {
                        phase = Phase.SpinUp;
                        phaseEndsAt = now + warningDuration;
                        direction = (lastVisiblePoint - shotOrigin.position).normalized;
                        Pose(0, deltaTime);
                        DrawWarning();
                    }
                    else Pose(0, deltaTime);
                    break;
                case Phase.Recovery:
                    Pose(1 - (phaseEndsAt - now) / pauseDuration, deltaTime);
                    break;
                case Phase.SpinUp:
                    Track(now, deltaTime);
                    if (now >= phaseEndsAt)
                    {
                        phase = Phase.Firing;
                        phaseEndsAt = now + burstDuration;
                        Pose(0, 0);
                        Fire(now);
                    }
                    else
                    {
                        DrawWarning();
                    }
                    break;
                case Phase.Firing:
                    if (now >= phaseEndsAt)
                    {
                        phase = Phase.Recovery;
                        phaseEndsAt = now + pauseDuration;
                        Pose(0, 0);
                        attackLine.enabled = false;
                        break;
                    }

                    Track(now, deltaTime);
                    if (now >= nextShotAt)
                    {
                        Fire(now);
                    }
                    else if (now >= hideTraceAt)
                    {
                        attackLine.enabled = false;
                    }
                    break;
            }
        }

        private bool ObservePlayer()
        {
            Vector3 point = playerCollider.bounds.center;
            Vector3 offset = point - shotOrigin.position;
            if (offset.sqrMagnitude > attackRange * attackRange ||
                !Trace(offset.normalized, out RaycastHit sight) || sight.collider != playerCollider)
                return false;

            lastVisiblePoint = point;
            return true;
        }

        private void Track(float now, float deltaTime)
        {
            ObservePlayer();
            Vector3 desired = lastVisiblePoint - shotOrigin.position;
            if (visual && visual.IsAimed)
            {
                // Compensate lateral bore displacement without chasing a point behind the muzzle.
                Vector3 normal = Vector3.Cross(Vector3.forward, direction);
                desired -= normal * Vector3.Dot(Muzzle - shotOrigin.position, normal);
                desired.z = 0;
            }
            // Cross overhead on reversals instead of turning through the floor.
            float angle = Mathf.Atan2(desired.y, desired.x) * Mathf.Rad2Deg;
            float current = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            if (angle < -90) angle += 360;
            if (current < -90) current += 360;
            angle -= current;
            float limit = trackingDegreesPerSecond * deltaTime;
            direction = Quaternion.AngleAxis(Mathf.Clamp(angle, -limit, limit), Vector3.forward) * direction;
            direction.Normalize();
            float duration = phase == Phase.SpinUp ? warningDuration : burstDuration;
            Pose(1 - (phaseEndsAt - now) / duration, deltaTime);
        }

        private Vector3 Muzzle => visual ? visual.Muzzle : shotOrigin.position;

        private void Pose(float progress, float deltaTime)
        {
            if (!visual) return;
            // Facing at rest is cosmetic. It must never update the last visible target.
            Vector3 look = direction;
            if (phase == Phase.Idle || phase == Phase.Recovery)
                look = Vector3.right * (playerCollider.bounds.center.x - transform.position.x);
            visual.Sample(phase, Mathf.Clamp01(progress), look, deltaTime, warningDuration);
        }

        private void DrawWarning()
        {
            DrawLine(ShotEnd(out _), new Color(1f, 0.42f, 0.15f), 0.025f);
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
            Vector3 start = Muzzle;
            // Preserve cover and contact hits between the sight point and the animated muzzle.
            if ((visual && Physics.Linecast(shotOrigin.position, start, out RaycastHit hit,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) ||
                Physics.Raycast(start, direction, out hit, Mathf.Max(0, attackRange -
                    Vector3.Dot(start - shotOrigin.position, direction)),
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                hitCollider = hit.collider;
                return hit.point;
            }

            hitCollider = null;
            return start + direction * (attackRange - Vector3.Dot(start - shotOrigin.position, direction));
        }

        private bool Trace(Vector3 aim, out RaycastHit hit) =>
            Physics.Raycast(shotOrigin.position, aim, out hit, attackRange,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        private void DrawLine(Vector3 end, Color color, float width)
        {
            lineColor.SetColor(BaseColor, color);
            attackLine.SetPropertyBlock(lineColor);
            attackLine.widthMultiplier = width;
            attackLine.SetPosition(0, Muzzle);
            attackLine.SetPosition(1, end);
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
                Phase.SpinUp => "Spin-up",
                Phase.Firing => "Firing",
                _ => "Recovery"
            };
            GUI.Box(new Rect(Screen.width - 192f, 16f, 176f, 28f), $"Boss {health}/{maxHealth} · {status}");
        }
    }
}
