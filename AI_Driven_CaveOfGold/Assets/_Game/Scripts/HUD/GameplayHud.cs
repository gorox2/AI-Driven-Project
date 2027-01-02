using System.Collections.Generic;
using CaveOfGold.Combat;
using CaveOfGold.Hook;
using CaveOfGold.Movement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CaveOfGold.HUD
{
    [RequireComponent(typeof(Canvas))]
    public sealed class GameplayHud : MonoBehaviour
    {
        [SerializeField] private HealthBar playerBar;
        [SerializeField] private HealthBar bossBar;
        [SerializeField] private HealthBar enemyTemplate;
        [SerializeField] private RawImage vignette;
        [SerializeField] private RawImage weapon;
        [SerializeField] private RawImage aim;
        [SerializeField] private RawImage target;
        [SerializeField] private Texture revolver, smg, grapple, pull, checkpoint;
        [SerializeField] private CanvasGroup notice;
        [SerializeField] private RawImage noticeIcon;
        [SerializeField] private TMP_Text noticeName;
        [SerializeField] private RectTransform prompt;
        [SerializeField] private TMP_Text key, instruction;
        [SerializeField] private RawImage mouse, keycap;
        [SerializeField, Range(0f, 1f)] private float switchingOpacity = .4f;
        [SerializeField, Min(.5f)] private float noticeDuration = 2f;

        private readonly List<(Collider body, HealthBar bar)> enemies = new();
        private RectTransform canvas;
        private RectTransform bossPanel;
        private bool encounter;
        private Canvas scaler;
        private Camera view;
        private TokenHealth player;
        private PlayerMovement movement;
        private PlayerWeapons weapons;
        private HookSwing hook;
        private MinigunBoss boss;
        private HookPickup launcher;
        private SmgPickup reward;
        private EnemyPullTutorial unlock;
        private DeadEndHookReminder reminder;
        private EncounterGate[] gates;
        private float noticeEnd;
        private bool aimed, fired, switched;
        private string lastInput;

        private void Start()
        {
            canvas = (RectTransform)transform;
            scaler = GetComponent<Canvas>();
            view = Camera.main;
            player = FindFirstObjectByType<TokenHealth>();
            weapons = player.GetComponent<PlayerWeapons>();
            movement = player.GetComponent<PlayerMovement>();
            hook = player.GetComponent<HookSwing>();
            boss = FindFirstObjectByType<MinigunBoss>();
            launcher = FindFirstObjectByType<HookPickup>(FindObjectsInactive.Include);
            reward = FindFirstObjectByType<SmgPickup>(FindObjectsInactive.Include);
            unlock = FindFirstObjectByType<EnemyPullTutorial>();
            reminder = FindFirstObjectByType<DeadEndHookReminder>();
            gates = FindObjectsByType<EncounterGate>(FindObjectsSortMode.None);
            playerBar.Bind(player);
            bossBar.Bind(boss);
            bossPanel = (RectTransform)bossBar.transform.parent;
            boss.HealthReset += ResetEncounter;
            foreach (var soldier in FindObjectsByType<FirearmSoldier>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                AddEnemy(soldier, soldier);
            foreach (var soldier in FindObjectsByType<ShieldSoldier>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                AddEnemy(soldier, soldier);

            launcher.Collected += LauncherCollected;
            reward.Collected += SmgCollected;
            unlock.Unlocked += PullUnlocked;
            player.CheckpointActivated += CheckpointActivated;
            player.HealthReset += ClearNotice;
            weapons.ShotFired += Fired;
            weapons.SwitchStarted += Switched;
        }

        private void AddEnemy(Component soldier, IHealthSource health)
        {
            var bar = Instantiate(enemyTemplate, canvas);
            bar.Bind(health);
            enemies.Add((soldier.GetComponentInChildren<Collider>(true), bar));
        }

        private void OnDestroy()
        {
            if (boss) boss.HealthReset -= ResetEncounter;
            if (launcher) launcher.Collected -= LauncherCollected;
            if (reward) reward.Collected -= SmgCollected;
            if (unlock) unlock.Unlocked -= PullUnlocked;
            if (player)
            {
                player.CheckpointActivated -= CheckpointActivated;
                player.HealthReset -= ClearNotice;
            }
            if (weapons)
            {
                weapons.ShotFired -= Fired;
                weapons.SwitchStarted -= Switched;
            }
        }

        private void ResetEncounter() => encounter = false;
        private void Fired() => fired = true;
        private void Switched() => switched = true;
        private void LauncherCollected() => Notify(grapple, "Grappling launcher");
        private void SmgCollected() => Notify(smg, "SMG");
        private void PullUnlocked() => Notify(pull, "Enemy pull");
        private void CheckpointActivated() => Notify(checkpoint, "Checkpoint");
        private void ClearNotice() => noticeEnd = 0f;

        private void Notify(Texture icon, string name)
        {
            noticeIcon.texture = icon;
            noticeName.text = name;
            noticeEnd = Time.time + noticeDuration;
        }

        private void LateUpdate()
        {
            bool alive = player.CurrentHealth > 0;
            if (boss.IsDefeated || !alive) encounter = false;
            else if (boss.EncounterActive || boss.CurrentHealth < boss.MaxHealth) encounter = true;
            bossPanel.gameObject.SetActive(encounter);
            weapon.texture = weapons.SmgSelected ? smg : revolver;
            vignette.enabled = alive && player.CurrentHealth <= 25;
            if (vignette.enabled)
                vignette.color = new Color(1, 1, 1, .55f + .15f * Mathf.Sin(Time.time * 4f));

            float remaining = noticeEnd - Time.time;
            notice.alpha = alive ? Mathf.Clamp01(Mathf.Min(remaining, noticeDuration - remaining) / .18f) : 0f;
            aim.enabled = alive && weapons.HasAimIntent;
            if (aim.enabled)
            {
                aimed = true;
                aim.rectTransform.anchoredPosition = weapons.CrosshairPosition / scaler.scaleFactor;
                aim.color = new Color(1, 1, 1, weapons.IsSwitching ? switchingOpacity : 1f);
            }
            var enemy = hook.AimEnemy;
            target.enabled = alive && enemy && enemy.CanAttach;
            if (target.enabled)
            {
                target.texture = grapple;
                target.rectTransform.anchoredPosition = Project(enemy.Point + Vector3.up * .65f);
            }
            foreach (var (body, bar) in enemies)
            {
                bool show = alive && body && body.enabled && bar.RecentlyHit;
                bar.gameObject.SetActive(show);
                if (show)
                {
                    var bounds = body.bounds;
                    var aboveHead = bounds.center + Vector3.up * (bounds.extents.y + .6f);
                    ((RectTransform)bar.transform).anchoredPosition = Project(aboveHead);
                }
            }
            prompt.gameObject.SetActive(alive && !encounter && Teach());
        }

        private Vector2 Project(Vector3 point) => (Vector2)view.WorldToViewportPoint(point) * canvas.rect.size;

        private bool Teach()
        {
            if (launcher.CanInteract) return Show("E", "Pick up grappling launcher");
            if (reward.CanInteract) return Show("E", "Pick up SMG");
            foreach (var gate in gates)
            {
                var guard = gate.RemainingGuard;
                if (!guard || Mathf.Abs(gate.transform.position.x - player.transform.position.x) > 8f)
                    continue;
                if (guard.position.y > gate.transform.position.y + 2f)
                    return Show("", "Clear the balcony guard to the left");
                return Show("", "Defeat the guard by the shutter");
            }
            if (reminder.Showing && !hook.HasHook) return Show("", "Return to the car for your launcher");
            if (hook.HasEnemyPull && !hook.HasPulledEnemy && !weapons.HasSmg) return Show("R", "Pull the shield soldier");
            if (weapons.HasSmg && !switched) return Show("2", "Equip SMG");
            if (hook.AttachedAnchor && !hook.HasClimbed) return Show("W / S", "Climb or descend the rope");
            if (hook.HasHook && !hook.HasSwung) return Show("R", "Jump, then hold on a gold anchor");
            if (!movement.HasMoved) return Show("A / D", "Move");
            if (!movement.HasJumped) return Show("Space", "Jump");
            if (!aimed || (!fired && !weapons.HasAimIntent)) return Show("Ctrl", "Hold to aim with the mouse");
            if (!fired) return Show("L", "Fire while aiming");
            return false;
        }

        private bool Show(string input, string text)
        {
            if (lastInput == input && instruction.text == text) return true;
            GameAudio.Interface("Tutorial");
            lastInput = input;
            bool click = input == "L" || input == "R";
            mouse.enabled = click;
            if (click) mouse.rectTransform.localScale = new Vector3(input == "L" ? 1 : -1, 1, 1);
            keycap.enabled = !click && input.Length > 0;
            keycap.rectTransform.sizeDelta = new Vector2(input.Length > 2 ? 76 : 50, 62);
            key.text = click ? "" : input;
            instruction.text = text;
            float width = Mathf.Ceil(instruction.preferredWidth);
            float shortcut = click ? 56f : input.Length == 0 ? 0f : 84f;
            prompt.sizeDelta = new Vector2(width + shortcut + 44f, 64f);
            instruction.rectTransform.anchoredPosition = Vector2.right * (shortcut * .5f);
            var offset = Vector2.left * ((width + 12f) * .5f);
            key.rectTransform.anchoredPosition = keycap.rectTransform.anchoredPosition = mouse.rectTransform.anchoredPosition = offset;
            return true;
        }
    }
}
