using UnityEngine;

namespace CaveOfGold.Combat
{
    // The shared fall was authored without a shield. Keep its handle in the hand
    // and turn the shield toward the floor as the soldier settles.
    internal sealed class ShieldDeathContact : MonoBehaviour
    {
        private Transform hand;
        private Transform shield;
        private Bounds bounds;
        private float ground;

        internal void Initialize(Animator model)
        {
            ground = model.transform.position.y;
            hand = model.GetBoneTransform(HumanBodyBones.LeftHand);
            MeshFilter mesh = hand.GetComponentInChildren<MeshFilter>();
            shield = mesh.transform;
            bounds = mesh.sharedMesh.bounds;
        }

        private void LateUpdate()
        {
            float clearance = LowestPoint() - ground;
            if (clearance >= 0f) return;

            Vector3 normal = shield.up;
            Vector3 flat = normal.y >= 0f ? Vector3.up : Vector3.down;
            Quaternion settle = Quaternion.FromToRotation(normal, flat);
            hand.rotation = Quaternion.Slerp(Quaternion.identity, settle,
                Mathf.Clamp01(-clearance / 0.5f)) * hand.rotation;
            hand.position += Vector3.up * Mathf.Max(0f, ground - LowestPoint());
        }

        private float LowestPoint()
        {
            Vector3 size = bounds.extents;
            return shield.TransformPoint(bounds.center).y
                - Mathf.Abs(shield.TransformVector(Vector3.right * size.x).y)
                - Mathf.Abs(shield.TransformVector(Vector3.up * size.y).y)
                - Mathf.Abs(shield.TransformVector(Vector3.forward * size.z).y);
        }
    }
}
