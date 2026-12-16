using UnityEngine;
using UnityEngine.SceneManagement;

namespace CaveOfGold.Menu
{
    public sealed class MainMenu : MonoBehaviour
    {
        private const string RouteScene = "Assets/Scenes/Kroskow.unity";
        private bool starting;

        public void Play()
        {
            if (starting)
            {
                return;
            }

            starting = true;
            SceneManager.LoadSceneAsync(RouteScene, LoadSceneMode.Single);
        }
    }
}
