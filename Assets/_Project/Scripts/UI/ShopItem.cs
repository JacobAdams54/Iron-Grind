using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
  [RequireComponent(typeof(Button))]
  public class ShopItem : MonoBehaviour
  {
    [SerializeField] private ShopItemType itemType;
    [SerializeField] private int cost = 10;
    [SerializeField] private AudioSource purchaseAudioSource;
    [SerializeField] private AudioClip purchaseClip;

    private GameFlow gameFlow;
    private Button button;

    private void Awake()
    {
      gameFlow = FindAnyObjectByType<GameFlow>();
      button = GetComponent<Button>();
      button.onClick.AddListener(OnClicked);
    }

    private void OnEnable()
    {
      Refresh();
    }

    private void Update()
    {
      Refresh();
    }

    private void OnClicked()
    {
      if (gameFlow.TryBuyItem(itemType, cost))
      {
        if (purchaseAudioSource != null && purchaseClip != null)
        {
          purchaseAudioSource.PlayOneShot(purchaseClip);
        }
        Refresh();
      }
    }

    private void Refresh()
    {
      button.interactable = gameFlow.CanBuyItem(itemType, cost);
    }
  }
}