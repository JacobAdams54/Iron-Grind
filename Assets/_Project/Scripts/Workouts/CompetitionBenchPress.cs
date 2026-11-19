using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using IronGrind.Saving;
using System;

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

    [Header("Competition")]
    [SerializeField] private float duration = 20f;
    [SerializeField] private int basePressesPerRep = 20;
    [SerializeField] private int firstPlaceReps = 4;
    [SerializeField] private int secondPlaceReps = 3;
    [SerializeField] private int thirdPlaceReps = 2;
    [SerializeField] private int firstPlacePrize = 50;
    [SerializeField] private int secondPlacePrize = 25;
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
    private Action<int> finalNextEvent;
    private int resultPlace;


    private void Awake()
    {
      input = new IronGrindInput();
    }

    public void Begin(GameFlow flow, int recommendedStrength, Action<int> onFinalNextEvent = null)
    {
      gameFlow = flow;
      finalNextEvent = onFinalNextEvent;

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
      repsText.text = $"Reps: {reps} | 2nd place: {secondPlaceReps}";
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
        workoutAnimationImage.sprite = showingRaisedFrame ? raisedFrame : loweredFrame;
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

      resultPlace = reps >= firstPlaceReps ? 1 :
        reps >= secondPlaceReps ? 2 :
        reps >= thirdPlaceReps ? 3 : 4;

      // In the Final, show the event result and continue to treadmill.
      // The overall win or loss is determined after both events.
      if (finalNextEvent != null)
      {
        string placeName = resultPlace == 1 ? "1st" :
          resultPlace == 2 ? "2nd" :
          resultPlace == 3 ? "3rd" : "4th or lower";

        instructionsText.text =
          $"Bench press: {placeName} place\n" +
          $"Reps: {reps}\n" +
          "Next: Treadmill";

        returnButtonText.text = "NEXT EVENT";
        returnButton.SetActive(true);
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

        instructionsText.text =
          $"You placed {(resultPlace == 1 ? "1st" : "2nd")}!\n" +
          $"Reps: {reps}\n" +
          $"Prize: ${prize}";

        returnButtonText.text = "CONTINUE";
      }
      else
      {
        SaveSystem.Delete();

        string placeName = resultPlace == 3
          ? "3rd"
          : "4th or lower";

        instructionsText.text =
          $"You placed {placeName} with {reps} reps.\n" +
          "You're too broke to continue.";

        returnButtonText.text = "RESTART";
      }

      returnButton.SetActive(true);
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
        Destroy(gameObject);
        return;
      }

      SaveSystem.Delete();
      SceneManager.LoadScene(menuSceneName);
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
