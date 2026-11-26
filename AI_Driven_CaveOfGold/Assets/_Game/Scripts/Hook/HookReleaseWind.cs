using System;
using UnityEngine;

namespace CaveOfGold.Hook
{
    public sealed class HookReleaseWind : MonoBehaviour
    {
        [SerializeField] private LineRenderer[] streaks = Array.Empty<LineRenderer>();
        [SerializeField, Min(0.01f)] private float duration = 0.22f;

        private Vector3 direction;
        private float remaining;

        public void Play(Vector3 releaseDirection)
        {
            direction = releaseDirection;
            remaining = duration;
        }

        private void LateUpdate()
        {
            if (remaining <= 0f)
            {
                return;
            }

            Vector3 across = Vector3.Cross(Vector3.forward, direction);
            float life = remaining / duration;
            for (int i = 0; i < streaks.Length; i++)
            {
                var streak = streaks[i];
                float side = i - (streaks.Length - 1) * 0.5f;
                Vector3 front = transform.position + across * (side * 0.46f)
                    - direction * (0.28f + 0.13f * Mathf.Abs(side)) + Vector3.back * 0.6f;
                streak.SetPosition(0, front);
                streak.SetPosition(1, front - direction * ((1.05f - 0.23f * Mathf.Abs(side)) * life));
                streak.enabled = true;
            }

            remaining -= Time.deltaTime;
            if (remaining <= 0f)
            {
                HideStreaks();
            }
        }

        private void OnDisable()
        {
            remaining = 0f;
            HideStreaks();
        }

        private void HideStreaks()
        {
            foreach (LineRenderer streak in streaks)
            {
                streak.enabled = false;
            }
        }
    }
}
