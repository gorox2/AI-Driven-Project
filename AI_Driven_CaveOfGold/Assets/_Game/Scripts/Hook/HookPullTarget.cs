using UnityEngine;

namespace CaveOfGold.Hook
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class HookPullTarget : MonoBehaviour
    {
        [SerializeField] private GameObject highlight;

        [SerializeField] private BoxCollider enemyPullBounds;
        [SerializeField] private GameObject staggerIndicator;
        [SerializeField, Min(0.01f)] private float yankDistance = 2f;
        [SerializeField, Min(0.01f)] private float yankDuration = 0.25f;
        [SerializeField, Min(0f)] private float staggerDuration = 0.5f;

        private float yankRemaining;
        private float staggerUntil;
        private bool yanking;
        private Vector3 initialPosition;
        private BoxCollider box;
        private Rigidbody body;

        internal event System.Action YankStarted;

        internal bool IsEnemy => enemyPullBounds != null;
        internal bool IsReacting => yanking || Time.time < staggerUntil;
        internal bool CanAttach => IsAvailable && !IsReacting;
        internal Vector3 Point => box.bounds.center;
        internal bool IsAvailable => isActiveAndEnabled && box.enabled;

        private void Awake()
        {
            box = enemyPullBounds ? enemyPullBounds : GetComponent<BoxCollider>();
            body = GetComponent<Rigidbody>();
            initialPosition = body.position;
            SetHighlighted(false);
        }

        private void Update()
        {
            if (staggerIndicator && staggerIndicator.activeSelf && !IsReacting)
            {
                staggerIndicator.SetActive(false);
            }
        }

        private void OnDisable() => ClearReaction();

        internal void BeginYank()
        {
            yankRemaining = yankDistance;
            yanking = true;
            YankStarted?.Invoke();
        }

        internal bool YankStep(CapsuleCollider player, float deltaTime, float gap)
        {
            float step = Mathf.Min(yankRemaining, yankDistance / yankDuration * deltaTime);
            bool canContinue = PullStep(player, step, gap, out float travel);
            yankRemaining -= travel;
            return canContinue && yankRemaining > 0.0001f;
        }

        internal void EndYank()
        {
            if (!yanking)
            {
                return;
            }

            yanking = false;
            staggerUntil = Time.time + staggerDuration;
            if (staggerIndicator)
            {
                staggerIndicator.SetActive(true);
            }
        }

        internal void ResetPosition()
        {
            // Defeated enemies are inactive. Set the Transform so activation uses the spawn.
            transform.position = initialPosition;
            body.position = initialPosition;
            ClearReaction();
        }

        private void ClearReaction()
        {
            yanking = false;
            staggerUntil = 0f;
            SetHighlighted(false);
            if (staggerIndicator)
            {
                staggerIndicator.SetActive(false);
            }
        }

        internal void SetHighlighted(bool visible)
        {
            if (highlight)
            {
                highlight.SetActive(visible);
            }
        }

        internal bool HasClearLine(Vector3 origin)
        {
            Vector3 offset = Point - origin;
            return !Physics.Raycast(origin, offset.normalized, out RaycastHit hit, offset.magnitude,
                       Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                   || hit.collider.attachedRigidbody == body;
        }

        internal bool PullStep(CapsuleCollider player, float step, float gap) =>
            PullStep(player, step, gap, out _);

        private bool PullStep(CapsuleCollider player, float step, float gap, out float travel)
        {
            Bounds bounds = box.bounds;
            if (IsEnemy)
            {
                // Sweep down to foot level even when the aim point is on the torso.
                Vector3 feet = bounds.min;
                feet.y = Mathf.Min(feet.y, body.position.y);
                bounds.Encapsulate(feet);
            }

            Bounds playerBounds = player.bounds;
            float side = Mathf.Sign(playerBounds.center.x - bounds.center.x);
            float remaining = Mathf.Abs(playerBounds.center.x - bounds.center.x)
                              - bounds.extents.x - playerBounds.extents.x - gap;
            travel = 0f;
            if (remaining <= 0f)
            {
                return false;
            }

            Vector3 direction = Vector3.right * side;
            travel = Mathf.Min(step, remaining);
            Vector3 halfSize = bounds.extents;
            // Leave the supporting floor out of the horizontal sweep.
            halfSize.y -= Mathf.Min(0.01f, halfSize.y * 0.1f);
            foreach (RaycastHit hit in Physics.BoxCastAll(bounds.center, halfSize, direction,
                         Quaternion.identity, travel, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.attachedRigidbody != body && hit.collider != player)
                {
                    travel = Mathf.Min(travel, Mathf.Max(0f, hit.distance - 0.001f));
                }
            }

            if (IsEnemy && travel > 0f && !HasSupport(bounds, direction, travel))
            {
                travel = 0f;
            }

            if (travel > 0f)
            {
                body.MovePosition(body.position + direction * travel);
            }
            return travel >= step && travel < remaining;
        }

        private bool HasSupport(Bounds bounds, Vector3 direction, float travel)
        {
            // Probe the leading edge before stepping over a drop.
            Vector3 origin = bounds.center + direction * (bounds.extents.x + travel);
            foreach (RaycastHit hit in Physics.RaycastAll(origin, Vector3.down, bounds.extents.y + 0.08f,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.attachedRigidbody != body && hit.normal.y > 0.5f)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
