using Unity.Cinemachine;
using UnityEngine;

namespace CaveOfGold.Combat
{
    [RequireComponent(typeof(Rigidbody), typeof(ShotTarget))]
    public sealed class TokenHealth : MonoBehaviour, IHealthSource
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
        [SerializeField] private RetryZone openingEncounter;
        private readonly System.Collections.Generic.HashSet<RetryZone> visited = new();
        private int health;
        private float retryAt;
        private float protectedUntil;
        private bool[] enabledBeforeDeath;

        public int CurrentHealth => health;
        internal RetryZone ActiveCheckpoint => checkpoint;
        public int MaxHealth => maxHealth;
        public event System.Action<int> HealthChanged;
        public event System.Action HealthReset;
        internal event System.Action Defeated;
        internal bool RetryReady => health == 0 && Time.time >= retryAt;
        internal float DeathFade => Mathf.Clamp01(1f - (retryAt - Time.time) / retryDelay);
        internal event System.Action CheckpointActivated;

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
                if (!visited.Add(zone)) return;
                checkpoint = zone;
                RestoreHealth(maxHealth);
                CheckpointActivated?.Invoke();
                return;
            }

            TakeDamage(fallDamage);
            if (health > 0)
            {
                GameAudio.Cue("Fall");
                Relocate(zone.Destination);
            }
        }

        internal bool RestoreHealth(int amount)
        {
            if (health <= 0 || health >= maxHealth || amount <= 0) return false;
            health = Mathf.Min(maxHealth, health + amount);
            HealthChanged?.Invoke(health);
            return true;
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
            if (health > 0)
            {
                return;
            }

            retryAt = Time.time + retryDelay;
            SuspendControls();
            StopMotion();
            body.isKinematic = true;
            Defeated?.Invoke();
        }

        private void Update()
        {
            if (Defeated == null) Retry();
        }

        internal void Retry()
        {
            if (!RetryReady) return;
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
            else if (openingEncounter) openingEncounter.ResetEncounter();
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
            if (health == 0 && Defeated == null)
            {
                GUI.Box(new Rect((Screen.width - 160f) / 2f, Screen.height / 2f, 160f, 28f), "Retrying…");
            }
        }
    }
}
