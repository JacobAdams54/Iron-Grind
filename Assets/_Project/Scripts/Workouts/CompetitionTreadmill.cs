using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using IronGrind.Saving;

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
    [SerializeField] private int firstPlacePrize = 50;
    [SerializeField] private int secondPlacePrize = 25;
    [SerializeField] private string menuSceneName = "MainMenu";

    private GameFlow gameFlow;
    private Vector3 targetPosition;
    private float moveSpeed;
    private float timeLeft;
    private int hits;
    private bool active;
    private bool won;
    private bool resultHandled;
    private int finalBenchPlace;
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

        instructionsText.text =
          BuildResultText(scores, placements, "Hits") +
          $"\nPrize: ${prize}";

        returnButtonText.text = "CONTINUE";
      }
      else
      {
        // A loss is final the moment it happens, even if the player
        // closes the game before pressing Restart.
        SaveSystem.Delete();

        instructionsText.text =
          BuildResultText(scores, placements, "Hits") +
          "\nYou're too broke to continue.";

        returnButtonText.text = "RESTART";
      }

      returnButton.SetActive(true);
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
        instructionsText.text = "Competition result could not be applied.";
        returnButtonText.text = "RESTART";
        returnButton.SetActive(true);
        return;
      }

      won = place <= 2;
      int[] benchScores = gameFlow.FinalBenchScores;
      int[] benchPlacements =
        gameFlow.CalculatePlacements(benchScores);
      int[] benchPoints = gameFlow.FinalBenchPoints;
      instructionsText.text =
        "BENCH PRESS\n" +
        BuildResultText(
          benchScores,
          benchPlacements,
          benchPoints,
          "Reps") +
        "\nTREADMILL\n" +
        BuildResultText(finalTreadmillScores, treadmillPlacements, "Hits") +
        "\nTOTAL POINTS\n" +
        $"Player: {combinedPoints[0]} - {PlaceName(overallPlacements[0])}\n" +
        $"Rival 1: {combinedPoints[1]} - {PlaceName(overallPlacements[1])}\n" +
        $"Rival 2: {combinedPoints[2]} - {PlaceName(overallPlacements[2])}\n" +
        $"Rival 3: {combinedPoints[3]} - {PlaceName(overallPlacements[3])}\n" +
        (won ? $"You won the Final! Prize: ${prize:N0}"
             : "You're too broke to continue.");

      returnButtonText.text = won ? "CONTINUE" : "RESTART";
      returnButton.SetActive(true);
    }

    private string BuildResultText(
      int[] scores,
      int[] placements,
      string scoreName)
    {
      return
        $"Player: {scores[0]} {scoreName} - {PlaceName(placements[0])}\n" +
        $"Rival 1: {scores[1]} {scoreName} - {PlaceName(placements[1])}\n" +
        $"Rival 2: {scores[2]} {scoreName} - {PlaceName(placements[2])}\n" +
        $"Rival 3: {scores[3]} {scoreName} - {PlaceName(placements[3])}";
    }

    private string BuildResultText(
      int[] scores,
      int[] placements,
      int[] points,
      string scoreName)
    {
      return
        $"Player: {scores[0]} {scoreName} - {PlaceName(placements[0])} ({points[0]} pts)\n" +
        $"Rival 1: {scores[1]} {scoreName} - {PlaceName(placements[1])} ({points[1]} pts)\n" +
        $"Rival 2: {scores[2]} {scoreName} - {PlaceName(placements[2])} ({points[2]} pts)\n" +
        $"Rival 3: {scores[3]} {scoreName} - {PlaceName(placements[3])} ({points[3]} pts)";
    }

    private string PlaceName(int place)
    {
      switch (place)
      {
        case 1: return "1st";
        case 2: return "2nd";
        case 3: return "3rd";
        default: return "4th or lower";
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

    public void OnResultButtonClicked()
    {
      if (active || resultHandled) return;
      resultHandled = true;
      returnButton.SetActive(false);

      if (won)
      {
        Destroy(gameObject);
        return;
      }

      SaveSystem.Delete();
      SceneManager.LoadScene(menuSceneName);
    }
  }
}
