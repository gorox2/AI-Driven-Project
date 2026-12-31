using System;
using CaveOfGold.Combat;
using CaveOfGold.HUD;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CaveOfGold.Menu
{
    [DefaultExecutionOrder(-1000)]
    public sealed class GameMenu : MenuView
    {
        [SerializeField] private MainMenu title;
        [SerializeField] private TokenHealth player;
        [SerializeField] private EscapeExit exit;
        [SerializeField] private GameplayHud hud;
        [SerializeField] private Texture[] skyline;
        [SerializeField] private Canvas backdrop;
        [SerializeField] private Transform portrait;
        [SerializeField] private TextAsset credits, fontNotice;

        private enum ScreenId { Playing, Title, Pause, Return, Audio, Display, Confirm, Credits, Dying, Defeat, Victory, Loading }
        private ScreenId state;
        private RectTransform panel;
        private Image shade;
        private float previousScale, deadline, victoryStart;
        private bool frozen;
        private int resumeFrame;
        private bool blockFireUntilRelease, blockHookUntilRelease;
        private static GameMenu session;
        private MenuSettings.Display previous, pending;
        private TextMeshProUGUI countdown;
        private ScrollRect scroll;
        private Button[] buttons;
        private EventSystem events;
        public static bool InputBlocked => session && (session.state != ScreenId.Playing ||
            Time.frameCount == session.resumeFrame);
        internal static bool FireBlocked => session && session.blockFireUntilRelease;
        internal static bool HookPressBlocked => session && session.blockHookUntilRelease;
        public static bool Paused => session && session.frozen;
        public static event Action DefeatStarted, VictoryStarted;

        private void Start()
        {
            ConfigureCanvas();
            events = FindFirstObjectByType<EventSystem>();
            shade = Box(transform, "Shade", Navy, 0, 0, 0, 0);
            Stretch(shade.rectTransform);
            if (title)
            {
                Skyline(backdrop.transform);
                var animator = portrait.GetComponent<Animator>();
                animator.Play("Idle", 0, .25f);
                animator.speed = 0;
                Show(ScreenId.Title);
                return;
            }

            session = this;
            player.Defeated += StartDefeat;
            exit.Escaped += StartVictory;
            Show(ScreenId.Playing);
        }

        private void OnDestroy()
        {
            if (state == ScreenId.Confirm) previous.Apply();
            if (player) player.Defeated -= StartDefeat;
            if (exit) exit.Escaped -= StartVictory;
            if (session == this) session = null;
            Unfreeze();
        }

        private void Freeze()
        {
            if (frozen) return;
            previousScale = Time.timeScale;
            Time.timeScale = 0;
            frozen = true;
        }

        private void Unfreeze()
        {
            if (!frozen) return;
            Time.timeScale = previousScale;
            frozen = false;
            resumeFrame = Time.frameCount;
            // Consume menu clicks without interrupting an existing hold-to-swing attachment.
            blockFireUntilRelease = Mouse.current?.leftButton.isPressed == true;
            blockHookUntilRelease = Mouse.current?.rightButton.isPressed == true;
        }

        private void StartDefeat()
        {
            Show(ScreenId.Dying);
            DefeatStarted?.Invoke();
        }

        private void StartVictory()
        {
            if (state != ScreenId.Playing) return;
            victoryStart = Time.unscaledTime;
            Show(ScreenId.Victory);
            VictoryStarted?.Invoke();
        }

        private void Update()
        {
            if (portrait)
                portrait.localPosition = new Vector3(backdrop.worldCamera.aspect * .49f, -.65f, 0);
            if (Mouse.current?.leftButton.isPressed != true) blockFireUntilRelease = false;
            if (Mouse.current?.rightButton.isPressed != true) blockHookUntilRelease = false;
            if (state == ScreenId.Dying)
            {
                shade.color = new Color(0, 0, 0, player.DeathFade);
                if (player.RetryReady) Show(ScreenId.Defeat);
                return;
            }
            if (state == ScreenId.Victory)
            {
                var group = panel.GetComponent<CanvasGroup>();
                group.alpha = Mathf.Clamp01(Time.unscaledTime - victoryStart);
                group.interactable = group.alpha >= 1;
            }
            if (state == ScreenId.Confirm)
            {
                var remaining = deadline - Time.realtimeSinceStartup;
                if (remaining <= 0) Revert();
                else countdown.text = $"Reverting in {Mathf.CeilToInt(remaining)} seconds";
            }
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                switch (state)
                {
                    case ScreenId.Playing: Show(ScreenId.Pause); break;
                    case ScreenId.Pause:
                    case ScreenId.Return: Show(ScreenId.Playing); break;
                    case ScreenId.Audio:
                    case ScreenId.Display:
                    case ScreenId.Credits: Back(); break;
                    case ScreenId.Confirm: Revert(); break;
                }
            }
            if (state == ScreenId.Credits && Keyboard.current != null)
            {
                float direction = Keyboard.current.upArrowKey.ReadValue() - Keyboard.current.downArrowKey.ReadValue();
                if (direction != 0) scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + direction * Time.unscaledDeltaTime);
            }
            if (buttons == null) return;
            foreach (var button in buttons) Highlight(button);
        }

        private void Back() => Show(title ? ScreenId.Title : ScreenId.Pause);

        private void Show(ScreenId next)
        {
            if (next == ScreenId.Pause && state == ScreenId.Playing) GameAudio.Interface("Pause");
            else if (next == ScreenId.Playing && frozen && state != ScreenId.Defeat) GameAudio.Interface("Resume");
            else if ((next == ScreenId.Title || next == ScreenId.Pause) && state != ScreenId.Playing)
                GameAudio.Interface("Cancel");
            state = next;
            if (panel)
            {
                panel.gameObject.SetActive(false);
                Destroy(panel.gameObject);
            }
            buttons = null;
            bool playing = next == ScreenId.Playing;
            bool interactive = !playing && next != ScreenId.Dying && next != ScreenId.Loading;
            events.gameObject.SetActive(interactive);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = interactive || playing;
            if (hud) hud.GetComponent<Canvas>().enabled = playing;
            if (playing || next == ScreenId.Loading) Unfreeze();
            else if (player && next != ScreenId.Dying) Freeze();
            shade.enabled = !playing && next != ScreenId.Title;
            shade.color = next == ScreenId.Defeat || next == ScreenId.Loading || next == ScreenId.Victory
                ? Color.black : Navy;
            if (!interactive) return;

            panel = Rect(transform, next.ToString(), 0, 0, 1920, 1080);
            switch (next)
            {
                case ScreenId.Title: Title(); break;
                case ScreenId.Pause:
                    Heading("Paused");
                    ActionButton(panel, "Resume", 0, 70, () => Show(ScreenId.Playing));
                    ActionButton(panel, "Settings", 0, -14, () => Show(ScreenId.Audio));
                    ActionButton(panel, "Main Menu", 0, -98, () => Show(ScreenId.Return));
                    break;
                case ScreenId.Return:
                    Heading("Return to Main Menu?");
                    Label(panel, "Current progress will be lost.", 0, 78, 800, 32, regular: true);
                    ActionButton(panel, "Continue Playing", 0, -28, () => Show(ScreenId.Playing));
                    ActionButton(panel, "Main Menu", 0, -112, ReturnToTitle);
                    break;
                case ScreenId.Audio:
                case ScreenId.Display: Settings(); break;
                case ScreenId.Confirm:
                    Heading("Keep display changes?");
                    countdown = Label(panel, "Reverting in 15 seconds", 0, 78, 800, 32);
                    ActionButton(panel, "Keep", 0, -28, Keep);
                    ActionButton(panel, "Revert", 0, -112, Revert);
                    break;
                case ScreenId.Credits: Credits(); break;
                case ScreenId.Defeat:
                    Heading("Defeat");
                    ActionButton(panel, "Retry", 0, 50, Retry);
                    ActionButton(panel, "Main Menu", 0, -34, ReturnToTitle);
                    break;
                case ScreenId.Victory:
                    Stretch(panel);
                    var group = panel.gameObject.AddComponent<CanvasGroup>();
                    group.alpha = 0;
                    group.interactable = false;
                    Skyline(panel);
                    Heading("Escape from Kroskow");
                    Label(panel, "Mission Complete", 0, 65, 860, 44).color = Brass;
                    ActionButton(panel, "Return to Main Menu", 0, -86, ReturnToTitle, 580);
                    break;
            }
            buttons = panel.GetComponentsInChildren<Button>();
            Select(state == ScreenId.Display ? buttons[1] : buttons[0]);
        }

        private void Retry()
        {
            if (state != ScreenId.Defeat) return;
            player.Retry();
            Show(ScreenId.Playing);
        }

        private void ReturnToTitle()
        {
            if (state == ScreenId.Loading) return;
            Show(ScreenId.Loading);
            SceneManager.LoadSceneAsync("Assets/Scenes/MainMenu.unity");
        }

        private void Heading(string text)
        {
            Label(panel, text, 0, 230, 1440, 76);
            Box(panel, "Rule", Brass, 0, 156, 240, 3);
        }

        private void Skyline(Transform parent)
        {
            foreach (var layer in skyline)
            {
                var image = Rect(parent, layer.name, 0, 0, 2520, 1512).gameObject.AddComponent<RawImage>();
                var fit = image.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = 5f / 3f;
                image.texture = layer;
                image.raycastTarget = false;
            }
            Stretch(Box(parent, "Dusk", new Color32(13, 25, 39, 185), 0, 0, 0, 0).rectTransform);
        }

        private void Title()
        {
            Label(panel, "CAVE OF", -480, 275, 690, 60, TextAlignmentOptions.Left);
            Label(panel, "GOLD", -480, 164, 690, 148, TextAlignmentOptions.Left).color = Brass;
            Box(panel, "Rule", Brass, -632, 62, 380, 3);
            ActionButton(panel, "Play", -625, -28, () => { Show(ScreenId.Loading); title.Play(); }, 470, true);
            ActionButton(panel, "Settings", -625, -108, () => Show(ScreenId.Audio), 470, true);
            ActionButton(panel, "Credits", -625, -188, () => Show(ScreenId.Credits), 470, true);
            ActionButton(panel, "Quit", -625, -268, Application.Quit, 470, true);
        }

        private void Settings()
        {
            Label(panel, "Settings", 0, 350, 1000, 76);
            ActionButton(panel, "Audio", -175, 236, () => Show(ScreenId.Audio), 300);
            ActionButton(panel, "Display", 175, 236, () => Show(ScreenId.Display), 300);
            Box(panel, "Tab", Brass, state == ScreenId.Audio ? -175 : 175, 192, 140, 3);
            if (state == ScreenId.Audio)
            {
                Volume("Master", 90, MenuSettings.Master);
                Volume("Music", -12, MenuSettings.Music);
                Volume("SFX", -114, MenuSettings.Sfx);
            }
            else DisplaySettings();
            ActionButton(panel, "Back", 0, -346, Back);
        }

        private void Volume(string channel, float y, float value)
        {
            Label(panel, channel, -325, y, 210, 36, TextAlignmentOptions.Left);
            var percent = Label(panel, $"{value:P0}", 360, y, 160, 32);
            var track = Box(panel, channel, new Color32(98, 113, 127, 255), 20, y, 440, 10);
            var slider = track.gameObject.AddComponent<Slider>();
            var handle = Box(track.transform, "Handle", Brass, 0, 0, 22, 44);
            handle.raycastTarget = true;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.value = value;
            slider.onValueChanged.AddListener(v =>
            {
                percent.text = $"{v:P0}";
                MenuSettings.SetVolume(channel, v);
                GameAudio.Interface("Select");
            });
        }

        private void DisplaySettings()
        {
            var sizes = MenuSettings.Sizes();
            var current = MenuSettings.Current;
            int index = Array.IndexOf(sizes, new Vector2Int(current.Width, current.Height));
            bool fullscreen = current.Mode != FullScreenMode.Windowed;
            Label(panel, "Resolution", -333, 80, 250, 36, TextAlignmentOptions.Left);
            var size = Label(panel, $"{current.Width} x {current.Height}", 116, 80, 350, 36);
            void Move(int step)
            {
                index = (index + step + sizes.Length) % sizes.Length;
                size.text = $"{sizes[index].x} x {sizes[index].y}";
            }
            ActionButton(panel, "<", -124, 80, () => Move(-1), 110);
            ActionButton(panel, ">", 356, 80, () => Move(1), 110);
            Label(panel, "Display mode", -333, -36, 270, 36, TextAlignmentOptions.Left);
            var mode = ActionButton(panel, fullscreen ? "Fullscreen" : "Windowed", 116, -36, () => {}, 410);
            mode.onClick.AddListener(() =>
            {
                fullscreen = !fullscreen;
                mode.GetComponentInChildren<TextMeshProUGUI>().text = fullscreen ? "Fullscreen" : "Windowed";
            });
            ActionButton(panel, "Apply", 0, -200, () =>
            {
                previous = MenuSettings.Current;
                pending = new MenuSettings.Display(sizes[index].x, sizes[index].y,
                    fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
                pending.Apply();
                deadline = Time.realtimeSinceStartup + 15;
                Show(ScreenId.Confirm);
            });
        }

        private void Revert()
        {
            GameAudio.Interface("Cancel");
            previous.Apply();
            Show(ScreenId.Display);
        }

        private void Keep()
        {
            pending.Save();
            Show(ScreenId.Display);
        }

        private void Credits()
        {
            Label(panel, "Credits", 0, 384, 900, 76);
            var viewport = Rect(panel, "Credits viewport", 0, 0, 1400, 610);
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<Image>().color = Color.clear;
            scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 42;
            scroll.viewport = viewport;
            var text = Label(viewport, credits.text + "\n\n" + fontNotice.text, 0, 0, 1340, 30,
                TextAlignmentOptions.TopLeft, true);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(.5f, 1);
            text.rectTransform.pivot = new Vector2(.5f, 1);
            text.rectTransform.anchoredPosition = Vector2.zero;
            text.rectTransform.sizeDelta = new Vector2(1340, text.GetPreferredValues(text.text, 1340, 0).y);
            scroll.content = text.rectTransform;
            ActionButton(panel, "Back", 0, -387, Back);
        }
    }
}
