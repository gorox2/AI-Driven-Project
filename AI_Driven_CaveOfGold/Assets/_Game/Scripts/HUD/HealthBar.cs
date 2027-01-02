using CaveOfGold.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace CaveOfGold.HUD
{
    public sealed class HealthBar : MonoBehaviour
    {
        [SerializeField] private Image fill;
        [SerializeField] private Image trail;
        [SerializeField, Min(0f)] private float delay = .25f;
        [SerializeField, Min(.01f)] private float duration = .35f;

        private IHealthSource source;
        private float previous, current, trailing;
        private float hitTime;
        private bool damaged;

        internal bool RecentlyHit => damaged && Time.time - hitTime < 3f && source.CurrentHealth > 0;

        internal void Bind(IHealthSource health)
        {
            source = health;
            source.HealthChanged += Changed;
            source.HealthReset += ResetFill;
            ResetFill();
        }

        private void OnDestroy()
        {
            if (source == null) return;
            source.HealthChanged -= Changed;
            source.HealthReset -= ResetFill;
        }

        private void ResetFill()
        {
            damaged = false;
            current = trailing = (float)source.CurrentHealth / source.MaxHealth;
            SetWidth(fill, current);
            SetWidth(trail, trailing);
        }

        private void Changed(int remaining)
        {
            float fraction = (float)remaining / source.MaxHealth;
            if (fraction >= current)
            {
                ResetFill();
                return;
            }
            previous = trailing;
            current = fraction;
            SetWidth(fill, current);
            hitTime = Time.time;
            damaged = true;
        }

        private void LateUpdate()
        {
            if (!damaged) return;
            float elapsed = Time.time - hitTime - delay;
            trailing = Mathf.SmoothStep(previous, current, elapsed / duration);
            SetWidth(trail, trailing);
        }

        private static void SetWidth(Image image, float fraction)
        {
            image.rectTransform.anchorMax = new Vector2(fraction, 1f);
        }
    }
}
