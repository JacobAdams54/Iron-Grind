using TMPro;
using UnityEngine;

namespace IronGrind.Workouts
{
  public class StatsDisplay : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;
    [SerializeField] private TMP_Text strengthText;
    [SerializeField] private TMP_Text speedText;

    private void Update()
    {
      strengthText.text = $"Strength: {gameFlow.Strength}";
      speedText.text = $"Speed: {gameFlow.Speed}";
    }
  }
}