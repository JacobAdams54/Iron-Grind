using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.UI
{
  public class SettingsMenu : MonoBehaviour
  {
    private const string VolumeKey = "MasterVolumePercent";
    private const string FullscreenKey = "Fullscreen";

    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeValueText;   // optional
    [SerializeField] private Toggle fullscreenToggle;

    private void Start()
    {
      int volume = PlayerPrefs.GetInt(VolumeKey, 100);
      bool fullscreen = PlayerPrefs.GetInt(
        FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;

      volumeSlider.SetValueWithoutNotify(volume);
      fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

      ApplyVolume(volume);
      Screen.fullScreen = fullscreen;
    }

    public void OnVolumeChanged(float value)
    {
      int volume = Mathf.RoundToInt(value);
      ApplyVolume(volume);
      PlayerPrefs.SetInt(VolumeKey, volume);
    }

    public void OnFullscreenChanged(bool value)
    {
      Screen.fullScreen = value;
      PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
    }

    private void ApplyVolume(int volume)
    {
      AudioListener.volume = volume / 100f;

      if (volumeValueText != null)
      {
        volumeValueText.text = volume.ToString();
      }
    }
  }
}
