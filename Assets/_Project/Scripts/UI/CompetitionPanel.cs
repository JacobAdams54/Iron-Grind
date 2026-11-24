using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
  public class CompetitionPanel : MonoBehaviour
  {
    private const int StatBarMaximum = 100;

    private const int LocalSpeedRecommendation = 25;
    private const int RegionalStrengthRecommendation = 40;
    private const int FinalSpeedRecommendation = 60;
    private const int FinalStrengthRecommendation = 60;
    private const string LocalPrizeDescription =
      "1st Place: $60\n2nd Place: $40\n3rd Place or lower: eliminated";
    private const string RegionalPrizeDescription =
      "1st Place: $100\n2nd Place: $70\n3rd Place or lower: eliminated";
    private const string FinalPrizeDescription =
      "1st Place: $1,000,000 and campaign win\n" +
      "2nd Place or lower: loss, $0; retry Final block";
    private static readonly Color ReadyColor =
      new Color32(220, 55, 55, 255);

    private int selectedCompetitionIndex;
    private GameObject finalTreadmillPrefab;

    [Header("Main References")]
    [SerializeField] private GameFlow gameFlow;
    [SerializeField] private GameObject competitionOverlay;

    [Header("Tabs")]
    [SerializeField] private Button localTabButton;
    [SerializeField] private Button regionalTabButton;
    [SerializeField] private Button finalTabButton;

    [Header("Competition Information")]

    [SerializeField] private TMP_Text competitionTitleText;
    [SerializeField] private TMP_Text focusText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Start Competition")]
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text startHintText;      // optional
    [SerializeField] private Transform minigameParent;    // drag Canvas 1 here

    [Header("Speed Preparation")]
    [SerializeField] private GameObject speedRow;
    [SerializeField] private TMP_Text speedValueText;
    [SerializeField] private TMP_Text speedStatusText;
    [SerializeField] private TMP_Text speedRecommendedText;
    [SerializeField] private Image speedFill;
    [SerializeField] private RectTransform speedRecommendedMarker;

    [Header("Strength Preparation")]
    [SerializeField] private GameObject strengthRow;
    [SerializeField] private TMP_Text strengthValueText;
    [SerializeField] private TMP_Text strengthStatusText;
    [SerializeField] private TMP_Text strengthRecommendedText;
    [SerializeField] private Image strengthFill;
    [SerializeField] private RectTransform strengthRecommendedMarker;

    [Header("Colors")]
    [SerializeField]
    private Color selectedTabColor =
      new Color32(20, 170, 180, 255);

    [SerializeField]
    private Color unselectedTabColor =
      new Color32(55, 52, 52, 255);

    [SerializeField]
    private Color preparedColor =
      new Color32(75, 230, 65, 255);

    [SerializeField]
    private Color underpreparedColor =
      new Color32(240, 165, 43, 255);

    private void Awake()
    {
      competitionOverlay.SetActive(false);
      startButton.onClick.AddListener(StartCompetition);
    }

    private void Update()
    {
      if (gameFlow == null)
      {
        return;
      }

      UpdateTabColors();
    }

    public void Open()
    {
      competitionOverlay.SetActive(true);
      competitionOverlay.transform.SetAsLastSibling();

      ShowLocal();
    }

    public void Close()
    {
      competitionOverlay.SetActive(false);
    }

    public void ShowLocal()
    {
      selectedCompetitionIndex = 0;
      competitionTitleText.text = "LOCAL COMPETITION";
      focusText.text = "SPEED FOCUSED";
      descriptionText.text = LocalPrizeDescription;

      speedRow.SetActive(true);
      strengthRow.SetActive(false);

      UpdatePreparationRow(
        "SPEED",
        gameFlow.Speed,
        LocalSpeedRecommendation,
        speedValueText,
        speedStatusText,
        speedRecommendedText,
        speedFill,
        speedRecommendedMarker);

      UpdateTabColors();
      RefreshStartButton(0);
    }

    public void ShowRegional()
    {
      selectedCompetitionIndex = 1;
      competitionTitleText.text = "REGIONAL COMPETITION";
      focusText.text = "STRENGTH FOCUSED";
      descriptionText.text = RegionalPrizeDescription;

      speedRow.SetActive(false);
      strengthRow.SetActive(true);

      UpdatePreparationRow(
        "STRENGTH",
        gameFlow.Strength,
        RegionalStrengthRecommendation,
        strengthValueText,
        strengthStatusText,
        strengthRecommendedText,
        strengthFill,
        strengthRecommendedMarker);

      UpdateTabColors();
      RefreshStartButton(1);
    }

    public void ShowFinal()
    {
      selectedCompetitionIndex = 2;
      competitionTitleText.text = "FINAL COMPETITION";
      focusText.text = "STRENGTH AND SPEED";
      descriptionText.text = FinalPrizeDescription;

      speedRow.SetActive(true);
      strengthRow.SetActive(true);

      UpdatePreparationRow(
        "SPEED",
        gameFlow.Speed,
        FinalSpeedRecommendation,
        speedValueText,
        speedStatusText,
        speedRecommendedText,
        speedFill,
        speedRecommendedMarker);

      UpdatePreparationRow(
        "STRENGTH",
        gameFlow.Strength,
        FinalStrengthRecommendation,
        strengthValueText,
        strengthStatusText,
        strengthRecommendedText,
        strengthFill,
        strengthRecommendedMarker);

      UpdateTabColors();
      RefreshStartButton(2);
    }

    private void RefreshStartButton(int competitionIndex)
    {
      bool isNext = gameFlow.CompetitionsWon == competitionIndex;
      startButton.interactable =
        isNext && gameFlow.CompetitionAvailable;

      if (startHintText == null)
      {
        return;
      }

      if (gameFlow.CompetitionsWon > competitionIndex)
      {
        startHintText.text = "Already won.";
      }
      else if (!isNext)
      {
        startHintText.text = "Win the earlier competitions first.";
      }
      else if (!gameFlow.CompetitionPending)
      {
        startHintText.text =
          $"Opens on day {gameFlow.NextCompetitionDay}.";
      }
      else if (gameFlow.HasActiveWorkout)
      {
        startHintText.text = "Finish the active workout first.";
      }
      else
      {
        startHintText.text = "Ready!";
      }
    }

    public void StartCompetition()
    {
      if (selectedCompetitionIndex < 0 || selectedCompetitionIndex > 2 ||
          selectedCompetitionIndex != gameFlow.CompetitionsWon ||
          !gameFlow.CompetitionAvailable)
      {
        return;
      }

      bool isLocal = selectedCompetitionIndex == 0;
      string path = isLocal
        ? "Workouts/CompetitionTreadmill"
        : "Workouts/CompetitionBenchPress";
      GameObject prefab = Resources.Load<GameObject>(path);

      if (prefab == null ||
          (isLocal && prefab.GetComponent<CompetitionTreadmill>() == null) ||
          (!isLocal && prefab.GetComponent<CompetitionBenchPress>() == null))
      {
        Debug.LogError("Competition prefab is missing or invalid: " + path);
        return;
      }

      // Check both Final prefabs before starting the competition.
      if (selectedCompetitionIndex == 2)
      {
        finalTreadmillPrefab =
          Resources.Load<GameObject>("Workouts/CompetitionTreadmill");
        if (finalTreadmillPrefab == null ||
            finalTreadmillPrefab.GetComponent<CompetitionTreadmill>() == null)
        {
          Debug.LogError("Final treadmill prefab is missing or invalid.");
          return;
        }
      }

      if (!gameFlow.BeginCompetition()) return;
      Close();

      GameObject competition = Instantiate(prefab, minigameParent, false);
      competition.transform.SetAsLastSibling();

      if (isLocal)
      {
        competition.GetComponent<CompetitionTreadmill>()
          .Begin(gameFlow, LocalSpeedRecommendation);
      }
      else if (selectedCompetitionIndex == 1)
      {
        competition.GetComponent<CompetitionBenchPress>()
          .Begin(gameFlow, RegionalStrengthRecommendation);
      }
      else
      {
        competition.GetComponent<CompetitionBenchPress>()
          .Begin(gameFlow, FinalStrengthRecommendation, StartFinalTreadmill);
      }
    }

    private void StartFinalTreadmill(int benchPlace)
    {
      GameObject treadmill = Instantiate(finalTreadmillPrefab, minigameParent, false);
      treadmill.transform.SetAsLastSibling();
      treadmill.GetComponent<CompetitionTreadmill>()
        .Begin(gameFlow, FinalSpeedRecommendation, benchPlace);
    }

    private void UpdatePreparationRow(
      string statName,
      int currentValue,
      int recommendedValue,
      TMP_Text valueText,
      TMP_Text statusText,
      TMP_Text recommendedText,
      Image fillImage,
      RectTransform recommendedMarker)
    {
      valueText.text =
        $"{statName} {currentValue} / {StatBarMaximum}";

      fillImage.fillAmount =
        Mathf.Clamp01(
          (float)currentValue / StatBarMaximum);

      recommendedText.text =
        $"RECOMMENDED: {recommendedValue}";

      bool prepared =
        currentValue >= recommendedValue;

      statusText.text = prepared
        ? "PREPARED"
        : "UNDERPREPARED";

      statusText.color = prepared
        ? preparedColor
        : underpreparedColor;

      float markerPosition =
        Mathf.Clamp01(
          (float)recommendedValue / StatBarMaximum);

      Vector2 minimumAnchor =
        recommendedMarker.anchorMin;

      Vector2 maximumAnchor =
        recommendedMarker.anchorMax;

      minimumAnchor.x = markerPosition;
      maximumAnchor.x = markerPosition;

      recommendedMarker.anchorMin = minimumAnchor;
      recommendedMarker.anchorMax = maximumAnchor;

      recommendedMarker.anchoredPosition =
        new Vector2(
          0f,
          recommendedMarker.anchoredPosition.y);
    }

    private void UpdateTabColors()
    {
      localTabButton.image.color = GetTabColor(0);
      regionalTabButton.image.color = GetTabColor(1);
      finalTabButton.image.color = GetTabColor(2);
    }

    private Color GetTabColor(int competitionIndex)
    {
      if (gameFlow.CompetitionPending &&
          gameFlow.CompetitionsWon == competitionIndex)
      {
        return ReadyColor;
      }

      return competitionIndex == selectedCompetitionIndex
        ? selectedTabColor
        : unselectedTabColor;
    }
  }
}
