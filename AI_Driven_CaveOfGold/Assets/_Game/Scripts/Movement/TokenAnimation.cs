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
        private Animator animator;
        private PlayerMovement movement;
        private PlayerWeapons weapons;
        private HookSwing hook;
        private Rigidbody body;
        private Transform chest, leftArm, leftElbow, leftHand, rightHand;
        private LineRenderer rope;
        private int facing = 1;
        private string motion;
        private float landUntil, takeoffUntil, aimWeight, ropeWeight;
        private float lastShot = float.NegativeInfinity;
        private Vector3 ropeDirection;
        private bool wasGrounded;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            movement = GetComponentInParent<PlayerMovement>();
            body = GetComponentInParent<Rigidbody>();
            weapons = GetComponentInParent<PlayerWeapons>();
            hook = GetComponentInParent<HookSwing>();
            rope = hook.GetComponent<LineRenderer>();
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            leftArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            leftElbow = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f) return;
            Vector3 speed = body.linearVelocity;
            bool defeated = !movement.enabled && body.isKinematic;
            bool aiming = weapons.IsAiming && !defeated;
            bool grounded = movement.IsGrounded();
            bool attached = hook.IsAttached;
            float heading = aiming ? weapons.AimDirection.x : speed.x;
            if (Mathf.Abs(heading) > .05f) facing = heading > 0f ? 1 : -1;
            transform.localRotation = Quaternion.Euler(0f, facing * 90f, 0f);

            if (!grounded && wasGrounded && speed.y > 1f) takeoffUntil = Time.time + .16f;
            if (grounded && !wasGrounded && motion == "Airborne") landUntil = Time.time + .19f;
            wasGrounded = grounded;
            bool moving = Mathf.Abs(speed.x) > .1f;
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
            if (weapons.LastShotTime != lastShot)
            {
                lastShot = weapons.LastShotTime;
                animator.Play("Fire", 1, 0f);
            }
            else if (animator.GetCurrentAnimatorStateInfo(1).IsName("Fire") &&
                     Time.time - lastShot > .22f && !animator.IsInTransition(1))
            {
                animator.CrossFadeInFixedTime("Aim", .08f, 1, 0f);
            }

            ropeWeight = Mathf.MoveTowards(ropeWeight, attached ? 1f : 0f, 9f * Time.deltaTime);
            if (attached) ropeDirection = hook.RopePoint - body.position;
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            if (aimWeight > 0f)
            {
                float pitch = Mathf.Asin(Mathf.Clamp(weapons.AimDirection.y, -1f, 1f)) * Mathf.Rad2Deg;
                chest.rotation = Quaternion.AngleAxis(facing * pitch * aimWeight, Vector3.forward) * chest.rotation;
            }

            // Move only the visible line ends. Physics continues to use the original origins.
            if (weapons.ShotTrace.enabled)
                weapons.ShotTrace.SetPosition(0, rightHand.position + weapons.AimDirection * .09f);
            if (ropeWeight <= 0f || ropeDirection.sqrMagnitude < .001f) return;
            Reach(leftArm, leftElbow);
            Reach(leftElbow, leftHand);
            if (rope.enabled) rope.SetPosition(0, leftHand.position);
        }

        private void Reach(Transform joint, Transform child)
        {
            var turn = Quaternion.FromToRotation(child.position - joint.position, ropeDirection);
            joint.rotation = Quaternion.Slerp(Quaternion.identity, turn, ropeWeight) * joint.rotation;
        }
    }
}
