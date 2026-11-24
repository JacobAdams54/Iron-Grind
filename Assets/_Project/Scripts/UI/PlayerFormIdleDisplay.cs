using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
  public class PlayerFormIdleDisplay : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;
    [SerializeField] private Image playerImage;

    [Header("Base Form Idle")]
    [SerializeField] private Sprite baseIdleSprite;

    [Header("Mid Form Idle")]
    [SerializeField] private Sprite midIdleSprite;

    [Header("Final Form Idle")]
    [SerializeField] private Sprite finalIdleSprite;

    private PlayerForm selectedForm;
    private bool hasSelectedForm;

    private void Awake()
    {
      if (playerImage == null)
      {
        playerImage = GetComponent<Image>();
      }
    }

    private void OnEnable()
    {
      hasSelectedForm = false;
      RefreshForm();
    }

    private void Update()
    {
      if (gameFlow == null || playerImage == null)
      {
        return;
      }

      if (!hasSelectedForm || selectedForm != gameFlow.CurrentForm)
      {
        RefreshForm();
      }
    }

    private void RefreshForm()
    {
      if (gameFlow == null || playerImage == null)
      {
        return;
      }

      selectedForm = gameFlow.CurrentForm;
      hasSelectedForm = true;

      switch (selectedForm)
      {
        case PlayerForm.Mid:
          playerImage.sprite = midIdleSprite != null
            ? midIdleSprite
            : baseIdleSprite;
          break;

        case PlayerForm.Final:
          playerImage.sprite = finalIdleSprite != null
            ? finalIdleSprite
            : midIdleSprite != null
              ? midIdleSprite
              : baseIdleSprite;
          break;

        default:
          playerImage.sprite = baseIdleSprite;
          break;
      }
    }
  }
}
