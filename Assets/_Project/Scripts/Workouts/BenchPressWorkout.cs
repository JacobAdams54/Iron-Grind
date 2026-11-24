using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
    public class BenchPressWorkout : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject difficultyPanel;
        [SerializeField] private GameObject workoutPanel;
        [SerializeField] private GameObject returnButton;

        [Header("Text")]
        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private TMP_Text instructionsText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text repsText;

        [Header("Progress Bar")]
        [SerializeField] private Image repProgressFill;

        [Header("Key Visuals")]
        [SerializeField] private Image aKeyImage;
        [SerializeField] private Image dKeyImage;
        [SerializeField] private Color normalKeyColor = Color.white;
        [SerializeField] private Color expectedKeyColor = Color.yellow;
        [SerializeField] private Color disabledKeyColor = Color.gray;
        [SerializeField] private GameObject inputPrompts;
        [SerializeField] private GameObject repProgressBar;

        [Header("Workout Settings")]
        [SerializeField] private float workoutDuration = 20f;
        private int targetReps;

        [Header("Workout Animation")]
        [SerializeField] private Image workoutAnimationImage;
        [SerializeField] private Sprite loweredFrame;
        [SerializeField] private Sprite raisedFrame;

        [Header("Mid Form Animation")]
        [SerializeField] private Sprite midLoweredFrame;
        [SerializeField] private Sprite midRaisedFrame;

        [Header("Final Form Animation")]
        [SerializeField] private Sprite finalLoweredFrame;
        [SerializeField] private Sprite finalRaisedFrame;

        [Header("Audio")]
        [SerializeField] private AudioSource workoutAudioSource;
        [SerializeField] private AudioClip workoutSuccessClip;

        private IronGrindInput input;
        private GameFlow gameFlow;
        private Guid attemptId;

        private WorkoutDifficulty selectedDifficulty;
        private int requiredPressesPerRep;

        private float timeRemaining;
        private int reps;
        private int progressSteps;
        private int expectedKey;

        private int correctInputs;
        private int incorrectInputs;

        private bool workoutStarted;
        private bool workoutActive;
        private bool showingSecondFrame;
        private Sprite selectedLoweredFrame;
        private Sprite selectedRaisedFrame;

        private void Awake()
        {
            input = new IronGrindInput();
        }

        public void Begin(GameFlow flow, Guid id)
        {
            gameFlow = flow;
            attemptId = id;
            SelectWorkoutAnimationFrames();

            reps = 0;
            progressSteps = 0;
            correctInputs = 0;
            incorrectInputs = 0;

            showingSecondFrame = false;
            UpdateWorkoutAnimation();

            workoutStarted = false;
            workoutActive = false;

            input.Workout.Disable();

            difficultyPanel.SetActive(true);
            workoutPanel.SetActive(false);
            returnButton.SetActive(false);
        }

        public void SelectLight()
        {
            StartSelectedWorkout(WorkoutDifficulty.Light, 10, 8);
        }

        public void SelectNormal()
        {
            StartSelectedWorkout(WorkoutDifficulty.Normal, 20, 5);
        }

        public void SelectHeavy()
        {
            StartSelectedWorkout(WorkoutDifficulty.Heavy, 40, 4);
        }

        private void StartSelectedWorkout(
          WorkoutDifficulty difficulty,
          int requiredPresses,
          int selectedTargetReps)
        {
            if (workoutStarted)
            {
                return;
            }

            workoutStarted = true;
            workoutActive = true;

            selectedDifficulty = difficulty;
            requiredPressesPerRep = requiredPresses;
            targetReps = selectedTargetReps;

            timeRemaining = workoutDuration;
            reps = 0;
            progressSteps = 0;
            correctInputs = 0;
            incorrectInputs = 0;

            showingSecondFrame = false;
            UpdateWorkoutAnimation();

            expectedKey = -1;

            difficultyPanel.SetActive(false);
            workoutPanel.SetActive(true);
            returnButton.SetActive(false);

            inputPrompts.SetActive(true);
            repProgressBar.SetActive(true);

            difficultyText.text =
              $"{selectedDifficulty} Bench Press";

            input.Workout.Enable();

            UpdateProgressBar();
            UpdateKeyVisuals();
            UpdateDisplay();
        }

        private void Update()
        {
            if (!workoutActive)
            {
                return;
            }

            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                EndWorkout();
                return;
            }

            bool aPressed =
              input.Workout.LeftPress.WasPressedThisFrame();

            bool dPressed =
              input.Workout.RightPress.WasPressedThisFrame();

            if (aPressed && dPressed)
            {
                HandlePress(0);
            }
            else if (aPressed)
            {
                HandlePress(-1);
            }
            else if (dPressed)
            {
                HandlePress(1);
            }

            UpdateDisplay();
        }

        private void HandlePress(int pressedKey)
        {
            if (showingSecondFrame)
            {
                showingSecondFrame = false;
            }

            if (pressedKey == expectedKey)
            {
                correctInputs++;
                progressSteps++;

                expectedKey = expectedKey == -1 ? 1 : -1;

                if (progressSteps >= requiredPressesPerRep)
                {
                    reps++;
                    progressSteps = 0;
                    expectedKey = -1;

                    showingSecondFrame = true;
                }
            }
            else
            {
                incorrectInputs++;
                progressSteps = Mathf.Max(0, progressSteps - 1);
            }

            UpdateWorkoutAnimation();
            UpdateProgressBar();
            UpdateKeyVisuals();
            UpdateDisplay();
        }

        private void UpdateProgressBar()
        {
            if (requiredPressesPerRep <= 0)
            {
                repProgressFill.fillAmount = 0f;
                return;
            }

            repProgressFill.fillAmount =
              (float)progressSteps / requiredPressesPerRep;
        }

        private void UpdateKeyVisuals()
        {
            if (expectedKey == -1)
            {
                aKeyImage.color = expectedKeyColor;
                dKeyImage.color = normalKeyColor;
                instructionsText.text = "Press A";
            }
            else
            {
                aKeyImage.color = normalKeyColor;
                dKeyImage.color = expectedKeyColor;
                instructionsText.text = "Press D";
            }
        }

        private void UpdateDisplay()
        {
            timeText.text =
              $"Time: {Mathf.CeilToInt(timeRemaining)}";

            repsText.text =
              $"Reps: {reps} / {targetReps}";
        }

        private void UpdateWorkoutAnimation()
        {
            if (workoutAnimationImage == null)
            {
                return;
            }

            workoutAnimationImage.sprite =
              showingSecondFrame
                ? selectedRaisedFrame
                : selectedLoweredFrame;
        }

        private void SelectWorkoutAnimationFrames()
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

        private void EndWorkout()
        {
            if (!workoutActive)
            {
                return;
            }

            workoutActive = false;
            timeRemaining = 0f;

            showingSecondFrame = false;
            UpdateWorkoutAnimation();

            input.Workout.Disable();

            bool succeeded = reps >= targetReps;
            float accuracy = CalculateAccuracy();
            string grade = CalculateGrade(accuracy);

            bool accepted = gameFlow.FinishWorkout(
              attemptId,
              succeeded,
              selectedDifficulty);

            if (accepted)
            {
                int energySpent =
                    gameFlow.GetWorkoutEnergyCost(
                        ExerciseType.BenchPress);

                if (succeeded && workoutAudioSource != null &&
                    workoutSuccessClip != null)
                {
                    workoutAudioSource.PlayOneShot(workoutSuccessClip);
                }

                string result = succeeded
                    ? "Goal reached!"
                    : "Goal missed.";

                instructionsText.text =
                    $"{result}\n" +
                    $"Performance: {reps} reps | " +
                    $"Grade {grade} | Accuracy {accuracy:P0}\n" +
                    $"Stat Gain: {gameFlow.LastRewardMessage}\n" +
                    $"Energy Spent: {energySpent}\n" +
                    $"Energy Remaining: " +
                    $"{gameFlow.CurrentEnergy}/{gameFlow.MaximumEnergy}";
            }
            else
            {
                instructionsText.text =
                    "Workout result rejected.";
            }

            aKeyImage.color = disabledKeyColor;
            dKeyImage.color = disabledKeyColor;

            inputPrompts.SetActive(false);
            repProgressBar.SetActive(false);

            returnButton.SetActive(true);
            UpdateProgressBar();
            UpdateDisplay();

            Debug.Log(
              $"{selectedDifficulty} Bench Press finished. " +
              $"Success: {succeeded}, Grade: {grade}, " +
              $"Correct: {correctInputs}, Incorrect: {incorrectInputs}");
        }

        private float CalculateAccuracy()
        {
            int totalInputs = correctInputs + incorrectInputs;

            if (totalInputs == 0)
            {
                return 0f;
            }

            return (float)correctInputs / totalInputs;
        }

        private string CalculateGrade(float accuracy)
        {
            int sRankReps =
              Mathf.CeilToInt(targetReps * 1.5f);

            if (reps >= sRankReps && accuracy >= 0.95f)
            {
                return "S";
            }

            if (reps >= targetReps && accuracy >= 0.90f)
            {
                return "A";
            }

            if (reps >= targetReps)
            {
                return "B";
            }

            if (reps >= 1)
            {
                return "C";
            }

            return "F";
        }

        public void ReturnToGym()
        {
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