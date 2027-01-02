using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class HealthPickup : MonoBehaviour
    {
        [SerializeField, Range(.01f, 1f)] private float fraction = .25f;

        private void OnTriggerStay(Collider other)
        {
            if (other.attachedRigidbody && other.attachedRigidbody.TryGetComponent(out TokenHealth token)
                && token.RestoreHealth(Mathf.RoundToInt(token.MaxHealth * fraction)))
                gameObject.SetActive(false);
        }
    }
}
