using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
  [RequireComponent(typeof(Image))]
  public class StatusIconTooltip :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
  {
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TMP_Text tooltipText;

    private string description;
    private bool isHovered;

    public void SetDescription(string value)
    {
      description = value;

      // Only this icon may update the shared text
      // while it is being hovered.
      if (isHovered && HasValidTooltip())
      {
        tooltipText.text = description;
      }
    }

    public void OnPointerEnter(
      PointerEventData eventData)
    {
      if (!HasValidTooltip())
      {
        return;
      }

      isHovered = true;

      tooltipText.text = description;
      tooltipPanel.transform.SetAsLastSibling();
      tooltipPanel.SetActive(true);
    }

    public void OnPointerExit(
      PointerEventData eventData)
    {
      if (!isHovered)
      {
        return;
      }

      isHovered = false;
      HideTooltip();
    }

    private void OnDisable()
    {
      // Do not let a different inactive icon close
      // the tooltip belonging to the hovered icon.
      if (!isHovered)
      {
        return;
      }

      isHovered = false;
      HideTooltip();
    }

    private void HideTooltip()
    {
      if (HasValidTooltip() &&
          tooltipPanel.activeSelf)
      {
        tooltipPanel.SetActive(false);
      }
    }

    private bool HasValidTooltip()
    {
      if (tooltipPanel == null ||
          tooltipText == null)
      {
        return false;
      }

      if (tooltipPanel == gameObject ||
          transform.IsChildOf(tooltipPanel.transform) ||
          tooltipPanel.transform.IsChildOf(transform))
      {
        return false;
      }

      return true;
    }
  }
}