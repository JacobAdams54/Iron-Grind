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

        [Header("Workout Settings")]
        [SerializeField] private float workoutDuration = 20f;
        [SerializeField] private int targetReps = 2;

        private IronGrindInput input;
        private GameFlow gameFlow;
        private Guid attemptId;

        private WorkoutDifficulty selectedDifficulty;
        private int pairsPerRep;
        private int requiredPressesPerRep;

        private float timeRemaining;
        private int reps;
        private int progressSteps;
        private int expectedKey;

        private int correctInputs;
        private int incorrectInputs;

        private bool workoutStarted;
        private bool workoutActive;

        private void Awake()
        {
            input = new IronGrindInput();
        }

        public void Begin(GameFlow flow, Guid id)
        {
            gameFlow = flow;
            attemptId = id;

            reps = 0;
            progressSteps = 0;
            correctInputs = 0;
            incorrectInputs = 0;

            workoutStarted = false;
            workoutActive = false;

            input.Workout.Disable();

            difficultyPanel.SetActive(true);
            workoutPanel.SetActive(false);
            returnButton.SetActive(false);
        }

        public void SelectLight()
        {
            StartSelectedWorkout(WorkoutDifficulty.Light, 5);
        }

        public void SelectNormal()
        {
            StartSelectedWorkout(WorkoutDifficulty.Normal, 10);
        }

        public void SelectHeavy()
        {
            StartSelectedWorkout(WorkoutDifficulty.Heavy, 20);
        }

        private void StartSelectedWorkout(
          WorkoutDifficulty difficulty,
          int selectedPairsPerRep)
        {
            if (workoutStarted)
            {
                return;
            }

            workoutStarted = true;
            workoutActive = true;

            selectedDifficulty = difficulty;
            pairsPerRep = selectedPairsPerRep;

            // Each pair contains two inputs: A and D.
            requiredPressesPerRep = pairsPerRep * 2;

            timeRemaining = workoutDuration;
            reps = 0;
            progressSteps = 0;
            correctInputs = 0;
            incorrectInputs = 0;

            // Every rep must begin with A.
            expectedKey = -1;

            difficultyPanel.SetActive(false);
            workoutPanel.SetActive(true);
            returnButton.SetActive(false);

            difficultyText.text =
              $"{selectedDifficulty} Bench Press - {pairsPerRep} pairs per rep";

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

            // Pressing both simultaneously counts as incorrect.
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
            if (pressedKey == expectedKey)
            {
                correctInputs++;
                progressSteps++;

                // Alternate between A and D.
                expectedKey = expectedKey == -1 ? 1 : -1;

                if (progressSteps >= requiredPressesPerRep)
                {
                    reps++;
                    progressSteps = 0;

                    // Every new rep begins with A.
                    expectedKey = -1;
                }
            }
            else
            {
                incorrectInputs++;

                // A wrong input reduces progress but does not
                // change which key is expected.
                progressSteps = Mathf.Max(0, progressSteps - 1);
            }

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

        private void EndWorkout()
        {
            if (!workoutActive)
            {
                return;
            }

            workoutActive = false;
            timeRemaining = 0f;

            input.Workout.Disable();

            bool succeeded = reps >= targetReps;
            float accuracy = CalculateAccuracy();
            string grade = CalculateGrade(accuracy);

            // This ends the attempt but does not award stats yet.
            bool accepted = gameFlow.FinishWorkout(attemptId);

            if (accepted)
            {
                string result = succeeded
                  ? "Goal reached!"
                  : "Goal missed.";

                instructionsText.text =
                  $"{result}\nGrade: {grade}\nAccuracy: {accuracy:P0}";
            }
            else
            {
                instructionsText.text = "Workout result rejected.";
            }

            aKeyImage.color = disabledKeyColor;
            dKeyImage.color = disabledKeyColor;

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
            // Do not call FinishWorkout here.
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