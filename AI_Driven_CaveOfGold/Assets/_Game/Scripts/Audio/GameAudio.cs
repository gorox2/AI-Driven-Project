using System.Collections.Generic;
using System.Linq;
using CaveOfGold.Combat;
using CaveOfGold.Hook;
using CaveOfGold.Menu;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace CaveOfGold
{
    // Scene-local playback. Existing gameplay components remain authoritative.
    public sealed class GameAudio : MonoBehaviour
    {
        private static GameAudio current;
        private readonly Dictionary<string, AudioClip> clips = new();
        private readonly List<AudioSource> effects = new();
        private readonly Dictionary<FirearmSoldier, AudioSource> warnings = new();
        private readonly Dictionary<AudioSource, float> gains = new();
        private readonly HashSet<FirearmSoldier> preparing = new();
        private readonly List<ShieldSoldier> shields = new();
        private AudioMixer mixer;
        private AudioSource[] music, ambience;
        private AudioSource ui, notice, heart, rope, motor, outcome;
        private TokenHealth player;
        private HookSwing hook;
        private PlayerWeapons weapons;
        private MinigunBoss boss;
        private MinigunBoss.Phase phase;
        private string track, region;
        private float nextHover, combatUntil, duckUntil;
        private bool paused, ended, aiming;
        private int nextVoice;
        private int previousHealth;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= Loaded;
            SceneManager.sceneLoaded += Loaded;
            Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void Loaded(Scene scene, LoadSceneMode mode)
        {
            if (current || mode != LoadSceneMode.Single || (scene.name != "Kroskow" && scene.name != "MainMenu")) return;
            current = new GameObject("Game Audio").AddComponent<GameAudio>();
            current.Initialize();
        }

        private AudioSource Source(string group)
        {
            var channel = new GameObject(group);
            channel.transform.SetParent(transform, false);
            var source = channel.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = mixer.FindMatchingGroups(group).Single();
            source.spatialBlend = 0;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 12;
            source.maxDistance = 32;
            source.dopplerLevel = 0;
            return source;
        }

        private void Initialize()
        {
            mixer = Resources.Load<AudioMixer>("Audio/Kroskow");
            foreach (var clip in Resources.LoadAll<AudioClip>("Audio")) clips.Add(clip.name, clip);
            music = new[] { Source("Music"), Source("Music") };
            ambience = new[] { Source("Ambience"), Source("Ambience") };
            ui = Source("UI");
            notice = Source("Gameplay");
            heart = Source("Gameplay");
            rope = Source("Gameplay");
            motor = Source("Gameplay");
            outcome = Source("Music");
            for (int i = 0; i < 10; i++) effects.Add(Source("Gameplay"));
            player = FindFirstObjectByType<TokenHealth>();
            if (player) BindGameplay();
            MenuSettings.AudioChanged += ApplyVolumes;
            GameMenu.VictoryStarted += Victory;
            ApplyVolumes();
            UpdateBeds(1);
        }

        private void OnDestroy()
        {
            if (current == this) current = null;
            MenuSettings.AudioChanged -= ApplyVolumes;
            GameMenu.VictoryStarted -= Victory;
        }

        private void BindGameplay()
        {
            hook = player.GetComponent<HookSwing>();
            weapons = player.GetComponent<PlayerWeapons>();
            previousHealth = player.CurrentHealth;
            player.HealthChanged += HealthChanged;
            player.HealthReset += ResetAudio;
            player.CheckpointActivated += () => Notify("Checkpoint");
            weapons.SwitchStarted += () => Play("Switch", .45f);
            weapons.WeaponReady += () => Play("Drop", .32f);
            weapons.ShotFired += () => Play(weapons.SmgSelected ? "SMG_Fire" : "Revolver_Fire", .69f);
            foreach (var pickup in FindObjectsByType<HookPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                pickup.Collected += () => Notify(pickup.IsPullUpgrade ? "PullUnlock" : "HookPickup");
            foreach (var pickup in FindObjectsByType<SmgPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                pickup.Collected += () => Notify("SmgPickup");
            foreach (var tutorial in FindObjectsByType<EnemyPullTutorial>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                tutorial.Unlocked += () => Notify("PullUnlock");
            foreach (var target in FindObjectsByType<HookPullTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                target.YankStarted += () => Play("Hook_Pull", .48f, target.transform.position);

            foreach (var rifle in FindObjectsByType<FirearmSoldier>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var warning = Source("Gameplay");
                warnings.Add(rifle, warning);
                rifle.Interrupted += () => { warning.Stop(); preparing.Remove(rifle); };
                rifle.HealthReset += warning.Stop;
                rifle.Fired += () =>
                {
                    warning.Stop();
                    preparing.Remove(rifle);
                    Play("Rifle_Fire", .63f, rifle.transform.position);
                };
                rifle.HealthChanged += hp =>
                {
                    if (hp <= 0) warning.Stop();
                    SoldierHit(rifle, hp);
                };
            }
            shields.AddRange(FindObjectsByType<ShieldSoldier>(FindObjectsInactive.Include, FindObjectsSortMode.None));
            foreach (var shield in shields)
                shield.HealthChanged += hp => SoldierHit(shield, hp);

            boss = FindFirstObjectByType<MinigunBoss>(FindObjectsInactive.Include);
            if (!boss) return;
            boss.ArmorThresholdReached += () => Play("ArmorBreak", .65f, boss.transform.position);
            boss.HealthChanged += hp =>
            {
                if (hp == 0) motor.Stop();
                Play(hp == 0 ? "BossDeath" : "Impact_Metal", .58f, boss.transform.position);
                Play(hp == 0 ? "Voice_SoldierDeath" : "Voice_SoldierPain", .3f, boss.transform.position, .72f);
            };
            boss.HealthReset += motor.Stop;
            boss.Fired += () => Play("Minigun_Fire", .64f, boss.transform.position);
        }

        private void SoldierHit(Component soldier, int hp)
        {
            var position = soldier.transform.position;
            Play(hp == 0 ? "SoldierDeath" : "Impact_Soft", .42f, position);
            Play(hp == 0 ? "Voice_SoldierDeath" : "Voice_SoldierPain", .32f, position);
        }

        private void HealthChanged(int hp)
        {
            bool healing = hp > previousHealth;
            previousHealth = hp;
            if (healing)
            {
                Heartbeat(hp);
                return;
            }
            if (hp <= 0)
            {
                End("Defeat");
                StartClip(notice, "PlayerDeath", .49f);
                return;
            }
            Play("Hit", .5f);
            Play("Voice_Pain", .43f);
            Heartbeat(hp);
        }

        private void Heartbeat(int hp)
        {
            if (hp > 25 || hp <= 0) heart.Stop();
            else if (!heart.isPlaying) StartClip(heart, "Heartbeat", .23f, true);
        }

        private void Victory() => End("Victory");

        private void End(string cue)
        {
            StopGameplay();
            ended = true;
            foreach (var source in music.Concat(ambience)) source.Stop();
            track = region = null;
            StartClip(outcome, cue, .72f);
        }

        private void StopGameplay()
        {
            foreach (var source in effects) source.Stop();
            foreach (var warning in warnings.Values) warning.Stop();
            preparing.Clear();
            motor.Stop();
            heart.Stop();
            rope.Stop();
            notice.Stop();
            combatUntil = duckUntil = 0;
            phase = MinigunBoss.Phase.Idle;
        }

        private void ResetAudio()
        {
            previousHealth = player.CurrentHealth;
            StopGameplay();
            outcome.Stop();
            ended = false;
            paused = false;
            aiming = false;
            Heartbeat(player.CurrentHealth);
            UpdateBeds(1);
            Notify("Retry");
        }

        private void StartClip(AudioSource source, string name, float volume, bool loop = false)
        {
            source.Stop();
            source.clip = clips["SFX_" + name];
            source.loop = loop;
            source.pitch = 1;
            gains[source] = volume;
            source.volume = volume * (source == outcome ? MenuSettings.Music : MenuSettings.Sfx);
            source.Play();
        }

        private void Notify(string cue)
        {
            if (!ended) StartClip(notice, cue, .6f);
        }

        internal static void Cue(string cue, float gain = .45f, Vector3? position = null)
        {
            if (current) current.Play(cue, gain, position);
        }

        internal static void Interface(string cue)
        {
            if (!current) return;
            bool hover = cue == "Hover" || cue == "Select";
            if (hover && Time.unscaledTime < current.nextHover) return;
            current.nextHover = Time.unscaledTime + .09f;
            current.StartClip(current.ui, "UI_" + cue, (hover ? .27f : .52f));
        }

        private void Play(string cue, float gain, Vector3? position = null, float pitch = 1)
        {
            if (ended || paused) return;
            var clip = clips["SFX_" + cue];
            bool shot = cue.EndsWith("_Fire");
            int limit = shot ? 2 : 1;
            AudioSource voice = null, oldest = null;
            int count = 0;
            foreach (var source in effects)
            {
                if (!source.isPlaying) voice ??= source;
                else if (source.clip == clip)
                {
                    count++;
                    if (!oldest || source.time > oldest.time) oldest = source;
                }
            }
            if (count >= limit) voice = oldest;
            if (!voice) voice = effects[nextVoice++ % effects.Count];
            StartClip(voice, cue, gain);
            voice.spatialBlend = position.HasValue ? .85f : 0;
            voice.panStereo = 0;
            voice.pitch = pitch * Random.Range(.96f, 1.04f);
            if (position.HasValue) Position(voice, position.Value);
            if (shot) duckUntil = Time.unscaledTime + .25f;
        }

        private static void Position(AudioSource source, Vector3 position)
        {
            // Project the emitter onto the listener plane for orthographic panning.
            var camera = Camera.main;
            if (camera) position.z = camera.transform.position.z + 4;
            source.transform.position = position;
        }

        private void ApplyVolumes()
        {
            foreach (var pair in gains)
                pair.Key.volume = pair.Value * (pair.Key == outcome ? MenuSettings.Music : MenuSettings.Sfx);
        }

        private void LateUpdate()
        {
            if (ended) return;
            if (paused != GameMenu.Paused)
            {
                paused = GameMenu.Paused;
                foreach (var source in effects.Concat(warnings.Values).Concat(ambience)
                             .Append(heart).Append(rope).Append(motor).Append(notice))
                {
                    if (paused) source.Pause();
                    else source.UnPause();
                }
            }
            if (player && !paused) UpdateAction();
            UpdateBeds(Time.unscaledDeltaTime);
        }

        private void UpdateAction()
        {
            if (weapons.IsAiming && !aiming) Play("Aim", .31f);
            aiming = weapons.IsAiming;
            string movement = hook.AttachedAnchor ? (hook.Climbing ? "Hook_Climb" : "Hook_Swing") : null;
            if (movement == null && rope.isPlaying) rope.Stop();
            else if (movement != null && (!rope.isPlaying || rope.clip.name != "SFX_" + movement))
                StartClip(rope, movement, .34f, true);

            foreach (var pair in warnings)
            {
                var rifle = pair.Key;
                var source = pair.Value;
                if (!rifle || !rifle.isActiveAndEnabled || !rifle.IsPreparing)
                {
                    preparing.Remove(rifle);
                    if (source.isPlaying) source.Stop();
                    continue;
                }
                combatUntil = Time.time + 3;
                if (!preparing.Add(rifle)) continue;
                StartClip(source, "RifleRaise", .65f);
                source.spatialBlend = .85f;
                Position(source, rifle.transform.position);
            }
            foreach (var shield in shields)
                if (shield && !shield.IsDefeated && Mathf.Abs(shield.transform.position.x - player.transform.position.x) < 8)
                    combatUntil = Time.time + 3;
            if (!boss || boss.AttackPhase == phase) return;
            phase = boss.AttackPhase;
            motor.Stop();
            if (phase == MinigunBoss.Phase.SpinUp || phase == MinigunBoss.Phase.Recovery)
            {
                StartClip(motor, phase == MinigunBoss.Phase.SpinUp ? "SpinUp" : "SpinDown", .54f);
                motor.spatialBlend = .85f;
                Position(motor, boss.transform.position);
            }
        }

        private void UpdateBeds(float delta)
        {
            string next = !player ? "Menu" : boss && boss.EncounterActive ? "Warden" :
                Time.time < combatUntil ? "Combat" : "Kroskow";
            float level = MenuSettings.Music * .29f * (paused ? .3f : 1);
            if (Time.unscaledTime < duckUntil && !paused) level *= .75f;
            Fade(music, ref track, "MUS_" + next, level, delta);
            if (paused) return;
            var point = player ? player.transform.position : Vector3.zero;
            bool inside = (point.x >= 540 && point.x <= 566 && point.y < 16.5f)
                || (point.x >= 1256.7f && point.x < 1285.5f && point.y < 4.2f)
                || (point.x >= 1285.5f && point.x < 1860.4f)
                || (point.x >= 2065.35f && point.x <= 2077.15f && point.y < 3.1f);
            bool exposed = (point.x >= 2079 && point.x < 2745) || point.x >= 2860;
            string area = inside ? "Tunnel" : exposed ? "Bridge" : "Kroskow";
            float wind = !player ? .38f : inside ? .13f : point.y > 3 || area == "Bridge" ? .31f : .2f;
            Fade(ambience, ref region, "AMB_" + area, wind * MenuSettings.Sfx, delta);
        }

        private void Fade(AudioSource[] pair, ref string active, string name, float level, float delta)
        {
            var clip = clips[name];
            if (name != active)
            {
                active = name;
                if (!pair.Any(s => s.isPlaying && s.clip == clip))
                {
                    var source = !pair[0].isPlaying || pair[0].volume < pair[1].volume ? pair[0] : pair[1];
                    source.Stop();
                    source.clip = clip;
                    source.volume = 0;
                    source.loop = true;
                    source.Play();
                }
            }
            foreach (var source in pair)
            {
                float goal = source.clip == clip ? level : 0;
                source.volume = Mathf.MoveTowards(source.volume, goal, delta * .46f);
                if (goal == 0 && source.clip != clip && source.volume == 0 && source.isPlaying) source.Stop();
            }
        }
    }
}
