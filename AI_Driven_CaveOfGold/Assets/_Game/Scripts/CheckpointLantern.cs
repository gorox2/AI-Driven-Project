using CaveOfGold.Combat;
using UnityEngine;

namespace CaveOfGold
{
    public sealed class CheckpointLantern : MonoBehaviour
    {
        [SerializeField] private TokenHealth token;
        [SerializeField] private RetryZone zone;
        [SerializeField] private Light glow;
        [SerializeField] private Renderer glass;
        [SerializeField] private Material lit;
        private float pulseUntil;
        private bool active;

        private void LateUpdate()
        {
            if (!active && token.ActiveCheckpoint == zone)
            {
                active = true;
                pulseUntil = Time.time + .6f;
                glass.sharedMaterial = lit;
                glow.enabled = true;
            }

            if (active)
            {
                float remaining = Mathf.Clamp01((pulseUntil - Time.time) / .6f);
                glow.intensity = 1.4f + 2f * Mathf.Sin(remaining * Mathf.PI);
            }
        }
    }
}
