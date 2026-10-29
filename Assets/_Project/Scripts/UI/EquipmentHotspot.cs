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

        [Header("Jump Rope Only")]
        [SerializeField] private GameFlow jumpRopeGameFlow;

        private void Awake()
        {
            Hide();
        }

        private void Update()
        {
            if (!CanShowHover())
            {
                Hide();
            }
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
            if (!CanShowHover())
            {
                Hide();
                return;
            }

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

        private bool CanShowHover()
        {
            return jumpRopeGameFlow == null ||
              jumpRopeGameFlow.JumpRopeAvailable;
        }
    }
}
