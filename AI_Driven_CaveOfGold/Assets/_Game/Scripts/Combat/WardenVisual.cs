using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Phase = CaveOfGold.Combat.MinigunBoss.Phase;

namespace CaveOfGold.Combat
{
    public sealed class WardenVisual : MonoBehaviour
    {
        // Phase order: Brace, SpinUp, Fire, Recover, Death.
        [SerializeField] private AnimationClip[] clips;
        private readonly AnimationClipPlayable[] players = new AnimationClipPlayable[5];
        private PlayableGraph graph;
        private AnimationMixerPlayable mixer;
        private MinigunBoss owner;
        private Dictionary<string, Transform> bones;
        private Transform[] arms, legs, hands, poseBones;
        private Quaternion[] lastPose;
        private Quaternion pelvisRotation;
        private readonly Pose[] initial = new Pose[2];
        private Transform[] ankles, armor;
        private Transform gun, rotor, belt;
        private Quaternion rotorRest;
        private Pose gunRest, impact;
        private const float TurnSeconds = .65f;
        private const float RaiseSeconds = .18f;
        private float spin, elapsed, deathTime, facing, aimWeight;
        private Vector3 lastAim;
        internal bool IsAimed => aimWeight >= 1;
        private int current;
        private bool dying, released;
        private Quaternion beltRotation;
        private Vector3 beltScale;
        private Vector3 inlet, outlet;
        private readonly List<GameObject> debris = new();

        internal Vector3 Muzzle => bones["Muzzle"].position;

        internal void Initialize(MinigunBoss boss)
        {
            owner = boss;
            owner.ArmorThresholdReached += BreakArmor;
            owner.HealthReset += ResetPose;
            bones = GetComponentsInChildren<Transform>(true).ToDictionary(t => t.name);
            arms = new[] { bones["upperarm_r"], bones["upperarm_l"] };
            legs = new[] { bones["thigh_r"], bones["thigh_l"] };
            hands = new[] { bones["hand_r"], bones["hand_l"] };
            poseBones = bones["pelvis"].GetComponentsInChildren<Transform>()
                .Where(t => t != bones["pelvis"] && t != bones["Minigun"] && t != bones["FeedBelt"]).ToArray();
            lastPose = new Quaternion[poseBones.Length];
            ankles = new[] { bones["foot_r"], bones["foot_l"] };
            armor = new[] { bones["Chest"], bones["ShoulderL"], bones["ShoulderR"], bones["ThighL"], bones["ThighR"] };
            gun = bones["Minigun"];
            gunRest = new Pose(gun.localPosition, gun.localRotation);
            rotor = bones["BarrelAssembly"];
            rotorRest = rotor.localRotation;
            belt = bones["FeedBelt"];
            var animator = GetComponent<Animator>();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create("Warden");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            mixer = AnimationMixerPlayable.Create(graph, clips.Length);
            AnimationPlayableOutput.Create(graph, "Pose", animator).SetSourcePlayable(mixer);
            for (int i = 0; i < clips.Length; i++)
            {
                players[i] = AnimationClipPlayable.Create(graph, clips[i]);
                players[i].SetApplyFootIK(false);
                graph.Connect(players[i], 0, mixer, i);
            }
            graph.Play();
            Evaluate((int)Phase.Firing, 0);
            beltRotation = belt.localRotation;
            beltScale = belt.localScale;
            inlet = belt.InverseTransformPoint(bones["BeltInlet"].position);
            outlet = belt.InverseTransformPoint(bones["BeltOutlet"].position);
        }

        private void OnDestroy()
        {
            if (owner)
            {
                owner.ArmorThresholdReached -= BreakArmor;
                owner.HealthReset -= ResetPose;
            }
            if (graph.IsValid()) graph.Destroy();
            foreach (var piece in debris) if (piece) Destroy(piece);
        }

        private void ResetPose()
        {
            transform.SetParent(owner.transform, false);
            transform.localPosition = Vector3.zero;
            foreach (var piece in debris) Destroy(piece);
            debris.Clear();
            foreach (var plate in armor) plate.gameObject.SetActive(true);
            bones["Visor"].gameObject.SetActive(true);
            gun.SetLocalPositionAndRotation(gunRest.position, gunRest.rotation);
            dying = released = false;
            elapsed = deathTime = spin = 0;
            facing = 1;
            aimWeight = 0;
            lastAim = Vector3.left;
            Sample(Phase.Idle, 0, Vector3.left, 0);
        }

        private void BreakArmor()
        {
            foreach (var plate in armor)
            {
                var piece = Instantiate(plate.gameObject, plate.position, plate.rotation);
                piece.transform.localScale = plate.lossyScale;
                plate.gameObject.SetActive(false);
                debris.Add(piece);
                // Free fall for a short interval, without colliders or gameplay contacts.
                var body = piece.AddComponent<Rigidbody>();
                body.linearVelocity = (plate.position - transform.position - Vector3.up).normalized + Vector3.up;
                body.angularVelocity = plate.right * 5;
                Destroy(piece, .65f);
            }
        }

        private void Evaluate(int index, float time)
        {
            mixer.SetInputWeight(current, 0);
            current = index;
            mixer.SetInputWeight(index, 1);
            players[index].SetTime(time);
            graph.Evaluate(0);
        }

        internal void Sample(Phase phase, float progress, Vector3 direction, float dt, float warningDuration = 1.5f)
        {
            int index = (int)phase;
            elapsed = current == index ? elapsed + dt : 0;
            float t = clips[index].isLooping ? elapsed % clips[index].length : progress * clips[index].length;
            Evaluate(index, t);
            float speed = phase switch
            {
                Phase.SpinUp => progress,
                Phase.Firing => 1,
                Phase.Recovery => 1 - progress,
                _ => 0
            };
            spin = (spin + speed * dt * 1080) % 360;
            rotor.localRotation = rotorRest * Quaternion.AngleAxis(spin, Vector3.forward);
            float turnDt = phase == Phase.SpinUp ? dt * Mathf.Max(1, (TurnSeconds + RaiseSeconds) / warningDuration) : dt;
            UpdateFacing(phase, direction, turnDt);
            FitBelt();
        }

        private void UpdateFacing(Phase phase, Vector3 direction, float dt)
        {
            bool tracking = phase == Phase.SpinUp || phase == Phase.Firing;
            if (tracking)
            {
                lastAim = direction;
                float target = Mathf.InverseLerp(50, 130, Vector2.Angle(Vector2.right, direction));
                // Finish a quick turn during acquisition, even for shortened warning settings.
                if (phase == Phase.Firing || IsAimed) facing = target;
                else facing = Mathf.MoveTowards(facing, target, dt / TurnSeconds);
                if (phase == Phase.Firing) aimWeight = 1;
                else if (facing == target) aimWeight = Mathf.MoveTowards(aimWeight, 1, dt / RaiseSeconds);
            }
            else
            {
                aimWeight = Mathf.MoveTowards(aimWeight, 0, dt / RaiseSeconds);
                if (aimWeight == 0 && Mathf.Abs(direction.x) > .1f)
                    facing = Mathf.MoveTowards(facing, direction.x < 0 ? 1 : 0, dt / TurnSeconds);
            }

            transform.localRotation = Yaw(90);
            float turn = 180 * Smooth(facing);
            Vector3 low = Yaw(turn) * Quaternion.AngleAxis(-16, Vector3.forward) * Vector3.right;
            Vector3 aim = Vector3.Slerp(low, lastAim, Smooth(aimWeight));
            ApplyTracking(bones, aim, facing, turn, Mathf.Max(0, aim.y));
        }

        private void FitBelt()
        {
            // Align the approved curved mesh between both live sockets without changing its import.
            var anchor = bones["BeltOutlet"].position;
            var span = bones["BeltInlet"].position - anchor;
            belt.localScale = beltScale;
            belt.localRotation = beltRotation;
            var fitted = belt.TransformVector(inlet - outlet);
            belt.rotation = Quaternion.FromToRotation(fitted, span) * belt.rotation;
            belt.localScale *= span.magnitude / fitted.magnitude;
            belt.position += anchor - belt.TransformPoint(outlet);
        }

        internal void PlayDeath()
        {
            dying = true;
            pelvisRotation = bones["pelvis"].rotation;
            for (int i = 0; i < lastPose.Length; i++) lastPose[i] = poseBones[i].localRotation;
            transform.SetParent(owner.transform.parent, true);
            transform.rotation = Yaw(facing < .5f ? 90 : -90);
            Evaluate((int)Phase.Defeated, 0);
            BlendDeath(0);
            FitBelt();
        }

        private void BlendDeath(float weight)
        {
            var pelvis = bones["pelvis"];
            pelvis.rotation = Quaternion.Slerp(pelvisRotation, pelvis.rotation, weight);
            for (int i = 0; i < poseBones.Length; i++)
                poseBones[i].localRotation = Quaternion.Slerp(lastPose[i], poseBones[i].localRotation, weight);
        }

        private void LateUpdate()
        {
            if (!dying) return;
            const float impactTime = 88f / 30;
            deathTime += Time.deltaTime;
            if (!released && deathTime >= impactTime)
            {
                Evaluate(current, impactTime);
                impact = new Pose(gun.position, gun.rotation);
                bones["Visor"].gameObject.SetActive(false);
                released = true;
            }
            float end = clips[current].length;
            Evaluate(current, Mathf.Min(deathTime, end));
            if (deathTime < .15f) BlendDeath(deathTime / .15f);
            if (released) gun.SetPositionAndRotation(impact.position, impact.rotation);
            FitBelt();
            if (deathTime >= end) dying = false;
        }

        private static float Smooth(float x) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(x));
        private static Quaternion Yaw(float v) => Quaternion.AngleAxis(v, Vector3.up);
        private static void Reach(Transform upper, Transform mid, Transform end, Vector3 goal, Quaternion rotation, Vector3 pole)
        {
            var v = goal - upper.position;
            var n = v.normalized;
            float a = (upper.position - mid.position).magnitude, b = (mid.position - end.position).magnitude;
            float d = Mathf.Clamp(v.magnitude, Mathf.Abs(a - b) + .00001f, a + b - .00001f);
            float f = (a * a - b * b + d * d) / (2 * d);
            var bend = n * f + Vector3.ProjectOnPlane(pole, n).normalized * Mathf.Sqrt(Mathf.Max(0, a * a - f * f));
            upper.rotation = Quaternion.FromToRotation(mid.position - upper.position, bend) * upper.rotation;
            mid.rotation = Quaternion.FromToRotation(end.position - mid.position, goal - mid.position) * mid.rotation;
            end.rotation = rotation;
        }

        // Call once after a fresh Humanoid evaluation. Adapted from Tools/Unity/WardenTracking.
        private void ApplyTracking(Dictionary<string, Transform> b, Vector3 direction, float progress, float turn, float liftWeight)
        {
            var root = b["SK_Soldier"].parent;
            var spine = b["spine_01"];
            var muzzle = b["Muzzle"];
            var barrel = b["BarrelAssembly"];
            // Alternate planted and swinging legs through three 60-degree steps per foot.
            var pelvis = b["pelvis"];
            float step = progress * 6;
            float bodyTurn = step * 30;
            var spineQ = spine.rotation;
            for (int i = 0; i < 2; i++) initial[i] = new Pose(ankles[i].position, ankles[i].rotation);
            pelvis.rotation = Yaw(bodyTurn) * pelvis.rotation;
            for (int k = 0; k < 2; k++)
            {
                float phase = Mathf.Clamp(step - k, 0, 6);
                float swing = 0, lift = 0;
                for (int stride = 0; stride < 3; stride++)
                {
                    float part = Mathf.Clamp01(phase - 2 * stride);
                    swing += 60 * Smooth(part);
                    lift += .093f * Mathf.Sin(part * Mathf.PI);
                }

                var goal = root.position + Yaw(swing) * (initial[k].position - root.position) + Vector3.up * lift;
                Reach(legs[k], ankles[k].parent, ankles[k], goal, Yaw(swing) * initial[k].rotation, Yaw(swing) * root.forward);
            }

            var right = Yaw(turn) * root.right;
            float elev = Mathf.Atan2(direction.y, new Vector2(direction.x, direction.z).magnitude) * Mathf.Rad2Deg;
            // Lower the whole brace so the support arm stays within reach during the turn.
            Vector3 bore = (muzzle.position - barrel.position).normalized;
            float bracePitch = Mathf.Asin(Mathf.Clamp(bore.y, -1, 1)) * Mathf.Rad2Deg;
            float lean = Mathf.Lerp(-16 - bracePitch, 36 * liftWeight, Smooth(aimWeight));
            spine.rotation = Quaternion.AngleAxis(-lean, right) * Yaw(turn) * spineQ;
            b["Head"].rotation = Quaternion.AngleAxis(-.36f * elev, right) * b["Head"].rotation;
            var pivot = b["BeltInlet"].position;
            var delta = Quaternion.FromToRotation(muzzle.position - barrel.position, direction);
            for (int i = 0; i < 2; i++)
            {
                var top = arms[i];
                var mid = hands[i].parent;
                var hand = hands[i];
                Reach(top, mid, hand, pivot + delta * (hand.position - pivot), delta * hand.rotation, mid.position - top.position);
            }
        }
    }
}
