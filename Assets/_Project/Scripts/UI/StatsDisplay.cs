using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
  public class StatsDisplay : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;

    [Header("Stats")]
    [SerializeField] private TMP_Text strengthText;
    [SerializeField] private TMP_Text speedText;

    [Header("Day and Energy")]
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text energyText;
    [SerializeField] private Button endDayButton;

    private void Update()
    {
      strengthText.text = $"Strength: {gameFlow.Strength}";
      speedText.text = $"Speed: {gameFlow.Speed}";
      dayText.text = $"Day {gameFlow.CurrentDay}";
      energyText.text =
        $"Energy: {gameFlow.CurrentEnergy}/{gameFlow.MaximumEnergy}\n" +
        $"Jump Rope Bonus: {gameFlow.JumpRopeBonusStatus}";

      endDayButton.interactable = !gameFlow.HasActiveWorkout;
    }
  }
}