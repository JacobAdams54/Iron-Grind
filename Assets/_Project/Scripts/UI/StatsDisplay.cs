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

    [Header("Active Consumables")]
    [SerializeField] private TMP_Text activeConsumablesText;

    [Header("Money")]
    [SerializeField] private TMP_Text moneyText;

    [Header("End Day Confirmation")]
    [SerializeField] private GameObject endDayConfirmationPanel;
    [SerializeField] private TMP_Text endDayConfirmationText;
    [SerializeField] private Button confirmEndDayButton;

    private void Update()
    {
      strengthText.text = $"Strength: {gameFlow.Strength}";
      speedText.text = $"Speed: {gameFlow.Speed}";
      dayText.text = $"Day {gameFlow.CurrentDay}";
      energyText.text =
        $"Energy: {gameFlow.CurrentEnergy}/{gameFlow.MaximumEnergy}";

      moneyText.text = $"Cash: {gameFlow.Coins}";

      endDayButton.interactable = !gameFlow.HasActiveWorkout;
      UpdateActiveConsumables();
    }

    private void UpdateActiveConsumables()
    {
      string bonuses = "";

      if (gameFlow.ProteinBonus > 0)
      {
        bonuses =
          $"Protein Shake: +{gameFlow.ProteinBonus} next workout";
      }

      if (gameFlow.PreWorkoutActive)
      {
        if (bonuses != "")
        {
          bonuses += "\n";
        }

        bonuses += "Pre-Workout: +1 Energy today";
      }

      if (gameFlow.SteroidsActive)
      {
        if (bonuses != "")
        {
          bonuses += "\n";
        }

        bonuses +=
          $"Steroids: +50% Strength " +
          $"({gameFlow.SteroidDaysRemaining} days)";
      }

      if (bonuses != "")
      {
        bonuses += "\n";
      }

      bonuses +=
        $"Jump Rope Bonus: {gameFlow.JumpRopeBonusStatus}";

      activeConsumablesText.text =
        $"Active Bonuses\n{bonuses}";
    }

    public void OnEndDayClicked()
    {
      endDayConfirmationPanel.SetActive(true);

      if (!gameFlow.CanEndDay)
      {
        endDayConfirmationText.text =
          $"You still have {gameFlow.CurrentEnergy} " +
          $"Energy remaining.\n" +
          "Spend it before ending the day.";

        confirmEndDayButton.interactable = false;
        return;
      }

      endDayConfirmationText.text =
        gameFlow.IsInjured || gameFlow.IsSick
          ? "End this rest day?"
          : "Are you sure you want to end the day?";

      confirmEndDayButton.interactable = true;
    }

    public void ConfirmEndDay()
    {
      if (!gameFlow.CanEndDay)
      {
        OnEndDayClicked();
        return;
      }

      endDayConfirmationPanel.SetActive(false);
      gameFlow.EndDay();
    }

    public void CloseEndDayConfirmation()
    {
      endDayConfirmationPanel.SetActive(false);
    }
  }
}