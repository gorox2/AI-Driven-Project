using System;
using CaveOfGold.Combat;
using CaveOfGold.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveOfGold.Hook
{
    [RequireComponent(typeof(PlayerMovement), typeof(LineRenderer))]
    public sealed class HookSwing : MonoBehaviour
    {
        [Serializable]
        private sealed class Anchor
        {
            public Transform Point;
            public GameObject Highlight;
            internal Renderer Marker;
            internal SpriteRenderer Glow;
            internal float Brightness;
        }

        private const float MinimumSteerSpeed = 0.2f;

        [SerializeField] private Camera aimCamera;
        [SerializeField] private bool startWithHook;
        [SerializeField] private Anchor[] anchors = Array.Empty<Anchor>();
        [SerializeField] private HookPullTarget[] pullTargets = Array.Empty<HookPullTarget>();
        [SerializeField, Min(0.01f)] private float pullSpeed = 3f;
        [SerializeField, Min(0f)] private float pullGap = 0.25f;
        [SerializeField] private HookReleaseWind releaseWind;
        [SerializeField, Min(0f)] private float attachRange = 8f;
        [SerializeField, Range(0f, 0.5f)] private float aimRadiusFraction = 0.07f;
        [SerializeField, Min(0f)] private float steerAcceleration = 11f;
        [SerializeField, Min(0f)] private float steerSpeed = 8f;
        [SerializeField, Min(0f)] private float minimumBoostSpeed = 3f;
        [SerializeField, Min(0f)] private float releaseBoost = 2f;
        [SerializeField, Min(0f)] private float climbSpeed = 2f;
        [SerializeField, Min(0.01f)] private float minimumClimbLength = 1f;
        [SerializeField, Min(0f)] private float ropeJumpHorizontalSpeed = 4.5f;
        [SerializeField, Min(0f)] private float ropeJumpUpSpeed = 3f;

        [SerializeField] private Texture2D practicePullIcon;
        private SpriteRenderer practiceSymbol;
        private Material glowingBrass;
        private MaterialPropertyBlock anchorProperties;
        private Rigidbody body;
        private PlayerMovement movement;
        private LineRenderer rope;
        private Anchor highlightedAnchor;
        private HookPullTarget highlightedPullTarget;
        private HookPullTarget attachedPullTarget;
        private CapsuleCollider playerCapsule;
        private Transform attachedAnchor;
        private float ropeLength;
        private float initialRopeLength;
        private float attachmentEnergy;
        private bool releaseRequested;
        private int ropeJumpDirection;
        private bool hasDescended;
        private bool wasClimbing;

        private float DownwardGravity => body.useGravity ? -Physics.gravity.y : 0f;

        internal Transform AimAnchor => highlightedAnchor?.Point;
        internal HookPullTarget AimEnemy => highlightedPullTarget && highlightedPullTarget.IsEnemy ? highlightedPullTarget : null;
        internal bool HasClimbed { get; private set; }
        internal bool HasPulledEnemy { get; private set; }
        internal bool HasSwung { get; private set; }
        internal bool HasHook { get; private set; }
        internal bool IsAttached => attachedAnchor || attachedPullTarget;
        internal bool Climbing => wasClimbing;
        internal Transform AttachedAnchor => attachedAnchor;
        internal Vector3 RopePoint => attachedAnchor ? attachedAnchor.position : attachedPullTarget.Point;
        internal bool HasEnemyPull { get; private set; }

        internal void UnlockEnemyPull() => HasEnemyPull = true;

#if UNITY_EDITOR
        public bool EditorHook
        {
            get => HasHook;
            set
            {
                if (!value)
                {
                    ClearAttachments();
                    HasEnemyPull = false;
                }
                HasHook = value;
            }
        }

        public bool EditorEnemyPull
        {
            get => HasEnemyPull;
            set
            {
                if (value) AcquireHook();
                else if (attachedPullTarget && attachedPullTarget.IsEnemy) EndPull();
                HasEnemyPull = value;
            }
        }
#endif

        internal void AcquireHook()
        {
            HasHook = true;
        }

        private void Awake()
        {
            anchorProperties = new MaterialPropertyBlock();
            HasHook = startWithHook;
            body = GetComponent<Rigidbody>();
            movement = GetComponent<PlayerMovement>();
            playerCapsule = GetComponent<CapsuleCollider>();
            rope = GetComponent<LineRenderer>();
            rope.useWorldSpace = true;
            rope.positionCount = 2;
            rope.enabled = false;
        }

        private void Start()
        {
            var variation = new System.Random(141);
            if (practicePullIcon)
            {
                var icon = Sprite.Create(practicePullIcon, new Rect(0, 0, practicePullIcon.width,
                    practicePullIcon.height), Vector2.one * .5f, practicePullIcon.width);
                practiceSymbol = CombatEffects.Symbol(transform, icon, "Pull symbol");
            }
            foreach (var anchor in anchors)
            {
                if (!anchor?.Point) continue;
                if (anchor.Highlight) anchor.Highlight.SetActive(false);
                // Keep the same small brass variations on every visit and retry.
                var marker = anchor.Point.Find("Anchor marker");
                if (!marker || !marker.TryGetComponent<Renderer>(out var renderer)) continue;
                var material = renderer.sharedMaterial;
                if (!material || !material.HasProperty("_Smoothness") || !material.HasProperty("_BaseColor")) continue;
                if (!glowingBrass)
                {
                    glowingBrass = new Material(material);
                    glowingBrass.EnableKeyword("_EMISSION");
                }
                anchor.Marker = renderer;
                anchor.Glow = CombatEffects.AnchorGlow(anchor.Point);
                renderer.sharedMaterial = glowingBrass;
                float wear = (float)variation.NextDouble();
                Color brass = material.GetColor("_BaseColor");
                Color worn = brass * .96f;
                worn.a = brass.a;
                renderer.GetPropertyBlock(anchorProperties);
                anchorProperties.SetColor("_BaseColor", Color.Lerp(brass, worn, wear));
                anchorProperties.SetFloat("_Smoothness", material.GetFloat("_Smoothness") - .06f * wear);
                renderer.SetPropertyBlock(anchorProperties);
            }
        }

        private void Update()
        {
            if (Menu.GameMenu.InputBlocked) return;
            if (!HasHook)
            {
                return;
            }

            Mouse mouse = Mouse.current;
            if (attachedPullTarget is not null)
            {
                if (!attachedPullTarget || !attachedPullTarget.IsAvailable
                    || (!attachedPullTarget.IsEnemy && (mouse == null || !mouse.rightButton.isPressed)))
                {
                    EndPull();
                }
                return;
            }

            if (attachedAnchor is not null)
            {
                if (!attachedAnchor || !attachedAnchor.gameObject.activeInHierarchy
                    || mouse == null || !mouse.rightButton.isPressed)
                {
                    Detach();
                }
                else if (Keyboard.current is { } keyboard && keyboard.spaceKey.wasPressedThisFrame)
                {
                    releaseRequested = true;
                    ropeJumpDirection = ReadSteering(keyboard);
                }
                return;
            }

            Vector2 cursor = mouse != null ? mouse.position.ReadValue() : default;
            float radius = aimCamera ? Mathf.Min(aimCamera.pixelWidth, aimCamera.pixelHeight) * aimRadiusFraction : 0f;
            float closestDistance = radius * radius;
            bool canAim = mouse != null && aimCamera && aimCamera.pixelRect.Contains(cursor);
            Anchor target = canAim && !movement.IsGrounded() ? FindAnchor(cursor, ref closestDistance) : null;
            HookPullTarget pullTarget = canAim ? FindPullTarget(cursor, closestDistance) : null;
            if (pullTarget)
            {
                target = null;
            }

            SetHighlight(target);
            SetPullHighlight(pullTarget);
            if (Menu.GameMenu.HookPressBlocked) return;
            if (pullTarget && mouse.rightButton.wasPressedThisFrame && mouse.rightButton.isPressed)
            {
                attachedPullTarget = pullTarget;
                CombatEffects.Gold(pullTarget.Point);
                if (pullTarget.IsEnemy)
                {
                    pullTarget.BeginYank();
                    HasPulledEnemy = true;
                }
                SetPullHighlight(null);
                return;
            }

            if (target != null && mouse.rightButton.wasPressedThisFrame && mouse.rightButton.isPressed)
            {
                attachedAnchor = target.Point;
                CombatEffects.Gold(attachedAnchor.position);
                ropeLength = Vector3.Distance(body.position, AnchorPoint());
                initialRopeLength = ropeLength;
                attachmentEnergy = 0.5f * body.linearVelocity.sqrMagnitude + DownwardGravity * body.position.y;
                hasDescended = false;
                SetHighlight(null);
                movement.BeginSwing();
                HasSwung = true;
            }
        }

        private Anchor FindAnchor(Vector2 screenPoint, ref float closestDistance)
        {
            Anchor closest = null;
            float rangeSquared = attachRange * attachRange;
            foreach (Anchor anchor in anchors)
            {
                if (anchor == null || !anchor.Point || !anchor.Point.gameObject.activeInHierarchy)
                {
                    continue;
                }

                Vector2 offset = anchor.Point.position - body.position;
                if (offset.y <= 0f || offset.sqrMagnitude > rangeSquared)
                {
                    continue;
                }

                Vector3 projected = aimCamera.WorldToScreenPoint(anchor.Point.position);
                float aimDistance = ((Vector2)projected - screenPoint).sqrMagnitude;
                if (projected.z > 0f && aimCamera.pixelRect.Contains(projected) && aimDistance < closestDistance)
                {
                    closest = anchor;
                    closestDistance = aimDistance;
                }
            }
            return closest;
        }

        private HookPullTarget FindPullTarget(Vector2 cursor, float closestDistance)
        {
            HookPullTarget closest = null;
            float rangeSquared = attachRange * attachRange;
            foreach (HookPullTarget target in pullTargets)
            {
                if (!target || !target.CanAttach || (target.IsEnemy && !HasEnemyPull)
                    || ((Vector2)(target.Point - body.position)).sqrMagnitude > rangeSquared)
                {
                    continue;
                }

                Vector3 projected = aimCamera.WorldToScreenPoint(target.Point);
                float distance = ((Vector2)projected - cursor).sqrMagnitude;
                if (projected.z > 0f && aimCamera.pixelRect.Contains(projected) && distance < closestDistance
                    && target.HasClearLine(playerCapsule.bounds.center))
                {
                    closest = target;
                    closestDistance = distance;
                }
            }
            return closest;
        }

        private void SetPullHighlight(HookPullTarget next)
        {
            if (highlightedPullTarget == next)
            {
                return;
            }

            if (highlightedPullTarget)
            {
                highlightedPullTarget.SetHighlighted(false);
            }
            highlightedPullTarget = next;
            if (next)
            {
                next.SetHighlighted(true);
            }
        }

        private void EndPull()
        {
            if (attachedPullTarget && attachedPullTarget.IsEnemy)
            {
                attachedPullTarget.EndYank();
            }
            attachedPullTarget = null;
            rope.enabled = false;
        }

        private void SetHighlight(Anchor next)
        {
            highlightedAnchor = next;
        }

        private Vector3 AnchorPoint()
        {
            Vector3 point = attachedAnchor.position;
            point.z = body.position.z;
            return point;
        }

        private static int ReadSteering(Keyboard keyboard)
        {
            return keyboard == null ? 0 : (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
        }

        private void FixedUpdate()
        {
            if (attachedPullTarget)
            {
                bool continues = attachedPullTarget.IsAvailable && (attachedPullTarget.IsEnemy
                    ? attachedPullTarget.YankStep(playerCapsule, Time.fixedDeltaTime, pullGap)
                    : attachedPullTarget.PullStep(playerCapsule, pullSpeed * Time.fixedDeltaTime, pullGap));
                if (!continues)
                {
                    EndPull();
                }
                return;
            }

            if (!attachedAnchor)
            {
                return;
            }

            Vector3 offset = body.position - AnchorPoint();
            Vector3 velocity = body.linearVelocity;
            if (movement.IsGrounded())
            {
                Detach();
                return;
            }

            var keyboard = Keyboard.current;
            float step = Time.fixedDeltaTime;
            int climb = keyboard == null ? 0 : (keyboard.sKey.isPressed ? 1 : 0) - (keyboard.wKey.isPressed ? 1 : 0);
            float shortestLength = Mathf.Min(minimumClimbLength, initialRopeLength);
            // Start each climb step at the actual reach so a blocked step cannot build up a correction.
            float currentLength = Mathf.Clamp(offset.magnitude, shortestLength, initialRopeLength);
            float nextLength = Mathf.Clamp(currentLength + climb * climbSpeed * step, shortestLength, initialRopeLength);
            bool climbing = climb != 0 && Mathf.Abs(nextLength - currentLength) > 0.0001f;
            if (climbing || wasClimbing)
            {
                Vector3 radial = offset.normalized;
                velocity -= radial * Vector3.Dot(velocity, radial);
                if (climbing) HasClimbed = true;
                ropeLength = climbing ? nextLength : currentLength;
                hasDescended = false;
                if (wasClimbing && !climbing)
                {
                    attachmentEnergy = 0.5f * velocity.sqrMagnitude + DownwardGravity * body.position.y;
                }
            }
            else
            {
                hasDescended |= velocity.y < 0f;
            }

            wasClimbing = climbing;
            if (releaseRequested)
            {
                releaseRequested = false;
                if (hasDescended && velocity.y > 0f && velocity.sqrMagnitude >= minimumBoostSpeed * minimumBoostSpeed)
                {
                    Vector3 direction = velocity.normalized;
                    body.linearVelocity = velocity + direction * releaseBoost;
                    Detach();
                    if (releaseWind)
                    {
                        releaseWind.Play(direction);
                    }
                    return;
                }

                if (ropeJumpDirection != 0)
                {
                    velocity.x = ropeJumpDirection * Mathf.Max(ropeJumpHorizontalSpeed, velocity.x * ropeJumpDirection);
                    velocity.y = Mathf.Max(ropeJumpUpSpeed, velocity.y);
                    body.linearVelocity = velocity;
                    Detach();
                    return;
                }
            }

            int steer = ReadSteering(keyboard);
            if (steer != 0 && offset.sqrMagnitude > 0.0001f)
            {
                Vector3 tangent = Vector3.Cross(Vector3.forward, offset).normalized;
                float alongArc = Vector3.Dot(velocity, tangent);
                float speedInInputDirection = alongArc * steer;
                if (speedInInputDirection < 0f && velocity.y >= 0f)
                {
                    velocity += tangent * (Mathf.MoveTowards(alongArc, 0f, steerAcceleration * step) - alongArc);
                }
                else if (speedInInputDirection >= MinimumSteerSpeed)
                {
                    // Steering can recover lost speed, up to the energy Token had when the rope attached.
                    float perpendicularSpeedSquared = velocity.sqrMagnitude - alongArc * alongArc;
                    float availableSpeedSquared = 2f * (attachmentEnergy - DownwardGravity * body.position.y)
                        - perpendicularSpeedSquared;
                    float speedLimit = Mathf.Min(steerSpeed, Mathf.Sqrt(Mathf.Max(0f, availableSpeedSquared)));
                    float addedSpeed = Mathf.Clamp(speedLimit - speedInInputDirection, 0f, steerAcceleration * step);
                    velocity += tangent * (steer * addedSpeed);
                }
            }

            // The attached rope stays taut below anchor height, including while its length changes.
            Vector3 gravityStep = body.useGravity ? Physics.gravity * step : Vector3.zero;
            Vector3 predictedOffset = offset + (velocity + gravityStep) * step;
            Vector3 limitedOffset = predictedOffset;
            limitedOffset.y = Mathf.Min(0f, limitedOffset.y);
            if (limitedOffset.sqrMagnitude < 0.000001f)
            {
                limitedOffset = offset;
            }
            limitedOffset = limitedOffset.normalized * ropeLength;
            velocity += (limitedOffset - predictedOffset) / step;
            body.linearVelocity = velocity;
        }

        private void LateUpdate()
        {
            bool canAttach = CombatEffects.Available && HasHook && !IsAttached && !movement.IsGrounded();
            foreach (var anchor in anchors)
            {
                if (anchor == null || !anchor.Marker) continue;
                Vector2 offset = anchor.Point.position - body.position;
                bool eligible = canAttach && offset.y > 0 && offset.sqrMagnitude <= attachRange * attachRange;
                SetBrightness(anchor, eligible ? (highlightedAnchor == anchor ? 1.5f : .28f) : 0f);
            }
            if (practiceSymbol)
            {
                var enemy = AimEnemy;
                CombatEffects.ShowSymbol(practiceSymbol, enemy ? enemy.Point + Vector3.up * 1.2f : Vector3.zero,
                    .46f, enemy && enemy.CanAttach ? 1 : 0);
            }
            if (attachedPullTarget)
            {
                rope.SetPosition(0, transform.position);
                rope.SetPosition(1, attachedPullTarget.Point);
                rope.enabled = true;
                return;
            }

            if (!attachedAnchor)
            {
                return;
            }

            rope.SetPosition(0, transform.position);
            rope.SetPosition(1, attachedAnchor.position);
            rope.enabled = true;
        }

        private void SetBrightness(Anchor anchor, float brightness)
        {
            if (!anchor.Marker || anchor.Brightness == brightness) return;
            anchor.Brightness = brightness;
            anchor.Marker.GetPropertyBlock(anchorProperties);
            anchorProperties.SetColor("_EmissionColor", new Color(1f, .65f, .18f) * brightness);
            anchor.Marker.SetPropertyBlock(anchorProperties);
            if (!anchor.Glow) return;
            bool selected = brightness > .5f;
            CombatEffects.ShowSymbol(anchor.Glow, anchor.Marker.bounds.center, selected ? 1.05f : .82f, brightness);
            anchor.Glow.color = new Color(1f, .72f, .24f, selected ? .60f : .28f);
        }

        private void OnDestroy()
        {
            if (glowingBrass) Destroy(glowingBrass);
            if (practiceSymbol) Destroy(practiceSymbol.sprite);
        }

        private void OnDisable() => ClearAttachments();

        private void ClearAttachments()
        {
            foreach (var anchor in anchors)
                if (anchor != null) SetBrightness(anchor, 0);
            if (practiceSymbol) practiceSymbol.enabled = false;
            SetHighlight(null);
            SetPullHighlight(null);
            if (attachedPullTarget is not null)
            {
                EndPull();
            }
            if (attachedAnchor is not null)
            {
                Detach();
            }
        }

        private void Detach()
        {
            if (attachedAnchor && isActiveAndEnabled) CombatEffects.Gold(attachedAnchor.position);
            attachedAnchor = null;
            releaseRequested = false;
            wasClimbing = false;
            rope.enabled = false;
            movement.EndSwing();
        }
    }
}
