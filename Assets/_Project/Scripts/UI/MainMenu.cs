using IronGrind.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IronGrind.UI
{
  public class MainMenu : MonoBehaviour
  {
    [SerializeField] private string gameSceneName = "Main";

    [Header("Audio")]
    [SerializeField] private AudioSource menuMusicSource;
    [SerializeField] private AudioClip menuMusicClip;
    [SerializeField] private AudioSource menuAudioSource;
    [SerializeField] private AudioClip menuConfirmClip;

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
      if (menuMusicSource != null && menuMusicClip != null)
      {
        menuMusicSource.clip = menuMusicClip;
        menuMusicSource.loop = true;
        menuMusicSource.Play();
      }

      ShowTitle();
    }

    public void ShowTitle()
    {
      continueButton.SetActive(SaveSystem.Exists());
      ShowOnly(null);
    }

    public void ContinueGame()
    {
      PlayMenuConfirm();
      SceneManager.LoadScene(gameSceneName);
    }

    public void NewGame()
    {
      PlayMenuConfirm();
      ShowOnly(SaveSystem.Exists() ? confirmPanel : introPanel);
    }

    public void ConfirmNewGame()
    {
      PlayMenuConfirm();
      ShowOnly(introPanel);
    }

    public void OpenSettings()
    {
      PlayMenuConfirm();
      ShowOnly(settingsPanel);
    }

    public void IntroNext()
    {
      PlayMenuConfirm();
      ShowOnly(introPanel2);
    }

    public void StartNewGame()
    {
      PlayMenuConfirm();
      SaveSystem.Delete();
      SceneManager.LoadScene(gameSceneName);
    }

    private void PlayMenuConfirm()
    {
      if (menuAudioSource != null && menuConfirmClip != null)
      {
        menuAudioSource.PlayOneShot(menuConfirmClip);
      }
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