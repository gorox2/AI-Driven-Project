using UnityEngine;

namespace CaveOfGold.Combat
{
    public sealed class ShieldPassageGate : MonoBehaviour
    {
        [SerializeField] private ShieldSoldier guard;
        [SerializeField] private GameObject gate;

        private void Update()
        {
            bool closed = !guard.IsDefeated;
            if (gate.activeSelf != closed)
            {
                if (!closed) GameAudio.Cue("Gate", .48f, gate.transform.position);
                gate.SetActive(closed);
            }
        }
    }
}
