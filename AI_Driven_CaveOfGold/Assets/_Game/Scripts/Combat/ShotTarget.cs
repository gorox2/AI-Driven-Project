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
            if (flashRenderer && !flashRenderer.enabled && GetComponent<MinigunBoss>())
            {
                foreach (var renderer in GetComponentsInChildren<MeshRenderer>(true))
                    if (renderer.name == "SM_Warden_Underplate") flashRenderer = renderer;
            }
            original = new MaterialPropertyBlock();
            flash = new MaterialPropertyBlock();
        }

        internal event System.Action<int> Hit;

        internal void ReceiveHit(int damage)
        {
            Flash(flashColor);
            Hit?.Invoke(damage);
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
