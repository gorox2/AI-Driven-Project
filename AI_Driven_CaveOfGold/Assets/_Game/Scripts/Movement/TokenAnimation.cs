using CaveOfGold.Combat;
using CaveOfGold.Hook;
using UnityEngine;

namespace CaveOfGold.Movement
{
    // The parent owns physics and input. Only the imported visual and its bones are posed here.
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Animator))]
    public sealed class TokenAnimation : MonoBehaviour
    {
        private const float HookTravelSeconds = .10f;

        [SerializeField] private Transform launcher;
        [SerializeField] private Transform ropeExit;
        [SerializeField] private Transform hookDock;
        [SerializeField] private Transform hookHead;

        private bool deployed;
        private Renderer coveredMarker;
        private float travelTime;
        private Vector3 travelStart;
        private Quaternion posedChest, posedArm, posedElbow;
        private Vector3 posedHookPosition;
        private Quaternion posedHookRotation;
        private bool hasPose;
        private Animator animator;
        private PlayerMovement movement;
        private PlayerWeapons weapons;
        private WeaponPose weaponPose;
        private HookSwing hook;
        private Rigidbody body;
        private Transform chest, leftArm, leftElbow, leftHand;
        private LineRenderer rope;
        private int facing = 1;
        private string motion;
        private float landUntil, takeoffUntil, aimWeight, ropeWeight;
        private float lastShot = float.NegativeInfinity;
        private Vector3 ropeDirection;
        private bool wasGrounded;
        private int lastFoot = -1;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            movement = GetComponentInParent<PlayerMovement>();
            body = GetComponentInParent<Rigidbody>();
            weapons = GetComponentInParent<PlayerWeapons>();
            weaponPose = GetComponent<WeaponPose>();
            hook = GetComponentInParent<HookSwing>();
            rope = hook.GetComponent<LineRenderer>();
            launcher.gameObject.SetActive(hook.HasHook);
            hookHead.SetPositionAndRotation(hookDock.position, launcher.rotation);
            travelTime = HookTravelSeconds;
            chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            leftArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            leftElbow = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        }

        // Animation Event on the Animator child, including when the hook owns the left arm.
        public void OnWeaponSwitchReady() => weapons.CompleteSwitch();

        private void Update()
        {
            if (Time.deltaTime <= 0f) return;
            Vector3 speed = body.linearVelocity;
            bool defeated = !movement.enabled && body.isKinematic;
            bool aiming = (weaponPose ? weapons.HasAimIntent : weapons.IsAiming) && !defeated;
            bool grounded = movement.IsGrounded();
            bool attached = hook.IsAttached;
            float heading = weapons.HasAimIntent && !defeated ? weapons.AimDirection.x : speed.x;
            if (Mathf.Abs(heading) > .05f) facing = heading > 0f ? 1 : -1;
            if (weaponPose) weaponPose.Turn(facing);
            else transform.localRotation = Quaternion.Euler(0f, facing * 90f, 0f);

            if (!grounded && wasGrounded && speed.y > 1f) takeoffUntil = Time.time + .16f;
            if (grounded && !wasGrounded && motion == "Airborne")
            {
                landUntil = Time.time + .19f;
                if (!defeated) GameAudio.Cue("Land", .46f);
            }
            wasGrounded = grounded;
            bool moving = Mathf.Abs(speed.x) > .1f;
            var stride = animator.GetCurrentAnimatorStateInfo(0);
            if (grounded && moving && !defeated && (stride.IsName("Run") || stride.IsName("RunBack")))
            {
                int foot = Mathf.FloorToInt(stride.normalizedTime * 2);
                if (foot != lastFoot) GameAudio.Cue("Step", .32f);
                lastFoot = foot;
            }
            else lastFoot = -1;
            string next;
            if (defeated) next = "Death";
            else if (!grounded) next = Time.time < takeoffUntil && !attached ? "Takeoff" : "Airborne";
            else if (moving) next = speed.x * facing < 0f ? "RunBack" : "Run";
            else next = Time.time < landUntil ? "Land" : "Idle";

            if (next != motion)
            {
                motion = next;
                animator.CrossFadeInFixedTime(next, .075f, 0, 0f);
            }

            aimWeight = Mathf.MoveTowards(aimWeight, aiming ? 1f : 0f, 10f * Time.deltaTime);
            animator.SetLayerWeight(1, aimWeight);
            if (!weaponPose && weapons.LastShotTime != lastShot)
            {
                lastShot = weapons.LastShotTime;
                animator.Play("Fire", 1, 0f);
            }
            else if (!weaponPose && animator.GetCurrentAnimatorStateInfo(1).IsName("Fire") &&
                     Time.time - lastShot > .22f && !animator.IsInTransition(1))
            {
                animator.CrossFadeInFixedTime("Aim", .08f, 1, 0f);
            }

            ropeWeight = Mathf.MoveTowards(ropeWeight, attached ? 1f : 0f, 9f * Time.deltaTime);
            if (attached) ropeDirection = hook.RopePoint - body.position;
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f)
            {
                // Animator can resample the clip at zero time scale. Preserve the last procedural pose.
                if (!hasPose) return;
                chest.localRotation = posedChest;
                if (weaponPose) weaponPose.Pose(aimWeight, ropeWeight, false);
                leftArm.localRotation = posedArm;
                leftElbow.localRotation = posedElbow;
                hookHead.SetPositionAndRotation(posedHookPosition, posedHookRotation);
                if (rope.enabled) DrawRope();
                return;
            }
            if (weaponPose && movement.enabled)
                weaponPose.AlignUpperBody(chest, ropeWeight);
            if (aimWeight > 0f)
            {
                float pitch = Mathf.Asin(Mathf.Clamp(weapons.AimDirection.y, -1f, 1f)) * Mathf.Rad2Deg;
                Vector3 axis = weaponPose ? -transform.right : facing * Vector3.forward;
                chest.rotation = Quaternion.AngleAxis(pitch * aimWeight * (weaponPose ? .44f : 1f), axis) * chest.rotation;
            }

            // Move only the visible line ends. Physics continues to use the original origins.
            if (weaponPose) weaponPose.Pose(aimWeight, ropeWeight, !movement.enabled && body.isKinematic);
            if (ropeWeight > 0f && ropeDirection.sqrMagnitude >= .001f)
            {
                Reach(leftArm, leftElbow);
                Reach(leftElbow, leftHand);
            }
            UpdateGrapple();
            posedChest = chest.localRotation;
            posedArm = leftArm.localRotation;
            posedElbow = leftElbow.localRotation;
            posedHookPosition = hookHead.position;
            posedHookRotation = hookHead.rotation;
            hasPose = true;
        }

        private void UpdateGrapple()
        {
            if (launcher.gameObject.activeSelf != hook.HasHook)
                launcher.gameObject.SetActive(hook.HasHook);

            if (!hook.HasHook || !hook.isActiveAndEnabled)
            {
                RestoreMarker();
                deployed = false;
                travelTime = HookTravelSeconds;
                rope.enabled = false;
                hookHead.SetPositionAndRotation(hookDock.position, launcher.rotation);
                return;
            }

            if (deployed != hook.IsAttached)
            {
                RestoreMarker();
                deployed = hook.IsAttached;
                GameAudio.Cue(deployed ? "Hook_Launch" : "Hook_Retract");
                if (!deployed) GameAudio.Cue("Hook_Detach", .28f);
                travelStart = hookHead.position;
                travelTime = 0f;
                // The temporary sphere encloses the entire hook. Keep the crossbar visible.
                if (hook.AttachedAnchor &&
                    hook.AttachedAnchor.Find("Anchor marker") is Transform marker &&
                    marker.TryGetComponent(out Renderer sphere) && sphere.enabled)
                {
                    coveredMarker = sphere;
                    coveredMarker.enabled = false;
                }
            }

            Vector3 destination = deployed ? hook.RopePoint : hookDock.position;
            float progress = Mathf.Clamp01(travelTime / HookTravelSeconds);
            if (deployed && travelTime < HookTravelSeconds && travelTime + Time.deltaTime >= HookTravelSeconds)
                GameAudio.Cue("Hook_Attach", .55f, hook.RopePoint);
            hookHead.position = Vector3.Lerp(travelStart, destination, progress);
            travelTime += Time.deltaTime;
            rope.enabled = deployed || progress < 1f;
            if (!rope.enabled)
            {
                hookHead.rotation = launcher.rotation;
                return;
            }

            Vector3 direction = destination - ropeExit.position;
            if (direction.sqrMagnitude > .000001f)
                hookHead.rotation = Quaternion.FromToRotation(-launcher.right, direction) * launcher.rotation;
            DrawRope();
        }

        private void DrawRope()
        {
            rope.SetPosition(0, ropeExit.position);
            rope.SetPosition(1, hookHead.position);
        }

        private void OnDisable()
        {
            RestoreMarker();
        }

        private void RestoreMarker()
        {
            if (coveredMarker) coveredMarker.enabled = true;
            coveredMarker = null;
        }

        private void Reach(Transform joint, Transform child)
        {
            var turn = Quaternion.FromToRotation(child.position - joint.position, ropeDirection);
            joint.rotation = Quaternion.Slerp(Quaternion.identity, turn, ropeWeight) * joint.rotation;
        }
    }
}
