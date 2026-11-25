using IronGrind.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IronGrind.UI
{
    public class GameEndUI : MonoBehaviour
    {
        [SerializeField] private GameObject winScreenPanel;

        private const string MainMenuSceneName = "MainMenu";

        private void Awake()
        {
            if (winScreenPanel != null)
            {
                winScreenPanel.SetActive(false);
            }
        }

        public void ShowWinScreen()
        {
            if (winScreenPanel != null)
            {
                winScreenPanel.SetActive(true);
                winScreenPanel.transform.SetAsLastSibling();
            }
        }

        public void RestartGame()
        {
            SaveSystem.Delete();
            PlayerPrefs.Save();

            SceneManager.LoadScene(MainMenuSceneName);
        }

        public void QuitAfterWin()
        {
            SaveSystem.Delete();
            PlayerPrefs.Save();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}