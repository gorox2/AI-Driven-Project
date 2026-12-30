using Unity.Cinemachine;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(Rigidbody), typeof(ShotTarget))]
    public sealed class TokenHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField, Min(1)] private int fallDamage = 15;
        [SerializeField, Min(0f)] private float retryDelay = 1f;
        [SerializeField, Min(0f)] private float respawnGrace = 1f;
        [SerializeField] private Behaviour[] gameplayControls;
        [SerializeField] private CinemachineCamera followCamera;

        private Rigidbody body;
        private ShotTarget shotTarget;
        private Vector3 initialSpawn;
        private RetryZone checkpoint;
        private int health;
        private float retryAt;
        private float protectedUntil;
        private float flashUntil;
        private bool[] enabledBeforeDeath;

        public int CurrentHealth => health;
        internal RetryZone ActiveCheckpoint => checkpoint;
        public int MaxHealth => maxHealth;
        public event System.Action<int> HealthChanged;
        public event System.Action HealthReset;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            shotTarget = GetComponent<ShotTarget>();
            initialSpawn = body.position;
            health = maxHealth;
            enabledBeforeDeath = new bool[gameplayControls.Length];
        }

        internal void ReceiveWeaponShot(int damage) => TakeDamage(damage);

        internal void EnterZone(RetryZone zone)
        {
            if (health == 0)
            {
                return;
            }

            if (zone.IsCheckpoint)
            {
                checkpoint = zone;
                return;
            }

            TakeDamage(fallDamage);
            if (health > 0)
            {
                Relocate(zone.Destination);
            }
        }

        private void TakeDamage(int damage)
        {
            if (health == 0 || Time.time < protectedUntil)
            {
                return;
            }

            health = Mathf.Max(0, health - damage);
            HealthChanged?.Invoke(health);
            shotTarget.ReceiveHit(damage);
            flashUntil = Time.time + 0.25f;
            if (health > 0)
            {
                return;
            }

            retryAt = Time.time + retryDelay;
            SuspendControls();
            StopMotion();
            body.isKinematic = true;
        }

        private void Update()
        {
            if (health > 0 || Time.time < retryAt)
            {
                return;
            }

            body.isKinematic = false;
            Respawn();
        }

#if UNITY_EDITOR
        public void StartAtCheckpoint(RetryZone zone)
        {
            if (health == 0 || (zone && !zone.IsCheckpoint)) return;
            SuspendControls();
            checkpoint = zone;
            Respawn();
        }
#endif

        private void Respawn()
        {
            Warp(checkpoint ? checkpoint.Destination : initialSpawn);
            health = maxHealth;
            protectedUntil = Time.time + respawnGrace;
            if (checkpoint)
            {
                checkpoint.ResetEncounter();
            }
            RestoreControls();
            HealthReset?.Invoke();
        }

        private void Relocate(Vector3 destination)
        {
            SuspendControls();
            Warp(destination);
            RestoreControls();
        }

        private void SuspendControls()
        {
            for (int i = 0; i < gameplayControls.Length; i++)
            {
                enabledBeforeDeath[i] = gameplayControls[i].enabled;
                gameplayControls[i].enabled = false;
            }
        }

        private void RestoreControls()
        {
            for (int i = 0; i < gameplayControls.Length; i++)
            {
                gameplayControls[i].enabled = enabledBeforeDeath[i];
            }
        }

        private void Warp(Vector3 destination)
        {
            Vector3 displacement = destination - body.position;
            StopMotion();
            body.position = destination;
            if (followCamera)
            {
                followCamera.OnTargetObjectWarped(transform, displacement);
            }
        }

        private void StopMotion()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(16f, 48f, 106f, 28f), $"Health {health}/{maxHealth}");
            if (health == 0)
            {
                GUI.Box(new Rect((Screen.width - 160f) / 2f, Screen.height / 2f, 160f, 28f), "Retrying…");
            }

            if (Event.current.type != EventType.Repaint || Time.time >= flashUntil)
            {
                return;
            }

            Color previous = GUI.color;
            GUI.color = new Color(0.95f, 0.06f, 0.04f, 0.65f * (flashUntil - Time.time) / 0.25f);
            Texture2D pixel = Texture2D.whiteTexture;
            float edge = Mathf.Min(Screen.width, Screen.height) * 0.025f;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, edge), pixel);
            GUI.DrawTexture(new Rect(0, Screen.height - edge, Screen.width, edge), pixel);
            GUI.DrawTexture(new Rect(0, edge, edge, Screen.height - edge * 2), pixel);
            GUI.DrawTexture(new Rect(Screen.width - edge, edge, edge, Screen.height - edge * 2), pixel);
            GUI.color = previous;
        }
    }
}
