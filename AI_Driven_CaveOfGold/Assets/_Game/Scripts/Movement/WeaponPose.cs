using CaveOfGold.Combat;
using UnityEngine;

namespace CaveOfGold.Movement
{
    // Kroskow visual rig. All offsets are in metres in a forward-facing grip frame.
    public sealed class WeaponPose : MonoBehaviour
    {
        [SerializeField] private Transform python, mp5, switchMotion;
        [SerializeField] private Vector3 pythonOffset = new(.115f, -.04f, .52f);
        [SerializeField] private Vector3 mp5Offset = new(.115f, -.12f, .26f);
        [SerializeField] private Vector3 triggerWrist = new(.022f, -.006f, -.082f);
        [SerializeField] private Vector3 supportWrist = new(-.058f, -.046f, -.108f);
        [SerializeField] private float pythonKick = 9f, mp5Kick = 3f;

        private Animator animator;
        private PlayerWeapons weapons;
        private Transform leftFoot, rightFoot, head, leftClavicle;
        private Quaternion headPose, claviclePose;
        private Vector3 pythonBarrel, mp5Barrel, supportOffset;
        private float runWeight;
        private float Lower => weapons.IsSwitching ? Mathf.Clamp01(switchMotion.localPosition.y) : 0f;
        private Arm right, left;
        private bool showingMp5;
        private float yaw;
        private int switchLayer;

        private void Awake()
        {
            weapons = GetComponentInParent<PlayerWeapons>();
            animator = GetComponent<Animator>();
            switchLayer = animator.GetLayerIndex("Weapon switch");
            pythonBarrel = ModelRotation * python.InverseTransformPoint(python.Find("Grip/Muzzle").position);
            mp5Barrel = ModelRotation * mp5.InverseTransformPoint(mp5.Find("Grip/Muzzle").position);
            leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            head = animator.GetBoneTransform(HumanBodyBones.Head);
            leftClavicle = animator.GetBoneTransform(HumanBodyBones.LeftShoulder);
            supportOffset = ModelRotation * mp5.InverseTransformPoint(mp5.Find("Grip/SupportGrip").position);
            right = new Arm(animator, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand);
            left = new Arm(animator, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand);
            yaw = Mathf.DeltaAngle(0f, transform.localEulerAngles.y);
        }

        private void OnEnable()
        {
            weapons.UsesPosedMuzzle = true;
            weapons.SwitchStarted += BeginSwitch;
            Show(weapons.SmgSelected);
        }

        private void OnDisable()
        {
            weapons.UsesPosedMuzzle = false;
            weapons.SwitchStarted -= BeginSwitch;
        }

        private void BeginSwitch()
        {
            animator.SetFloat("SwitchSpeed", .25f / weapons.SwitchAnimationDuration);
            animator.Play("Weapon switch.Exchange", switchLayer, 0f);
        }

        // Animation Event at the bottom of the lowering arc.
        public void ExchangeModel()
        {
            if (weapons.IsSwitching) Show(weapons.SmgSelected);
        }

        private void Show(bool smg)
        {
            showingMp5 = smg;
            mp5.gameObject.SetActive(smg);
            python.gameObject.SetActive(!smg);
        }

        internal void Turn(int facing)
        {
            yaw = Mathf.MoveTowards(yaw, facing * 90f, Time.deltaTime * (180f / .12f));
            transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }

        internal void AlignUpperBody(Transform chest, float ropeWeight)
        {
            // Remove the clip's horizontal twist in the turning visual's frame.
            // Preserve the stride, lean and subsequent vertical aim.
            AlignHeading(chest);
            // The v08 head looks along local +Z. Level the gaze before applying aim pitch.
            head.rotation = transform.rotation;

            float support = (1f - Lower) * (1f - ropeWeight);
            Vector3 clavicle = left.shoulder.position - leftClavicle.position;
            Vector3 reach = -transform.right + transform.forward * (showingMp5 ? .52f : .32f);
            var adjustment = Quaternion.FromToRotation(clavicle, reach);
            leftClavicle.rotation = Quaternion.Slerp(Quaternion.identity, adjustment, support) * leftClavicle.rotation;
        }

        private void AlignHeading(Transform bone)
        {
            Vector3 forward = transform.InverseTransformDirection(bone.forward);
            float twist = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            bone.rotation = Quaternion.AngleAxis(-twist, transform.up) * bone.rotation;
        }

        internal void Pose(float aimWeight, float ropeWeight, bool defeated)
        {
            if (Time.deltaTime <= 0f)
            {
                head.localRotation = headPose;
                leftClavicle.localRotation = claviclePose;
                right.Restore();
                left.Restore();
                return;
            }

            headPose = head.localRotation;
            claviclePose = leftClavicle.localRotation;
            if (!weapons.IsSwitching && showingMp5 != weapons.SmgSelected) Show(weapons.SmgSelected);
            Transform model = showingMp5 ? mp5 : python;
            if (defeated)
            {
                // Keep the selected weapon with the hand through the existing death pose.
                model.SetPositionAndRotation(right.hand.position - right.hand.rotation * GripRotationInverse * triggerWrist,
                    right.hand.rotation * GripRotationInverse * ModelRotation);
                right.Save();
                left.Save();
                return;
            }

            float lower = Lower;
            Vector3 center = (left.shoulder.position + right.shoulder.position) * .5f;
            Vector3 targetPoint = weapons.AimPoint;
            Vector3 sight = targetPoint - weapons.OnShotPlane(center);
            float pitch = Mathf.Atan2(sight.y, Mathf.Abs(sight.x)) * Mathf.Rad2Deg;
            var state = animator.GetCurrentAnimatorStateInfo(0);
            bool running = state.IsName("Run") || state.IsName("RunBack");
            runWeight = Mathf.MoveTowards(runWeight, running ? 1f : 0f, 8f * Time.deltaTime);
            // Use the current stride, so the carry follows both forward and reversed clips.
            float stride = Vector3.Dot(rightFoot.position - leftFoot.position, transform.forward);
            float carry = runWeight * (1f - aimWeight) * (1f - lower);
            float elevation = Mathf.Lerp((showingMp5 ? -23f : -38f) + carry * (8f + 5f * stride), pitch, aimWeight);
            elevation = Mathf.Lerp(elevation, -68f, lower);
            Quaternion frame = transform.rotation * Quaternion.Euler(-elevation, 0f, 0f);
            // Keep the stock forward of the face and the magazine clear of the hips at steep pitches.
            float slope = Mathf.Sin(elevation * Mathf.Deg2Rad);
            float down = Mathf.Clamp01(-slope * 2.4f);
            Vector3 stock = mp5Offset + new Vector3(.065f * down,
                .26f * slope - .06f * down, .06f * Mathf.Abs(slope) + .045f * aimWeight);
            Vector3 extended = frame * (pythonOffset - Vector3.forward * (.14f * (1f - aimWeight) + .065f * (1f - ropeWeight)))
                + transform.forward * (.22f * slope * slope);
            Vector3 grip = center + (showingMp5 ? transform.rotation * stock : extended);
            grip += carry * (transform.up * (.035f * Mathf.Abs(stride)) - transform.forward * (.035f + .025f * stride));
            Vector3 low = center + transform.rotation * new Vector3(.15f, -.28f, .32f);
            grip = Vector3.Lerp(grip, low, lower);
            // Both hands follow a common grip frame. The launcher can take the left arm at any time.
            float supportWeight = (1f - lower) * (1f - ropeWeight);
            // Leave room for the docked hook as the running clip lifts the elbow.
            Vector3 runningWrist = supportWrist + new Vector3(-.024f, -.009f, 0f) * runWeight;
            Vector3 offHand = showingMp5 ? supportOffset + runningWrist : triggerWrist + new Vector3(-.084f, -.034f, .009f);
            Vector3 barrel = showingMp5 ? mp5Barrel : pythonBarrel;
            if (aimWeight > 0f)
            {
                Vector3 toCursor = targetPoint - weapons.OnShotPlane(grip);
                float bearing = Mathf.Atan2(toCursor.y, Mathf.Abs(toCursor.x));
                float boreOffset = Mathf.Asin(Mathf.Clamp(barrel.y / Mathf.Max(.25f, toCursor.magnitude), 0f, 1f));
                float adjusted = Mathf.Clamp((bearing - boreOffset) * Mathf.Rad2Deg, -95f, 95f);
                frame = transform.rotation * Quaternion.Euler(-Mathf.Lerp(elevation, adjusted, aimWeight * (1f - lower)), 0f, 0f);
            }
            if (supportWeight > 0f)
            {
                Vector3 reach = grip + frame * offHand - left.shoulder.position;
                grip += (Vector3.ClampMagnitude(reach, left.Length) - reach) * supportWeight;
            }
            // A raised barrel can reach past the 1 m crosshair. Keep the muzzle
            // behind the target so close shots still travel away from Token.
            if (weapons.IsAiming)
            {
                Vector3 muzzle = weapons.OnShotPlane(grip + frame * barrel);
                float clearance = Vector3.Dot(targetPoint - muzzle, weapons.AimDirection);
                if (clearance < .06f)
                    grip -= weapons.AimDirection * (.06f - clearance);
            }
            var wrist = grip + frame * triggerWrist;
            Vector3 elbowDown = frame * Vector3.down;
            right.Place(wrist, frame * GripRotation, transform.right + elbowDown * 1.45f - transform.up * .7f, 1f);
            grip = right.hand.position - frame * triggerWrist;

            // Pivot the weapon only. Neither the raycast nor either wrist inherits the kick.
            weapons.FireFromPose(grip, grip + frame * barrel);
            float decay = Mathf.Clamp01(1f - (Time.time - weapons.LastShotTime) / (showingMp5 ? .11f : .21f));
            float recoil = (showingMp5 ? mp5Kick : pythonKick) * decay * decay;
            model.SetPositionAndRotation(grip, frame * Quaternion.Euler(-recoil, 0f, 0f) * ModelRotation);
            if (ropeWeight < 1f)
            {
                var rest = left.shoulder.position - transform.up * .445f - transform.right * .07f + transform.forward * .065f;
                Vector3 target = Vector3.Lerp(rest, grip + frame * offHand, supportWeight);
                var palm = showingMp5 ? SupportRotation : Quaternion.LookRotation(new Vector3(1f, .42f, 0f), Vector3.forward);
                Quaternion rotation = Quaternion.Slerp(transform.rotation * Quaternion.Euler(0f, 0f, 180f), frame * palm, supportWeight);
                left.Place(target, rotation, -transform.right * 1.7f + elbowDown - transform.up * .6f, 1f - ropeWeight);
            }
            right.Grip(1f, true);
            left.Grip(supportWeight, false);
            right.Save();
            left.Save();

        }

        // Imported barrels point down local -X. Token's wrist-to-knuckle axis is +Y.
        private static readonly Quaternion ModelRotation = Quaternion.Euler(0f, 90f, 0f);
        private static readonly Quaternion GripRotation = Quaternion.LookRotation(Vector3.left, Vector3.forward);
        private static readonly Quaternion GripRotationInverse = Quaternion.Inverse(GripRotation);
        private static readonly Quaternion SupportRotation = Quaternion.LookRotation(new Vector3(.7f, 1f, 0f), Vector3.forward);

        private sealed class Arm
        {
            internal readonly Transform shoulder, hand;
            private readonly Transform elbow;
            private readonly Transform[] fingers = new Transform[12];
            internal float Length => Vector3.Distance(shoulder.position, elbow.position) + Vector3.Distance(elbow.position, hand.position) - .002f;
            private Quaternion upperPose, lowerPose, handPose;

            internal Arm(Animator animator, HumanBodyBones upper, HumanBodyBones lower, HumanBodyBones wrist)
            {
                shoulder = animator.GetBoneTransform(upper);
                elbow = animator.GetBoneTransform(lower);
                hand = animator.GetBoneTransform(wrist);
                var first = wrist == HumanBodyBones.RightHand ? HumanBodyBones.RightIndexProximal : HumanBodyBones.LeftIndexProximal;
                for (int i = 0; i < fingers.Length; ++i)
                    fingers[i] = animator.GetBoneTransform(first + i);
            }

            // Token v08 fingers extend along local Y and close towards the palm on Z.
            internal void Grip(float weight, bool trigger)
            {
                if (weight <= 0f) return;
                for (int i = 0; i < fingers.Length; ++i)
                {
                    Transform joint = fingers[i];
                    float curl = trigger && i < 3 ? 18f : trigger ? 56f : 36f;
                    joint.localRotation = Quaternion.Slerp(joint.localRotation, Quaternion.Euler(curl, 0f, 0f), weight);
                }
            }

            // Two-bone solve with an outward elbow hint. Clamp reach without stretching the skeleton.
            internal void Place(Vector3 target, Quaternion rotation, Vector3 hint, float weight)
            {
                Vector3 delta = target - shoulder.position;
                float a = Vector3.Distance(elbow.position, shoulder.position);
                float b = Vector3.Distance(hand.position, elbow.position);
                float d = Mathf.Clamp(delta.magnitude, Mathf.Abs(a - b) + .001f, a + b - .001f);
                float along = (a * a - b * b + d * d) / (2f * d);
                Vector3 bend = Vector3.ProjectOnPlane(hint, delta).normalized;
                Vector3 arm = delta.normalized * along + bend * Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
                var turn = Quaternion.FromToRotation(elbow.position - shoulder.position, arm);
                shoulder.rotation = Quaternion.Slerp(Quaternion.identity, turn, weight) * shoulder.rotation;
                turn = Quaternion.FromToRotation(hand.position - elbow.position, target - elbow.position);
                elbow.rotation = Quaternion.Slerp(Quaternion.identity, turn, weight) * elbow.rotation;
                hand.rotation = Quaternion.Slerp(hand.rotation, rotation, weight);
            }

            internal void Save()
            {
                upperPose = shoulder.localRotation;
                lowerPose = elbow.localRotation;
                handPose = hand.localRotation;
            }

            internal void Restore()
            {
                shoulder.localRotation = upperPose;
                elbow.localRotation = lowerPose;
                hand.localRotation = handPose;
            }
        }
    }
}
