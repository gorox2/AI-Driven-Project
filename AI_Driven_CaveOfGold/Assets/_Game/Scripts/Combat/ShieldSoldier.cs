using CaveOfGold.Hook;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(ShotTarget), typeof(HookPullTarget))]
    public sealed class ShieldSoldier : MonoBehaviour, IHealthSource
    {
        [SerializeField] private GameObject raisedShield;
        [SerializeField] private SoldierVisual visual;
        [SerializeField] private GameObject loweredShield;
        [SerializeField, Min(1)] private int hitPoints = 100;
        [SerializeField, Min(0.01f)] private float guardBreakDuration = 2f;

        private HookPullTarget pullTarget;
        private ShotTarget bodyTarget;
        private int remainingHitPoints;
        private float guardReturnsAt;
        private bool guardBroken;
        private Renderer shieldMesh;
        internal Bounds ShieldBounds => shieldMesh ? shieldMesh.bounds : raisedShield.GetComponent<Collider>().bounds;

        internal bool IsDefeated => remainingHitPoints <= 0;
        internal float ExposureRemaining => guardBroken ? guardReturnsAt - Time.time : 0f;
        internal float ExposureDuration => guardBreakDuration;

        public int CurrentHealth => remainingHitPoints;
        public int MaxHealth => hitPoints;
        public event System.Action<int> HealthChanged;
        public event System.Action HealthReset;

        private void Awake()
        {
            pullTarget = GetComponent<HookPullTarget>();
            bodyTarget = GetComponent<ShotTarget>();
            remainingHitPoints = hitPoints;
            SetGuardBroken(false);
        }

        private void Start()
        {
            foreach (var renderer in GetComponentsInChildren<MeshRenderer>(true))
                if (renderer.enabled && renderer.name == "SM_Shield") shieldMesh = renderer;
            if (!shieldMesh) shieldMesh = raisedShield.GetComponent<Renderer>();
        }

        private void OnEnable()
        {
            pullTarget.YankStarted += BreakGuard;
            bodyTarget.Hit += TakeHit;
        }

        private void OnDisable()
        {
            pullTarget.YankStarted -= BreakGuard;
            bodyTarget.Hit -= TakeHit;
        }

        private void Update()
        {
            if (guardBroken && Time.time >= guardReturnsAt)
            {
                SetGuardBroken(false);
            }
        }

        internal void ResetEncounter()
        {
            remainingHitPoints = hitPoints;
            guardReturnsAt = 0f;
            SetGuardBroken(false);
            bodyTarget.ClearFlash();
            pullTarget.ResetPosition();
            gameObject.SetActive(true);
            if (visual) visual.ResetPose();
            HealthReset?.Invoke();
        }

        private void BreakGuard()
        {
            GameAudio.Cue("Hook_ShieldBreak", .57f, transform.position);
            CombatEffects.Gold(ShieldBounds.center);
            guardReturnsAt = Time.time + guardBreakDuration;
            SetGuardBroken(true);
        }

        private void SetGuardBroken(bool broken)
        {
            guardBroken = broken;
            raisedShield.SetActive(!broken);
            loweredShield.SetActive(broken);
        }

        private void TakeHit(int damage)
        {
            remainingHitPoints = Mathf.Max(0, remainingHitPoints - damage);
            HealthChanged?.Invoke(remainingHitPoints);
            if (IsDefeated)
            {
                if (visual) visual.PlayDeath();
                gameObject.SetActive(false);
            }
        }
    }
}
