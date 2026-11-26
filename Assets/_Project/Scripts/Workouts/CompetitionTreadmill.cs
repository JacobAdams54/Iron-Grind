using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using IronGrind.Saving;
using IronGrind.UI;

namespace IronGrind.Workouts
{
  public class CompetitionTreadmill : MonoBehaviour
  {
    [Header("UI")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text instructionsText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text hitsText;
    [SerializeField] private GameObject returnButton;
    [SerializeField] private TMP_Text returnButtonText;
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text standingsText;
    [SerializeField] private TMP_Text resultsSummaryText;

    [Header("Audio")]
    [SerializeField] private AudioSource competitionAudioSource;
    [SerializeField] private AudioClip competitionWinClip;
    [SerializeField] private AudioClip competitionLossClip;
    [SerializeField] private AudioClip finalVictoryClip;

    [Header("Pointer Bar")]
    [SerializeField] private RectTransform pointer;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private RectTransform safeZone;

    [Header("Difficulty (set by your Speed)")]
    [SerializeField] private float baseSpeed = 750f;
    [SerializeField] private float baseZoneWidth = 50f;
    [SerializeField] private float minimumZoneWidth = 25f;
    // The zone is never wider than this share of the pointer's travel.
    [SerializeField] private float maximumZoneFraction = 0.25f;
    [SerializeField] private float easiestDifficulty = 0.7f;
    [SerializeField] private float hardestDifficulty = 1.6f;

    [Header("Competition")]
    [SerializeField] private float duration = 15f;
    [SerializeField] private int firstPlacePrize = 60;
    [SerializeField] private int secondPlacePrize = 40;
    [SerializeField] private string menuSceneName = "MainMenu";

    [Header("Player Form Animation")]
    [SerializeField] private Image playerFormImage;
    [SerializeField] private Sprite baseFormFrame1;
    [SerializeField] private Sprite baseFormFrame2;
    [SerializeField] private float animationFrameDuration = 0.25f;

    [Header("Mid Form Animation")]
    [SerializeField] private Sprite midFormFrame1;
    [SerializeField] private Sprite midFormFrame2;

    [Header("Final Form Animation")]
    [SerializeField] private Sprite finalFormFrame1;
    [SerializeField] private Sprite finalFormFrame2;

    private GameFlow gameFlow;
    private Vector3 targetPosition;
    private float moveSpeed;
    private float timeLeft;
    private int hits;
    private float animationTimer;
    private bool active;
    private bool showingSecondAnimationFrame;
    private bool won;
    private bool resultHandled;
    private int finalBenchPlace;
    private Sprite selectedFormFrame1;
    private Sprite selectedFormFrame2;
    private readonly int[] rivalScores = new int[3];

    private const int Rival1Minimum = 11;
    private const int Rival1Maximum = 15;
    private const int Rival2Minimum = 15;
    private const int Rival2Maximum = 19;
    private const int Rival3Minimum = 19;
    private const int Rival3Maximum = 23;

    public void Begin(GameFlow flow, int recommendedSpeed, int benchPlace = 0)
    {
      gameFlow = flow;
      finalBenchPlace = benchPlace;
      SelectPlayerFormFrames();
      ResetPlayerFormAnimation();

      // Below the recommendation = harder (difficulty above 1).
      float difficulty = Mathf.Clamp(
        (float)recommendedSpeed / Mathf.Max(1, gameFlow.Speed),
        easiestDifficulty,
        hardestDifficulty);

      moveSpeed = baseSpeed * difficulty;

      // How far the pointer travels, in the zone's own units.
      float travel =
        Mathf.Abs(pointB.position.x - pointA.position.x) /
        safeZone.lossyScale.x;

      // The cap wins if it conflicts with the minimum.
      float zoneWidth = Mathf.Min(
        Mathf.Max(baseZoneWidth / difficulty, minimumZoneWidth),
        travel * maximumZoneFraction);

      safeZone.SetSizeWithCurrentAnchors(
        RectTransform.Axis.Horizontal, zoneWidth);

      PlaceSafeZone();

      timeLeft = duration;
      hits = 0;
      won = false;
      resultHandled = false;
      rivalScores[0] = 0;
      rivalScores[1] = 0;
      rivalScores[2] = 0;
      if (resultsPanel != null) resultsPanel.SetActive(false);

      pointer.position = pointA.position;
      targetPosition = pointB.position;

      titleText.text = finalBenchPlace == 0
        ? "LOCAL COMPETITION" : "FINAL: TREADMILL";
      instructionsText.text =
        "Press SPACE when the pointer is in the green zone.\n" +
        "Score as many hits as you can.";

      returnButton.SetActive(false);
      UpdateTimeText();
      UpdateHitsText();

      active = true;
    }

    private void SelectPlayerFormFrames()
    {
      selectedFormFrame1 = baseFormFrame1;
      selectedFormFrame2 = baseFormFrame2;

      if (gameFlow.CurrentForm == PlayerForm.Final)
      {
        if (finalFormFrame1 != null && finalFormFrame2 != null)
        {
          selectedFormFrame1 = finalFormFrame1;
          selectedFormFrame2 = finalFormFrame2;
        }
      }
      else if (gameFlow.CurrentForm == PlayerForm.Mid)
      {
        if (midFormFrame1 != null && midFormFrame2 != null)
        {
          selectedFormFrame1 = midFormFrame1;
          selectedFormFrame2 = midFormFrame2;
        }
      }
    }

    private void ResetPlayerFormAnimation()
    {
      animationTimer = 0f;
      showingSecondAnimationFrame = false;
      RefreshPlayerFormImage();
    }

    private void UpdatePlayerFormAnimation()
    {
      if (playerFormImage == null || animationFrameDuration <= 0f)
      {
        return;
      }

      animationTimer += Time.deltaTime;

      if (animationTimer >= animationFrameDuration)
      {
        animationTimer -= animationFrameDuration;
        showingSecondAnimationFrame = !showingSecondAnimationFrame;
        RefreshPlayerFormImage();
      }
    }

    private void RefreshPlayerFormImage()
    {
      if (playerFormImage != null)
      {
        playerFormImage.sprite = showingSecondAnimationFrame
          ? selectedFormFrame2
          : selectedFormFrame1;
      }
    }

    private void Update()
    {
      if (!active)
      {
        return;
      }

      timeLeft -= Time.deltaTime;

      if (timeLeft <= 0f)
      {
        EndCompetition();
        return;
      }

      UpdatePlayerFormAnimation();
      UpdateTimeText();
      MovePointer();

      if (Keyboard.current.spaceKey.wasPressedThisFrame)
      {
        CheckHit();
      }
    }

    private void MovePointer()
    {
      pointer.position = Vector3.MoveTowards(
        pointer.position, targetPosition, moveSpeed * Time.deltaTime);

      if (Vector3.Distance(pointer.position, pointA.position) < 0.1f)
      {
        targetPosition = pointB.position;
      }
      else if (Vector3.Distance(pointer.position, pointB.position) < 0.1f)
      {
        targetPosition = pointA.position;
      }
    }

    private void CheckHit()
    {
      if (RectTransformUtility.RectangleContainsScreenPoint(
            safeZone, pointer.position, null))
      {
        hits++;
        UpdateHitsText();
        PlaceSafeZone();
      }
    }

    // Moves the zone to a random spot, keeping all of it between
    // Pointer A and Pointer B so it can't hang off the bar.
    private void PlaceSafeZone()
    {
      float halfZone =
        safeZone.rect.width * safeZone.lossyScale.x / 2f;

      float left =
        Mathf.Min(pointA.position.x, pointB.position.x) + halfZone;

      float right =
        Mathf.Max(pointA.position.x, pointB.position.x) - halfZone;

      Vector3 position = safeZone.position;

      position.x = left < right
        ? Random.Range(left, right)
        : (left + right) / 2f;

      safeZone.position = position;
    }

    private void EndCompetition()
    {
      if (!active) return;
      active = false;
      timeLeft = 0f;
      UpdateTimeText();

      rivalScores[0] =
        Random.Range(Rival1Minimum, Rival1Maximum);
      rivalScores[1] =
        Random.Range(Rival2Minimum, Rival2Maximum);
      rivalScores[2] =
        Random.Range(Rival3Minimum, Rival3Maximum);

      int[] scores = { hits, rivalScores[0], rivalScores[1], rivalScores[2] };
      int[] placements = gameFlow.CalculatePlacements(scores);
      int place = placements[0];

      if (finalBenchPlace != 0)
      {
        ShowFinalResult(scores);
        return;
      }

      won = place <= 2;

      if (won)
      {
        int prize = place == 1 ? firstPlacePrize : secondPlacePrize;
        gameFlow.WinCompetition(prize);
        PlayCompetitionClip(competitionWinClip);

        if (standingsText != null)
        {
          standingsText.text = BuildOrderedStandings(scores, placements, "HITS");
        }

        if (resultsSummaryText != null)
        {
          resultsSummaryText.text =
            $"YOU PLACED {PlaceName(place).ToUpperInvariant()}\n" +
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
          standingsText.text = BuildOrderedStandings(scores, placements, "HITS");
        }

        if (resultsSummaryText != null)
        {
          resultsSummaryText.text =
            $"YOU PLACED {PlaceName(place).ToUpperInvariant()}\n" +
            "PRIZE: $0";
        }

        returnButtonText.text = "RESTART";
      }

      returnButton.SetActive(true);
      if (resultsPanel != null) resultsPanel.SetActive(true);
    }

    private void ShowFinalResult(int[] treadmillScores)
    {
      int[] finalTreadmillScores;
      int[] treadmillPlacements;
      int[] combinedPoints;
      int[] overallPlacements;
      int prize;
      int place = gameFlow.FinishFinalCompetition(
        hits, rivalScores,
        out finalTreadmillScores,
        out treadmillPlacements,
        out combinedPoints,
        out overallPlacements,
        out prize);

      if (place == 0)
      {
        Debug.LogError("Final competition result rejected.");
        if (standingsText != null)
        {
          standingsText.text = "COMPETITION RESULT COULD NOT BE APPLIED.";
        }
        if (resultsSummaryText != null)
        {
          resultsSummaryText.text = "RESTART";
        }
        returnButtonText.text = "RESTART";
        returnButton.SetActive(true);
        if (resultsPanel != null) resultsPanel.SetActive(true);
        return;
      }

      won = place == 1;
      AudioClip finalClip = won
        ? (finalVictoryClip != null ? finalVictoryClip : competitionWinClip)
        : competitionLossClip;
      PlayCompetitionClip(finalClip);
      int[] benchScores = gameFlow.FinalBenchScores;

      if (standingsText != null)
      {
        standingsText.text =
          BuildOrderedOverallStandings(combinedPoints, overallPlacements);
      }

      if (resultsSummaryText != null)
      {
        int resultPrize = won ? prize : 0;
        string outcome = won ? "FINAL VICTORY!" : "FINAL LOSS";
        resultsSummaryText.text =
          $"{outcome}\n" +
          $"YOU PLACED {PlaceName(place).ToUpperInvariant()}\n" +
          $"YOU: {benchScores[0]} REPS / {finalTreadmillScores[0]} HITS\n" +
          $"PRIZE: ${resultPrize:N0}";
      }

      returnButtonText.text = won ? "CONTINUE" : "RESTART";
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

    private string BuildOrderedOverallStandings(
      int[] combinedPoints, int[] overallPlacements)
    {
      string result = "";

      for (int place = 1; place <= 4; place++)
      {
        for (int competitor = 0; competitor < 4; competitor++)
        {
          if (overallPlacements[competitor] != place) continue;

          if (result.Length > 0) result += "\n";
          result +=
            $"{PlaceName(place)}  {CompetitorName(competitor)}  -  " +
            $"{combinedPoints[competitor]} POINTS";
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

    private void UpdateTimeText()
    {
      timeText.text = $"Time: {Mathf.CeilToInt(timeLeft)}";
    }

    private void UpdateHitsText()
    {
      hitsText.text = $"Hits: {hits}";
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
      AudioClip winClip = finalBenchPlace != 0
        ? (finalVictoryClip != null ? finalVictoryClip : competitionWinClip)
        : competitionWinClip;

      float delay = winClip == null ? 0f : winClip.length;

      if (delay > 0f)
      {
        yield return new WaitForSeconds(delay);
      }

      Destroy(gameObject);
    }

    public void OnResultButtonClicked()
    {
      if (active || resultHandled) return;
      resultHandled = true;
      returnButton.SetActive(false);

      if (won)
      {
          if (finalBenchPlace != 0 && gameFlow.GameWon)
          {
            GameEndUI endUI = FindFirstObjectByType<GameEndUI>();

            if (endUI != null)
            {
              endUI.ShowWinScreen();
            }
            else
            {
              Debug.LogError("GameEndUI was not found in the scene.");
            }
          }

          StartCoroutine(DestroyAfterWinSound());
          return;
      }
      

      SaveSystem.Delete();
      StartCoroutine(RestartAfterLossSound());
    }
  }
}
