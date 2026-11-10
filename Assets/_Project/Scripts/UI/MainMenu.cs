using IronGrind.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IronGrind.UI
{
  public class MainMenu : MonoBehaviour
  {
    [SerializeField] private string gameSceneName = "Main";

    [Header("Menu Screen")]
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject menuButtons;
    [SerializeField] private GameObject continueButton;

    [Header("Other Screens")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private GameObject introPanel;
    [SerializeField] private GameObject introPanel2;
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
      ShowTitle();
    }

    public void ShowTitle()
    {
      continueButton.SetActive(SaveSystem.Exists());
      ShowOnly(null);
    }

    public void ContinueGame()
    {
      SceneManager.LoadScene(gameSceneName);
    }

    public void NewGame()
    {
      ShowOnly(SaveSystem.Exists() ? confirmPanel : introPanel);
    }

    public void ConfirmNewGame()
    {
      ShowOnly(introPanel);
    }

    public void OpenSettings()
    {
      ShowOnly(settingsPanel);
    }

    public void IntroNext()
    {
      ShowOnly(introPanel2);
    }

    public void StartNewGame()
    {
      SaveSystem.Delete();
      SceneManager.LoadScene(gameSceneName);
    }

    // Passing null shows the title screen.
    private void ShowOnly(GameObject panel)
    {
      bool showTitle = panel == null;

      menu.SetActive(showTitle);
      menuButtons.SetActive(showTitle);

      confirmPanel.SetActive(panel == confirmPanel);
      introPanel.SetActive(panel == introPanel);
      introPanel2.SetActive(panel == introPanel2);
      settingsPanel.SetActive(panel == settingsPanel);
    }
  }
}