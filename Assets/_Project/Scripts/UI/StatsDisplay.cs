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

    [Header("Money")]
    [SerializeField] private TMP_Text moneyText;

    [Header("Status Icons")]
    [SerializeField]
    private StatusIconTooltip proteinShakeIcon;

    [SerializeField]
    private StatusIconTooltip preWorkoutIcon;

    [SerializeField]
    private StatusIconTooltip steroidsIcon;

    [SerializeField]
    private StatusIconTooltip spotterPassIcon;

    [SerializeField]
    private StatusIconTooltip wristWrapsIcon;

    [SerializeField]
    private StatusIconTooltip runningShoesIcon;

    [SerializeField]
    private StatusIconTooltip caffeineIcon;

    [SerializeField]
    private StatusIconTooltip jumpRopeBonusIcon;

    [Header("End Day Confirmation")]
    [SerializeField] private GameObject endDayConfirmationPanel;
    [SerializeField] private TMP_Text endDayConfirmationText;
    [SerializeField] private Button confirmEndDayButton;

    [Header("Competition Button")]
    [SerializeField] private Image competitionButtonImage;

    private Color defaultCompetitionButtonColor;
    private readonly Color competitionReadyColor =
      new Color32(220, 55, 55, 255);

    private void Awake()
    {
      if (competitionButtonImage != null)
      {
        defaultCompetitionButtonColor = competitionButtonImage.color;
      }
    }

    private void Update()
    {
      strengthText.text = $"Strength: {gameFlow.Strength}";
      speedText.text = $"Speed: {gameFlow.Speed}";
      dayText.text = $"Day {gameFlow.CurrentDay}";
      energyText.text =
        $"Energy: {gameFlow.CurrentEnergy}/{gameFlow.MaximumEnergy}";

      moneyText.text = $"Cash: {gameFlow.Cash}";

      endDayButton.interactable = gameFlow.CanEndDay;
      UpdateStatusIcons();

      if (competitionButtonImage != null)
      {
        competitionButtonImage.color = gameFlow.CompetitionPending
          ? competitionReadyColor
          : defaultCompetitionButtonColor;
      }
    }

    private void UpdateStatusIcons()
    {
      SetStatusIcon(
        proteinShakeIcon,
        gameFlow.ProteinBonus > 0,
        $"Protein Shake\n" +
        $"+{gameFlow.ProteinBonus} gain on next rewarded workout.");

      SetStatusIcon(
        preWorkoutIcon,
        gameFlow.PreWorkoutActive,
        "Pre-Workout\n+1 Energy today.");

      SetStatusIcon(
        steroidsIcon,
        gameFlow.SteroidsActive,
        $"Steroids\n+50% Strength gain. " +
        $"{gameFlow.SteroidDaysRemaining} day(s) remaining.");

      SetStatusIcon(
        spotterPassIcon,
        gameFlow.HasSpotterPass,
        "Spotter Pass\nSaves one failed Heavy workout.");

      SetStatusIcon(
        wristWrapsIcon,
        gameFlow.HasWristWraps,
        "Wrist Wraps\n+2 Strength per rewarded bench workout.");

      SetStatusIcon(
        runningShoesIcon,
        gameFlow.HasRunningShoes,
        "Running Shoes\n+2 Speed per rewarded treadmill workout.");

      SetStatusIcon(
        caffeineIcon,
        gameFlow.HasCaffeineUpgrade,
        "Caffeine Pills\n+1 maximum Energy permanently.");

      string jumpRopeDescription =
        gameFlow.JumpRopeBonusStatus == "Pending"
          ? "Jump Rope Bonus\n+1 maximum Energy starting tomorrow."
          : "Jump Rope Bonus\n+1 maximum Energy for the rest of this block.";

      SetStatusIcon(
        jumpRopeBonusIcon,
        gameFlow.HasJumpRopeBonus,
        jumpRopeDescription);
    }

    private void SetStatusIcon(
      StatusIconTooltip icon,
      bool visible,
      string description)
    {
      icon.gameObject.SetActive(visible);

      if (visible)
      {
        icon.SetDescription(description);
      }
    }

    public void OnEndDayClicked()
    {
      endDayConfirmationPanel.SetActive(true);

      if (gameFlow.CompetitionPending)
      {
        endDayConfirmationText.text =
          $"It's time for the {gameFlow.NextCompetitionName} " +
          "Competition!\nFinish your preparations, then press " +
          "the trophy to compete.";

        confirmEndDayButton.interactable = false;
        return;
      }

      if (!gameFlow.CanEndDay)
      {
        endDayConfirmationText.text =
          "Finish the active workout before ending the day.";
        confirmEndDayButton.interactable = false;
        return;
      }

      endDayConfirmationText.text =
        gameFlow.IsInjured || gameFlow.IsSick
          ? "End this rest day?"
          : $"End the day with {gameFlow.CurrentEnergy} Energy unused?";

      confirmEndDayButton.interactable = true;
    }

    public void ConfirmEndDay()
    {
      if (!gameFlow.CanEndDay || gameFlow.CompetitionPending)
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
