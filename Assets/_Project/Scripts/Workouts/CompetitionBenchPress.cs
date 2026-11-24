using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Collections;
using IronGrind.Saving;

namespace IronGrind.Workouts
{
  public class CompetitionBenchPress : MonoBehaviour
  {
    [Header("UI")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text instructionsText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text repsText;
    [SerializeField] private GameObject returnButton;
    [SerializeField] private TMP_Text returnButtonText;
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text standingsText;
    [SerializeField] private TMP_Text resultsSummaryText;

    [Header("Audio")]
    [SerializeField] private AudioSource competitionAudioSource;
    [SerializeField] private AudioClip competitionWinClip;
    [SerializeField] private AudioClip competitionLossClip;

    [Header("Bench Press Visuals")]
    [SerializeField] private Image repProgressFill;
    [SerializeField] private Image aKeyImage;
    [SerializeField] private Image dKeyImage;
    [SerializeField] private GameObject inputPrompts;
    [SerializeField] private GameObject repProgressBar;
    [SerializeField] private Color normalKeyColor = Color.white;
    [SerializeField] private Color expectedKeyColor = Color.yellow;
    [SerializeField] private Image workoutAnimationImage;
    [SerializeField] private Sprite loweredFrame;
    [SerializeField] private Sprite raisedFrame;

    [Header("Mid Form Animation")]
    [SerializeField] private Sprite midLoweredFrame;
    [SerializeField] private Sprite midRaisedFrame;

    [Header("Final Form Animation")]
    [SerializeField] private Sprite finalLoweredFrame;
    [SerializeField] private Sprite finalRaisedFrame;

    [Header("Competition")]
    [SerializeField] private float duration = 20f;
    [SerializeField] private int basePressesPerRep = 20;
    [SerializeField] private int firstPlacePrize = 100;
    [SerializeField] private int secondPlacePrize = 70;
    [SerializeField] private string menuSceneName = "MainMenu";

    private IronGrindInput input;
    private GameFlow gameFlow;
    private float timeRemaining;
    private int requiredPressesPerRep;
    private int reps;
    private int progressSteps;
    private int expectedKey;
    private bool active;
    private bool won;
    private bool resultHandled;
    private bool showingRaisedFrame;
    private Sprite selectedLoweredFrame;
    private Sprite selectedRaisedFrame;
    private Action<int> finalNextEvent;
    private int resultPlace;
    private readonly int[] rivalScores = new int[3];

    private const int Rival1Minimum = 1;
    private const int Rival1Maximum = 3;
    private const int Rival2Minimum = 2;
    private const int Rival2Maximum = 4;
    private const int Rival3Minimum = 3;
    private const int Rival3Maximum = 5;


    private void Awake()
    {
      input = new IronGrindInput();
    }

    public void Begin(GameFlow flow, int recommendedStrength, Action<int> onFinalNextEvent = null)
    {
      gameFlow = flow;
      finalNextEvent = onFinalNextEvent;
      SelectAnimationFrames();

      float difficulty = Mathf.Clamp(
        (float)recommendedStrength / Mathf.Max(1, gameFlow.Strength),
        0.7f, 1.6f);

      requiredPressesPerRep = Mathf.Max(
        2, Mathf.RoundToInt(basePressesPerRep * difficulty / 2f) * 2);

      timeRemaining = duration;
      reps = 0;
      progressSteps = 0;
      expectedKey = -1;
      won = false;
      resultHandled = false;
      showingRaisedFrame = false;
      rivalScores[0] = 0;
      rivalScores[1] = 0;
      rivalScores[2] = 0;
      if (resultsPanel != null) resultsPanel.SetActive(false);

      titleText.text = finalNextEvent == null ? "REGIONAL COMPETITION" : "FINAL: BENCH PRESS";
      returnButton.SetActive(false);
      inputPrompts.SetActive(true);
      repProgressBar.SetActive(true);
      UpdateAnimation();
      UpdateDisplay();
      UpdateKeyVisuals();

      active = true;
      input.Workout.Enable();
    }

    private void Update()
    {
      if (!active) return;

      timeRemaining -= Time.deltaTime;
      if (timeRemaining <= 0f)
      {
        EndCompetition();
        return;
      }

      bool aPressed = input.Workout.LeftPress.WasPressedThisFrame();
      bool dPressed = input.Workout.RightPress.WasPressedThisFrame();

      if (aPressed && dPressed) HandlePress(0);
      else if (aPressed) HandlePress(-1);
      else if (dPressed) HandlePress(1);

      UpdateDisplay();
    }

    private void HandlePress(int pressedKey)
    {
      showingRaisedFrame = false;

      if (pressedKey == expectedKey)
      {
        progressSteps++;
        expectedKey = expectedKey == -1 ? 1 : -1;

        if (progressSteps >= requiredPressesPerRep)
        {
          reps++;
          progressSteps = 0;
          expectedKey = -1;
          showingRaisedFrame = true;
        }
      }
      else
      {
        progressSteps = Mathf.Max(0, progressSteps - 1);
      }

      UpdateAnimation();
      UpdateKeyVisuals();
      UpdateDisplay();
    }

    private void UpdateDisplay()
    {
      timeText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}";
      repsText.text = $"Reps: {reps}";
      repProgressFill.fillAmount = (float)progressSteps / requiredPressesPerRep;
    }

    private void UpdateKeyVisuals()
    {
      aKeyImage.color = expectedKey == -1 ? expectedKeyColor : normalKeyColor;
      dKeyImage.color = expectedKey == 1 ? expectedKeyColor : normalKeyColor;
      instructionsText.text = expectedKey == -1 ? "Press A" : "Press D";
    }

    private void UpdateAnimation()
    {
      if (workoutAnimationImage != null)
      {
        workoutAnimationImage.sprite =
          showingRaisedFrame ? selectedRaisedFrame : selectedLoweredFrame;
      }
    }

    private void SelectAnimationFrames()
    {
      selectedLoweredFrame = loweredFrame;
      selectedRaisedFrame = raisedFrame;

      if (gameFlow.CurrentForm == PlayerForm.Mid &&
          midLoweredFrame != null &&
          midRaisedFrame != null)
      {
        selectedLoweredFrame = midLoweredFrame;
        selectedRaisedFrame = midRaisedFrame;
      }
      else if (gameFlow.CurrentForm == PlayerForm.Final &&
               finalLoweredFrame != null &&
               finalRaisedFrame != null)
      {
        selectedLoweredFrame = finalLoweredFrame;
        selectedRaisedFrame = finalRaisedFrame;
      }
    }

    private void EndCompetition()
    {
      if (!active) return;
      active = false;
      timeRemaining = 0f;
      input.Workout.Disable();

      showingRaisedFrame = false;
      UpdateAnimation();
      UpdateDisplay();

      inputPrompts.SetActive(false);
      repProgressBar.SetActive(false);

      rivalScores[0] =
        UnityEngine.Random.Range(Rival1Minimum, Rival1Maximum);
      rivalScores[1] =
        UnityEngine.Random.Range(Rival2Minimum, Rival2Maximum);
      rivalScores[2] =
        UnityEngine.Random.Range(Rival3Minimum, Rival3Maximum);

      int[] scores = { reps, rivalScores[0], rivalScores[1], rivalScores[2] };
      int[] placements = gameFlow.CalculatePlacements(scores);
      resultPlace = placements[0];

      // In the Final, show the event result and continue to treadmill.
      // The overall win or loss is determined after both events.
      if (finalNextEvent != null)
      {
        int[] finalPlacements;
        int[] finalPoints;
        int playerPlace;
        gameFlow.RecordFinalBenchEvent(
          reps, rivalScores, out finalPlacements,
          out finalPoints, out playerPlace);

        if (standingsText != null)
        {
          standingsText.text = BuildOrderedStandings(
            scores, finalPlacements, finalPoints, "REPS");
        }

        if (resultsSummaryText != null)
        {
          resultsSummaryText.text =
            $"YOU PLACED {PlaceName(playerPlace).ToUpperInvariant()}\n" +
            $"EVENT POINTS: {finalPoints[0]}\n" +
            "PRIZE: NOT AWARDED";
        }

        returnButtonText.text = "NEXT EVENT";
        returnButton.SetActive(true);
        if (resultsPanel != null) resultsPanel.SetActive(true);
        return;
      }

      // Regional competition behavior.
      won = resultPlace <= 2;

      if (won)
      {
        int prize = resultPlace == 1
          ? firstPlacePrize
          : secondPlacePrize;

        gameFlow.WinCompetition(prize);
        PlayCompetitionClip(competitionWinClip);

        if (standingsText != null)
        {
          standingsText.text = BuildOrderedStandings(scores, placements, "REPS");
        }

        if (resultsSummaryText != null)
        {
          resultsSummaryText.text =
            $"YOU PLACED {PlaceName(resultPlace).ToUpperInvariant()}\n" +
            $"PRIZE: ${prize}";
        }

        returnButtonText.text = "CONTINUE";
      }
      else
      {
        SaveSystem.Delete();
        PlayCompetitionClip(competitionLossClip);

        if (standingsText != null)
        {
          standingsText.text = BuildOrderedStandings(scores, placements, "REPS");
        }

        if (resultsSummaryText != null)
        {
          resultsSummaryText.text =
            $"YOU PLACED {PlaceName(resultPlace).ToUpperInvariant()}\n" +
            "PRIZE: $0";
        }

        returnButtonText.text = "RESTART";
      }

      returnButton.SetActive(true);
      if (resultsPanel != null) resultsPanel.SetActive(true);
    }

    private string BuildOrderedStandings(
      int[] scores, int[] placements, string scoreName)
    {
      string result = "";

      for (int place = 1; place <= 4; place++)
      {
        for (int competitor = 0; competitor < 4; competitor++)
        {
          if (placements[competitor] != place) continue;

          if (result.Length > 0) result += "\n";
          result +=
            $"{PlaceName(place)}  {CompetitorName(competitor)}  -  " +
            $"{scores[competitor]} {scoreName}";
        }
      }

      return result;
    }

    private string BuildOrderedStandings(
      int[] scores, int[] placements, int[] points, string scoreName)
    {
      string result = "";

      for (int place = 1; place <= 4; place++)
      {
        for (int competitor = 0; competitor < 4; competitor++)
        {
          if (placements[competitor] != place) continue;

          if (result.Length > 0) result += "\n";
          result +=
            $"{PlaceName(place)}  {CompetitorName(competitor)}  -  " +
            $"{scores[competitor]} {scoreName}  -  {points[competitor]} PTS";
        }
      }

      return result;
    }

    private string CompetitorName(int competitor)
    {
      if (competitor == 0) return "YOU";
      return $"RIVAL {competitor}";
    }

    private string PlaceName(int place)
    {
      switch (place)
      {
        case 1: return "1st";
        case 2: return "2nd";
        case 3: return "3rd";
        default: return "4th";
      }
    }

    public void OnResultButtonClicked()
    {
      if (active || resultHandled) return;
      resultHandled = true;
      returnButton.SetActive(false);

      if (finalNextEvent != null)
      {
        Action<int> nextEvent = finalNextEvent;
        finalNextEvent = null;

        returnButton.SetActive(false);
        Destroy(gameObject);

        nextEvent(resultPlace);
        return;
      }

      if (won)
      {
        StartCoroutine(DestroyAfterWinSound());
        return;
      }

      SaveSystem.Delete();
      StartCoroutine(RestartAfterLossSound());
    }

    private void PlayCompetitionClip(AudioClip clip)
    {
      if (competitionAudioSource != null && clip != null)
      {
        competitionAudioSource.PlayOneShot(clip);
      }
    }

    private IEnumerator RestartAfterLossSound()
    {
      float delay = competitionLossClip == null
        ? 0f
        : competitionLossClip.length;

      if (delay > 0f)
      {
        yield return new WaitForSeconds(delay);
      }

      SceneManager.LoadScene(menuSceneName);
    }

    private IEnumerator DestroyAfterWinSound()
    {
      float delay = competitionWinClip == null
        ? 0f
        : competitionWinClip.length;

      if (delay > 0f)
      {
        yield return new WaitForSeconds(delay);
      }

      Destroy(gameObject);
    }

    private void OnDestroy()
    {
      if (input != null)
      {
        input.Workout.Disable();
        input.Dispose();
      }
    }
  }
}
