using IronGrind.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IronGrind.UI
{
    public class GameEndUI : MonoBehaviour
    {
        [SerializeField] private GameObject winScreenPanel;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private void Awake()
        {
            winScreenPanel.SetActive(false);
        }

        public void ShowWinScreen()
        {
            winScreenPanel.SetActive(true);
            winScreenPanel.transform.SetAsLastSibling();
        }

        public void RestartGame()
        {
            SaveSystem.Delete();
            SceneManager.LoadScene(mainMenuSceneName);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}