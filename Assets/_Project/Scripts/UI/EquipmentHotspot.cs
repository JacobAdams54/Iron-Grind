using UnityEngine;
using UnityEngine.EventSystems;

namespace IronGrind.Workouts
{
    public class EquipmentHotspot : MonoBehaviour,
      IPointerEnterHandler,
      IPointerExitHandler,
      ISelectHandler,
      IDeselectHandler
    {
        [SerializeField] private GameObject hoverVisual;

        private void Awake()
        {
            Hide();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Show();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Hide();
        }

        public void OnSelect(BaseEventData eventData)
        {
            Show();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            Hide();
        }

        private void OnDisable()
        {
            Hide();
        }

        private void Show()
        {
            if (hoverVisual != null)
            {
                hoverVisual.SetActive(true);
            }
        }

        private void Hide()
        {
            if (hoverVisual != null)
            {
                hoverVisual.SetActive(false);
            }
        }
    }
}