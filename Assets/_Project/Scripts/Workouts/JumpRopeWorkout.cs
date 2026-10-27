using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
    public class JumpRopeWorkout : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text jumpsText;
        [SerializeField] private TMP_Text missesText;
        [SerializeField] private TMP_Text instructionsText;
        [SerializeField] private GameObject returnButton;

        [Header("Timing Circle")]
        [SerializeField] private RectTransform ropePivot;
        [SerializeField] private Image targetWindow;

        [Header("Timing")]
        [SerializeField] private float workoutDuration = 20f;
        [SerializeField] private float cycleDuration = 1.2f;
        [SerializeField] private float timingWindowDuration = 0.3f;

        [Header("Feedback Colors")]
        [SerializeField] private Color normalWindowColor = Color.green;
        [SerializeField] private Color successWindowColor = Color.cyan;
        [SerializeField] private Color missedWindowColor = Color.red;
        [SerializeField] private Color disabledWindowColor = Color.gray;

        [Header("Workout Animation")]
        [SerializeField] private Image workoutAnimationImage;
        [SerializeField] private Sprite jumpRopeFrame1;
        [SerializeField] private Sprite jumpRopeFrame2;


        private IronGrindInput input;
        private GameFlow gameFlow;
        private Guid attemptId;

        private float timeRemaining;
        private float cycleTimer;

        private int successfulJumps;
        private int misses;

        private bool attemptUsedThisCycle;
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
            cycleTimer = 0f;

            RefreshWorkoutAnimation(0f);

            successfulJumps = 0;
            misses = 0;

            attemptUsedThisCycle = false;
            workoutActive = true;

            ropePivot.localRotation = Quaternion.identity;
            targetWindow.color = normalWindowColor;

            instructionsText.text =
              "Press SPACE when the marker enters the green zone";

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

            UpdateCycle();

            if (input.Workout.Jump.WasPressedThisFrame())
            {
                HandleJumpAttempt();
            }

            UpdateDisplay();
        }

        private void UpdateCycle()
        {
            cycleTimer += Time.deltaTime;

            if (cycleTimer >= cycleDuration)
            {
                cycleTimer -= cycleDuration;
                attemptUsedThisCycle = false;
                targetWindow.color = normalWindowColor;
            }

            float cycleProgress =
              cycleTimer / cycleDuration;

            RefreshWorkoutAnimation(cycleProgress);

            ropePivot.localEulerAngles =
              new Vector3(
                0f,
                0f,
                -cycleProgress * 360f);
        }

        private void HandleJumpAttempt()
        {
            if (attemptUsedThisCycle)
            {
                return;
            }

            attemptUsedThisCycle = true;

            if (IsInsideTimingWindow())
            {
                successfulJumps++;
                targetWindow.color = successWindowColor;
            }
            else
            {
                misses++;
                targetWindow.color = missedWindowColor;
            }

            UpdateDisplay();
        }

        private bool IsInsideTimingWindow()
        {
            float cycleProgress =
              cycleTimer / cycleDuration;

            float halfWindow =
              timingWindowDuration /
              cycleDuration /
              2f;

            float windowStart = 0.5f - halfWindow;
            float windowEnd = 0.5f + halfWindow;

            return cycleProgress >= windowStart &&
                   cycleProgress <= windowEnd;
        }

        private void EndWorkout()
        {
            if (!workoutActive)
            {
                return;
            }

            workoutActive = false;
            RefreshWorkoutAnimation(0f);
            timeRemaining = 0f;

            input.Workout.Disable();

            bool accepted =
              gameFlow.FinishWorkout(attemptId);

            if (accepted)
            {
                instructionsText.text =
                  $"Workout complete! Successful jumps: " +
                  $"{successfulJumps}";
            }
            else
            {
                instructionsText.text =
                  "Workout result rejected.";
            }

            targetWindow.color = disabledWindowColor;
            returnButton.SetActive(true);

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            timeText.text =
              $"Time: {Mathf.CeilToInt(timeRemaining)}";

            jumpsText.text =
              $"Jumps: {successfulJumps}";

            missesText.text =
              $"Misses: {misses}";
        }

        private void RefreshWorkoutAnimation(float cycleProgress)
        {
            if (workoutAnimationImage == null)
            {
                return;
            }

            workoutAnimationImage.sprite =
              cycleProgress < 0.5f
                ? jumpRopeFrame1
                : jumpRopeFrame2;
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