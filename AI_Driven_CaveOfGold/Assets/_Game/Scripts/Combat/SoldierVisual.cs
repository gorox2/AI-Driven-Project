using UnityEngine;

namespace CaveOfGold.Combat
{
    public sealed class SoldierVisual : MonoBehaviour
    {
        [SerializeField] private Animator model;
        [SerializeField] private Transform muzzle;

        private FirearmSoldier rifle;
        private ShieldSoldier shield;
        private Transform spine;
        private Quaternion aimedRotation;
        private Vector3 aimedOffset;
        private GameObject corpse;
        private float pose;
        private float facing;
        private float firedAt;
        private bool recovering;

        private void Awake()
        {
            rifle = GetComponent<FirearmSoldier>();
            shield = GetComponent<ShieldSoldier>();
            if (rifle)
            {
                rifle.AimUpdated += Aim;
                rifle.Fired += OnFired;
            }
            spine = model.GetBoneTransform(HumanBodyBones.Spine);
            ResetPose();
        }

        private void OnDestroy()
        {
            if (rifle)
            {
                rifle.AimUpdated -= Aim;
                rifle.Fired -= OnFired;
            }
            if (corpse) Destroy(corpse);
        }

        private void OnFired()
        {
            firedAt = Time.time;
            recovering = true;
        }

        internal void ResetPose()
        {
            if (corpse) Destroy(corpse);
            recovering = false;
            facing = -1f;
            model.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            Sample(0f);
        }

        internal void PlayDeath()
        {
            Animator death = Instantiate(model, model.transform.position, model.transform.rotation);
            corpse = death.gameObject;
            death.Play("Death", 0, 0f);
            death.Update(0f);
            if (shield) corpse.AddComponent<ShieldDeathContact>().Initialize(death);
            Destroy(corpse, 1.8f);
        }

        private void LateUpdate()
        {
            if (shield) UpdateShield();
            else if (rifle.IsPreparing || recovering && Time.time == firedAt)
            {
                // Animator evaluation runs between the combat tick and rendering.
                spine.localPosition = aimedOffset;
                spine.rotation = aimedRotation;
            }
            else
            {
                Sample(Mathf.MoveTowards(pose, 0f, Time.deltaTime * 60f));
            }
        }

        private void Sample(float frame)
        {
            pose = frame;
            model.Play("Combat", 0, frame / 90f);
            model.Update(0f);
        }

        private void UpdateShield()
        {
            float remaining = shield.ExposureRemaining;
            if (remaining <= 0f)
            {
                Sample(0f);
                return;
            }

            float elapsed = shield.ExposureDuration - remaining;
            // Open on the yank, hold clear, then finish closing at the protection boundary.
            float frame = Mathf.Lerp(15f, 22f, elapsed / 0.15f);
            if (remaining < 0.25f)
                frame = Mathf.Lerp(90f, 80f, remaining / 0.25f);
            Sample(frame);
            // Turn the raised shield clear of the torso in the side-on camera.
            float opening = Mathf.InverseLerp(90f, 80f, frame);
            spine.Rotate(Vector3.up, 30f * opening, Space.World);
        }

        private void Aim(Vector3 target, float raise)
        {
            float side = target.x - transform.position.x;
            if (Mathf.Abs(side) > 0.01f)
                facing = Mathf.Sign(side);
            model.transform.localRotation = Quaternion.Euler(0f, 90f * facing, 0f);

            // Keep the rifle closer to the chest when Token is within reach.
            float close = Mathf.InverseLerp(3f, 1.25f, Mathf.Abs(side));
            float readyFrame = Mathf.Lerp(22f, 8f, close);
            float frame = Mathf.Lerp(8f, readyFrame, raise);
            if (recovering)
            {
                // The next warning can start while the rifle is still lowering.
                float recoveryFrame = readyFrame - (Time.time - firedAt) * 65f;
                recovering = recoveryFrame > frame;
                frame = Mathf.Max(frame, recoveryFrame);
            }
            Sample(frame);
            spine.position -= model.transform.forward * (0.14f * close * raise);

            // A turn moves the muzzle as well as the barrel. Reduce the turn
            // near the target so consecutive corrections do not overshoot.
            float reach = Vector3.Distance(target, spine.position);
            for (int pass = 0; pass < 6; pass++)
            {
                Vector3 aim = target - muzzle.position;
                if (aim.sqrMagnitude < 0.0001f || Vector3.Dot(aim, model.transform.forward) <= 0f) break;
                Quaternion correction = Quaternion.FromToRotation(muzzle.forward, aim);
                float weight = Mathf.Clamp01(aim.magnitude / reach) * raise;
                spine.rotation = Quaternion.Slerp(Quaternion.identity, correction, weight) * spine.rotation;
                if (raise < 1f || Quaternion.Angle(Quaternion.identity, correction) < 0.1f) break;
            }
            if (recovering)
            {
                float recoil = Mathf.Clamp01(1f - (Time.time - firedAt) / 0.12f);
                spine.Rotate(Vector3.forward, 3f * facing * recoil, Space.World);
            }
            aimedOffset = spine.localPosition;
            aimedRotation = spine.rotation;
        }
    }
}
