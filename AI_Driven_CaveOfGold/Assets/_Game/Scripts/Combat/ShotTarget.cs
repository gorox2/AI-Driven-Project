using UnityEngine;

namespace CaveOfGold.Combat
{
    public sealed class ShotTarget : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer flashRenderer;
        [SerializeField, Min(0f)] private float flashDuration = 0.15f;
        [SerializeField] private Color flashColor = Color.yellow;

        private MaterialPropertyBlock original;
        private MaterialPropertyBlock flash;
        private float flashUntil;
        private bool flashing;

        private void Awake()
        {
            original = new MaterialPropertyBlock();
            flash = new MaterialPropertyBlock();
        }

        internal event System.Action Hit;

        internal void ReceiveHit()
        {
            Flash(flashColor);
            Hit?.Invoke();
        }

        internal void Flash(Color color)
        {
            if (!flashing)
            {
                flashRenderer.GetPropertyBlock(original);
                flashRenderer.GetPropertyBlock(flash);
            }

            flash.SetColor(BaseColor, color);
            flashRenderer.SetPropertyBlock(flash);

            flashing = true;
            flashUntil = Time.time + flashDuration;
        }

        private void Update()
        {
            if (flashing && Time.time >= flashUntil)
            {
                Restore();
            }
        }

        private void OnDisable() => ClearFlash();

        internal void ClearFlash()
        {
            if (flashing)
            {
                Restore();
            }
        }

        private void Restore()
        {
            flashRenderer.SetPropertyBlock(original);
            flashing = false;
        }
    }
}
