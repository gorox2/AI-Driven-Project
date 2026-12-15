using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveOfGold.Hook
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class EnemyPullTutorial : MonoBehaviour
    {
        [SerializeField] private HookSwing playerHook;
        [SerializeField] private Camera focusCamera;
        [SerializeField] private Behaviour[] movementAndWeapons;
        [SerializeField, Min(0.1f)] private float slowdownDuration = 0.45f;
        [SerializeField, Min(0.1f)] private float panDuration = 2.25f;
        [SerializeField, Min(0.1f)] private float holdDuration = 4f;
        [SerializeField, Min(0.1f)] private float returnFadeDuration = 0.55f;
        [SerializeField, Min(0.1f)] private float vignetteFadeDuration = 0.45f;

        private enum Phase { Waiting, Braking, Pan, Hold, Crossfade, Tutorial, VignetteFade }

        private Phase phase;
        private float phaseStarted;
        private Rigidbody tokenBody;
        private RigidbodyConstraints previousConstraints;
        private float initialHorizontalSpeed;
        private bool[] previousControlStates;

        private Vector3 playerViewPosition;
        private Quaternion playerViewRotation;
        private float playerViewSize;
        private Vector3 guardViewPosition;
        private Quaternion guardViewRotation;
        private float guardViewSize;
        private RenderTexture guardView;
        private Texture2D vignette;
        private bool continuePressed;

        private float Elapsed => Time.unscaledTime - phaseStarted;
        private static Rect ContinueButton =>
            new Rect((Screen.width - 126f) / 2f, (Screen.height - 144f) / 2f + 106f, 126f, 26f);

        private void Awake()
        {
            guardViewPosition = focusCamera.transform.position;
            guardViewRotation = focusCamera.transform.rotation;
            guardViewSize = focusCamera.orthographicSize;
            previousControlStates = new bool[movementAndWeapons.Length];
        }

        private void OnTriggerEnter(Collider other)
        {
            if (phase != Phase.Waiting || playerHook.HasEnemyPull || !playerHook.HasHook ||
                !playerHook.isActiveAndEnabled || !other.attachedRigidbody ||
                other.attachedRigidbody.gameObject != playerHook.gameObject)
            {
                return;
            }

            tokenBody = other.attachedRigidbody;
            previousConstraints = tokenBody.constraints;
            initialHorizontalSpeed = tokenBody.linearVelocity.x;
            for (int i = 0; i < movementAndWeapons.Length; i++)
            {
                previousControlStates[i] = movementAndWeapons[i].enabled;
                movementAndWeapons[i].enabled = false;
            }
            playerHook.enabled = false;
            Enter(Phase.Braking);
        }

        private void FixedUpdate()
        {
            if (phase == Phase.Braking)
            {
                var remainingVelocity = tokenBody.linearVelocity;
                remainingVelocity.x = Mathf.SmoothStep(initialHorizontalSpeed, 0f, Elapsed / slowdownDuration);
                tokenBody.linearVelocity = remainingVelocity;
            }
        }

        private void Update()
        {
            switch (phase)
            {
                case Phase.Braking when Elapsed >= slowdownDuration:
                    BeginPan();
                    break;
                case Phase.Pan:
                    SetFocus(Mathf.SmoothStep(0f, 1f, Elapsed / panDuration));
                    if (Elapsed >= panDuration)
                    {
                        Enter(Phase.Hold);
                    }
                    break;
                case Phase.Hold when Elapsed >= holdDuration:
                    BeginCrossfade();
                    break;
                case Phase.Crossfade when Elapsed >= returnFadeDuration:
                    focusCamera.gameObject.SetActive(false);
                    ReleaseGuardView();
                    playerHook.UnlockEnemyPull();
                    continuePressed = false;
                    Enter(Phase.Tutorial);
                    break;
                case Phase.Tutorial:
                    ReadTutorialConfirmation();
                    break;
                case Phase.VignetteFade when Elapsed >= vignetteFadeDuration:
                    EndPresentation();
                    break;
            }
        }

        private void ReadTutorialConfirmation()
        {
            if (Keyboard.current?.eKey.wasPressedThisFrame == true)
            {
                Enter(Phase.VignetteFade);
                return;
            }
            if (Mouse.current is not { } mouse)
            {
                return;
            }

            Vector2 point = mouse.position.ReadValue();
            bool overButton = ContinueButton.Contains(new Vector2(point.x, Screen.height - point.y));
            if (mouse.leftButton.wasPressedThisFrame)
            {
                continuePressed = overButton;
            }
            if (mouse.leftButton.wasReleasedThisFrame)
            {
                if (continuePressed && overButton)
                {
                    Enter(Phase.VignetteFade);
                }
                continuePressed = false;
            }
        }

        private void BeginPan()
        {
            tokenBody.linearVelocity = Vector3.zero;
            tokenBody.constraints = RigidbodyConstraints.FreezeAll;

            var playerCamera = Camera.main;
            playerViewPosition = playerCamera.transform.position;
            playerViewRotation = playerCamera.transform.rotation;
            playerViewSize = playerCamera.orthographicSize;

            SetFocus(0f);
            focusCamera.gameObject.SetActive(true);
            Enter(Phase.Pan);
        }

        private void SetFocus(float progress)
        {
            focusCamera.transform.SetPositionAndRotation(
                Vector3.Lerp(playerViewPosition, guardViewPosition, progress),
                Quaternion.Slerp(playerViewRotation, guardViewRotation, progress));
            focusCamera.orthographicSize = Mathf.Lerp(playerViewSize, guardViewSize, progress);
        }

        private void BeginCrossfade()
        {
            guardView = new RenderTexture(Screen.width, Screen.height, 24);
            guardView.Create();
            focusCamera.targetTexture = guardView;
            if (!vignette)
            {
                vignette = CreateVignette();
            }
            Enter(Phase.Crossfade);
        }

        private void Enter(Phase next)
        {
            phase = next;
            phaseStarted = Time.unscaledTime;
        }

        private void OnDisable() => EndPresentation();

        private void OnDestroy()
        {
            if (vignette)
            {
                Destroy(vignette);
            }
        }

        private void EndPresentation()
        {
            if (phase == Phase.Waiting)
            {
                return;
            }

            Enter(Phase.Waiting);
            if (focusCamera)
            {
                focusCamera.gameObject.SetActive(false);
                focusCamera.transform.SetPositionAndRotation(guardViewPosition, guardViewRotation);
                focusCamera.orthographicSize = guardViewSize;
            }
            ReleaseGuardView();
            if (tokenBody)
            {
                tokenBody.constraints = previousConstraints;
            }
            for (int i = 0; i < movementAndWeapons.Length; i++)
            {
                if (movementAndWeapons[i])
                {
                    movementAndWeapons[i].enabled = previousControlStates[i];
                }
            }
            if (playerHook)
            {
                playerHook.enabled = true;
            }
        }

        private void ReleaseGuardView()
        {
            if (!guardView)
            {
                return;
            }
            if (focusCamera)
            {
                focusCamera.targetTexture = null;
            }
            guardView.Release();
            Destroy(guardView);
            guardView = null;
        }

        private void OnGUI()
        {
            int previousDepth = GUI.depth;
            GUI.depth = -10;
            var screen = new Rect(0f, 0f, Screen.width, Screen.height);
            switch (phase)
            {
                case Phase.Pan:
                case Phase.Hold:
                    DrawLetterbox(1f);
                    break;
                case Phase.Crossfade:
                    float progress = Mathf.Clamp01(Elapsed / returnFadeDuration);
                    DrawTexture(screen, guardView, new Color(1f, 1f, 1f, 1f - progress));
                    DrawLetterbox(1f - progress);
                    DrawTexture(screen, vignette, new Color(1f, 1f, 1f, progress));
                    break;
                case Phase.Tutorial:
                    DrawTexture(screen, vignette, Color.white);
                    DrawTutorial();
                    break;
                case Phase.VignetteFade:
                    DrawTexture(screen, vignette,
                        new Color(1f, 1f, 1f, 1f - Mathf.Clamp01(Elapsed / vignetteFadeDuration)));
                    break;
            }
            GUI.depth = previousDepth;
        }

        private static void DrawLetterbox(float opacity)
        {
            float height = Screen.height * 0.1f;
            var color = new Color(0f, 0f, 0f, opacity);
            DrawTexture(new Rect(0f, 0f, Screen.width, height), Texture2D.whiteTexture, color);
            DrawTexture(new Rect(0f, Screen.height - height, Screen.width, height), Texture2D.whiteTexture, color);
        }

        private static void DrawTexture(Rect area, Texture texture, Color tint)
        {
            Color previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(area, texture, ScaleMode.StretchToFill, true);
            GUI.color = previous;
        }

        private void DrawTutorial()
        {
            float width = Mathf.Min(480f, Screen.width - 24f);
            float x = (Screen.width - width) / 2f;
            float y = (Screen.height - 144f) / 2f;
            GUI.Box(new Rect(x, y, width, 144f), "Enemy pull unlocked");
            var instructions = new GUIStyle(GUI.skin.label) { wordWrap = true };
            GUI.Label(new Rect(x + 16f, y + 32f, width - 32f, 60f),
                "Aim at the shield soldier and tap Right Mouse Button to pull. Shoot while its guard is down.",
                instructions);
            if (Event.current.type == EventType.Repaint)
            {
                Rect button = ContinueButton;
                bool hovered = button.Contains(Event.current.mousePosition);
                GUI.skin.button.Draw(button, new GUIContent("Continue [E]"), hovered, hovered && continuePressed,
                    false, false);
            }
        }

        private static Texture2D CreateVignette()
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var point = new Vector2(x, y) * (2f / (size - 1)) - Vector2.one;
                    float edge = Mathf.InverseLerp(0.38f, 1.2f, point.magnitude);
                    byte alpha = (byte)Mathf.RoundToInt(Mathf.SmoothStep(0f, 220f, edge));
                    pixels[y * size + x] = new Color32(0, 0, 0, alpha);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }
    }
}
