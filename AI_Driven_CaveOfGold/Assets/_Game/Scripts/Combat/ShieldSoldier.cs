using CaveOfGold.Hook;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(ShotTarget), typeof(HookPullTarget))]
    public sealed class ShieldSoldier : MonoBehaviour
    {
        [SerializeField] private GameObject raisedShield;
        [SerializeField] private GameObject loweredShield;
        [SerializeField, Min(1)] private int hitPoints = 3;
        [SerializeField, Min(0.01f)] private float guardBreakDuration = 2f;

        private HookPullTarget pullTarget;
        private ShotTarget bodyTarget;
        private int remainingHitPoints;
        private float guardReturnsAt;
        private bool guardBroken;

        internal bool IsDefeated => remainingHitPoints <= 0;

        private void Awake()
        {
            pullTarget = GetComponent<HookPullTarget>();
            bodyTarget = GetComponent<ShotTarget>();
            remainingHitPoints = hitPoints;
            SetGuardBroken(false);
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
        }

        private void BreakGuard()
        {
            guardReturnsAt = Time.time + guardBreakDuration;
            SetGuardBroken(true);
        }

        private void SetGuardBroken(bool broken)
        {
            guardBroken = broken;
            raisedShield.SetActive(!broken);
            loweredShield.SetActive(broken);
        }

        private void TakeHit()
        {
            remainingHitPoints--;
            if (IsDefeated)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
