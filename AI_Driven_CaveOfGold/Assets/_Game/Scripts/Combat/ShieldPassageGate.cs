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
                gate.SetActive(closed);
            }
        }
    }
}
