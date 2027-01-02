using System;
using System.Linq;
using UnityEngine;

namespace CaveOfGold.Menu
{
    public static class MenuSettings
    {
        public static float Master => PlayerPrefs.GetFloat("Master", 1f);
        public static float Music => PlayerPrefs.GetFloat("Music", 1f);
        public static float Sfx => PlayerPrefs.GetFloat("SFX", 1f);
        public static event Action AudioChanged;

        internal static void SetVolume(string channel, float value)
        {
            PlayerPrefs.SetFloat(channel, value);
            PlayerPrefs.Save();
            ApplyAudio();
        }

        private static void ApplyAudio()
        {
            AudioListener.volume = Master;
            AudioChanged?.Invoke();
        }

        internal readonly struct Display
        {
            public readonly int Width, Height;
            public readonly FullScreenMode Mode;

            public Display(int width, int height, FullScreenMode mode)
            {
                Width = width;
                Height = height;
                Mode = mode;
            }

            public void Apply() => Screen.SetResolution(Width, Height, Mode);

            public void Save()
            {
                PlayerPrefs.SetInt("Width", Width);
                PlayerPrefs.SetInt("Height", Height);
                PlayerPrefs.SetInt("Mode", (int)Mode);
                PlayerPrefs.Save();
            }
        }

        internal static Display Current => new Display(Screen.width, Screen.height, Screen.fullScreenMode);

        internal static Vector2Int[] Sizes() => Screen.resolutions
            .Select(r => new Vector2Int(r.width, r.height))
            .Append(new Vector2Int(Screen.width, Screen.height))
            .Distinct().OrderBy(r => r.x).ThenBy(r => r.y).ToArray();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Restore()
        {
            ApplyAudio();
            if (!PlayerPrefs.HasKey("Width")) return;
            var size = new Vector2Int(PlayerPrefs.GetInt("Width"), PlayerPrefs.GetInt("Height"));
            var mode = (FullScreenMode)PlayerPrefs.GetInt("Mode");
            if (Sizes().Contains(size) && Enum.IsDefined(typeof(FullScreenMode), mode))
                new Display(size.x, size.y, mode).Apply();
        }
    }
}
