using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
    public class BenchPressWorkout : MonoBehaviour
    {
        [SerializeField] private TMP_Text instructionsText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text repsText;
        [SerializeField] private GameObject returnButton; [SerializeField] private Image aKeyImage;
        [SerializeField] private Image dKeyImage;
        [SerializeField] private float workoutDuration = 20f;
        [SerializeField] private Color normalKeyColor = Color.white;
        [SerializeField] private Color pressedKeyColor = Color.green;
        [SerializeField] private Color expectedKeyColor = Color.yellow;
        [SerializeField] private Color disabledKeyColor = Color.gray;
        [SerializeField] private Image repProgressFill;
        [SerializeField] private int correctPressesPerRep = 10;


        private IronGrindInput input;
        private GameFlow gameFlow;
        private Guid attemptId;

        private float timeRemaining;
        private int reps;
        private int progressSteps;
        private int expectedKey;
        private bool workoutActive;

        private void Awake()
        {
            input = new IronGrindInput();
        }

        public void Begin(GameFlow flow, Guid id)
        {
            gameFlow = flow;
            attemptId = id;

            timeRemaining = workoutDuration;
            reps = 0;
            progressSteps = 0;
            expectedKey = -1;
            workoutActive = true;

            returnButton.SetActive(false);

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

            if (input.Workout.LeftPress.WasPressedThisFrame())
            {
                HandlePress(-1);
            }

            if (input.Workout.RightPress.WasPressedThisFrame())
            {
                HandlePress(1);
            }

            UpdateDisplay();
        }

        private void HandlePress(int pressedKey)
        {
            if (pressedKey == expectedKey)
            {
                progressSteps++;

                expectedKey = expectedKey == -1 ? 1 : -1;

                if (progressSteps >= correctPressesPerRep)
                {
                    reps++;
                    progressSteps = 0;
                    expectedKey = -1;
                }
            }
            else
            {
                progressSteps = Mathf.Max(0, progressSteps - 1);
            }

            UpdateProgressBar();
            UpdateKeyVisuals();
        }

        private void UpdateProgressBar()
        {
            repProgressFill.fillAmount =
              (float)progressSteps / correctPressesPerRep;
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

        private void EndWorkout()
        {
            workoutActive = false;
            timeRemaining = 0f;

            input.Workout.Disable();

            aKeyImage.color = disabledKeyColor;
            dKeyImage.color = disabledKeyColor;

            gameFlow.FinishWorkout(attemptId);

            instructionsText.text = "Workout complete!";
            returnButton.SetActive(true);

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            timeText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}";
            repsText.text = $"Reps: {reps}";
        }

        public void ReturnToGym()
        {
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            input.Workout.Disable();
            input.Dispose();
        }
    }
}