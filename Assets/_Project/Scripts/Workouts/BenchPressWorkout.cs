using System;
using TMPro;
using UnityEngine;

namespace IronGrind.Workouts
{
    public class BenchPressWorkout : MonoBehaviour
    {
        [SerializeField] private TMP_Text instructionsText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text repsText;
        [SerializeField] private GameObject returnButton;
        [SerializeField] private float workoutDuration = 20f;

        private IronGrindInput input;
        private GameFlow gameFlow;
        private Guid attemptId;

        private float timeRemaining;
        private int reps;
        private int firstKey;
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
            firstKey = 0;
            workoutActive = true;

            instructionsText.text = "Alternate A and D";
            returnButton.SetActive(false);

            input.Workout.Enable();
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
            if (firstKey == 0)
            {
                firstKey = pressedKey;
                return;
            }

            if (pressedKey != firstKey)
            {
                reps++;
                firstKey = 0;
            }
        }

        private void EndWorkout()
        {
            workoutActive = false;
            timeRemaining = 0f;

            input.Workout.Disable();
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