using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class EscapeExit : MonoBehaviour
    {
        [SerializeField] private MinigunBoss boss;
        [SerializeField] private GameObject gate;
        private bool escaped;
        internal event System.Action Escaped;

        private void Update()
        {
            bool locked = !boss.IsDefeated;
            if (gate.activeSelf != locked)
            {
                if (!locked) GameAudio.Cue("Gate", .48f, gate.transform.position);
                gate.SetActive(locked);
            }
            if (locked)
            {
                escaped = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!escaped && boss.IsDefeated && other.attachedRigidbody &&
                other.attachedRigidbody.TryGetComponent<TokenHealth>(out var player) && player.CurrentHealth > 0)
            {
                escaped = true;
                Escaped?.Invoke();
            }
        }

        private void OnGUI()
        {
            if (escaped && Escaped == null)
            {
                GUI.Box(new Rect((Screen.width - 220f) / 2f, 16f, 220f, 36f), "Escaped Kroskow");
            }
        }
    }
}
