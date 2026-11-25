using TMPro;
using UnityEngine;
using UnityEngine.UI;
using IronGrind.Workouts;

namespace IronGrind.UI
{
    public class SettingsMenu : MonoBehaviour
    {
        private const string VolumeKey = "MasterVolumePercent";
        private const string FullscreenKey = "Fullscreen";

        [Header("Settings Controls")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Text volumeValueText;
        [SerializeField] private Toggle fullscreenToggle;

        [Header("Gym Settings")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameFlow gameFlow;

        private void Awake()
        {
            // Automatically find the object named VolumeValue if needed.
            if (volumeValueText == null)
            {
                TMP_Text[] textObjects =
                    GetComponentsInChildren<TMP_Text>(true);

                foreach (TMP_Text textObject in textObjects)
                {
                    if (textObject.name == "VolumeValue")
                    {
                        volumeValueText = textObject;
                        break;
                    }
                }
            }

            // Make sure the controls are connected.
            if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            }
        }

        private void Start()
        {
            int volume = PlayerPrefs.GetInt(VolumeKey, 100);

            bool fullscreen = PlayerPrefs.GetInt(
                FullscreenKey,
                Screen.fullScreen ? 1 : 0
            ) == 1;

            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(volume);
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.SetIsOnWithoutNotify(fullscreen);
            }

            ApplyVolume(volume);
            Screen.fullScreen = fullscreen;
        }

        public void OnVolumeChanged(float value)
        {
            int volume = Mathf.RoundToInt(value);

            ApplyVolume(volume);

            PlayerPrefs.SetInt(VolumeKey, volume);
            PlayerPrefs.Save();
        }

        public void OnFullscreenChanged(bool value)
        {
            Screen.fullScreen = value;

            PlayerPrefs.SetInt(
                FullscreenKey,
                value ? 1 : 0
            );

            PlayerPrefs.Save();
        }

        private void ApplyVolume(int volume)
        {
            AudioListener.volume = volume / 100f;

            if (volumeValueText != null)
            {
                // VolumeText should say "Volume:".
                // VolumeValue should display only the number.
                volumeValueText.text = volume.ToString();
            }
            else
            {
                Debug.LogError(
                    "SettingsMenu could not find the VolumeValue text object."
                );
            }
        }

        public void OpenSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
                settingsPanel.transform.SetAsLastSibling();
            }
        }

        public void CloseSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
        }

        public void SaveAndQuit()
        {
            if (gameFlow != null)
            {
                gameFlow.SaveGame();
            }

            PlayerPrefs.Save();
            QuitGame();
        }

        private void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
