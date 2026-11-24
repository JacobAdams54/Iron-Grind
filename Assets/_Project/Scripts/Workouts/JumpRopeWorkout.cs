using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
    public class JumpRopeWorkout : MonoBehaviour
    {
        private enum WorkoutState
        {
            WaitingForStart,
            Active,
            Finished
        }

        [Header("UI")]
        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text jumpsText;
        [SerializeField] private TMP_Text missesText;
        [SerializeField] private TMP_Text instructionsText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private GameObject returnButton;

        [Header("Mouse Orbit UI")]
        [SerializeField] private RectTransform orbitArea;
        [SerializeField] private Image orbitTrackImage;
        [SerializeField] private RectTransform startZone;
        [SerializeField] private Image startFill;

        [Header("Custom Cursor")]
        [SerializeField] private RectTransform customCursor;
        [SerializeField] private Image customCursorImage;
        [SerializeField] private Color waitingCursorColor = Color.yellow;
        [SerializeField] private Color onTrackCursorColor = Color.cyan;
        [SerializeField] private Color offTrackCursorColor = Color.red;

        [Header("Workout Settings")]
        [SerializeField] private float workoutDuration = 12f;
        [SerializeField] private float startHoldDuration = 1f;
        [SerializeField, Min(1)] private int requiredSuccessfulJumps = 6;

        [Header("Orbit Settings")]
        [SerializeField] private float orbitRadius = 32f;
        [SerializeField] private float trackTolerance = 7f;
        [SerializeField] private float minimumOrbitDuration = 0.55f;
        [SerializeField] private float maximumOrbitDuration = 2.4f;
        [SerializeField] private float idealOrbitDuration = 1.2f;
        [SerializeField] private float perfectTimeTolerance = 0.18f;
        [SerializeField] private float offTrackGraceDuration = 0.25f;
        [SerializeField] private float reverseToleranceDegrees = 25f;
        [SerializeField] private float maximumAngleStep = 70f;
        [SerializeField] private float completionDegrees = 340f;
        [SerializeField] private float startAngleTolerance = 25f;

        [Header("Feedback")]
        [SerializeField] private float feedbackDuration = 0.45f;
        [SerializeField] private Color normalTrackColor = Color.gray;
        [SerializeField] private Color successTrackColor = Color.green;
        [SerializeField] private Color perfectTrackColor = Color.cyan;
        [SerializeField] private Color missedTrackColor = Color.red;
        [SerializeField] private Color disabledTrackColor = Color.gray;
        [SerializeField] private Color normalTextColor = Color.black;
        [SerializeField] private Color successTextColor = Color.green;
        [SerializeField] private Color perfectTextColor = Color.cyan;
        [SerializeField] private Color missedTextColor = Color.red;

        [Header("Workout Animation")]
        [SerializeField] private Image workoutAnimationImage;
        [SerializeField] private Sprite jumpRopeFrame1;
        [SerializeField] private Sprite jumpRopeFrame2;

        [Header("Mid Form Animation")]
        [SerializeField] private Sprite midJumpRopeFrame1;
        [SerializeField] private Sprite midJumpRopeFrame2;

        [Header("Final Form Animation")]
        [SerializeField] private Sprite finalJumpRopeFrame1;
        [SerializeField] private Sprite finalJumpRopeFrame2;

        [Header("Audio")]
        [SerializeField] private AudioSource workoutAudioSource;
        [SerializeField] private AudioClip workoutSuccessClip;

        private GameFlow gameFlow;
        private Guid attemptId;
        private WorkoutDifficulty selectedDifficulty;
        private WorkoutState state = WorkoutState.Finished;

        private float timeRemaining;
        private float startHoldTimer;
        private float orbitElapsed;
        private float offTrackTimer;
        private float orbitProgressDegrees;
        private float reverseDegrees;
        private float previousAngle;
        private float feedbackTimer;

        private int successfulJumps;
        private int misses;
        private bool hasPreviousAngle;
        private bool waitingForOrbitStart;
        private Sprite selectedJumpRopeFrame1;
        private Sprite selectedJumpRopeFrame2;

        public void Begin(GameFlow flow, Guid id)
        {
            gameFlow = flow;
            attemptId = id;
            SelectWorkoutAnimationFrames();
            selectedDifficulty =
                (WorkoutDifficulty)UnityEngine.Random.Range(0, 3);
            timeRemaining = workoutDuration;
            successfulJumps = 0;
            misses = 0;
            startHoldTimer = 0f;
            feedbackTimer = 0f;
            waitingForOrbitStart = false;
            state = WorkoutState.WaitingForStart;

            ResetOrbitValues();
            startFill.fillAmount = 0f;
            orbitTrackImage.color = normalTrackColor;
            feedbackText.color = normalTextColor;
            feedbackText.text = "PLACE CURSOR";
            difficultyText.text =
                $"Difficulty: {selectedDifficulty}";
            instructionsText.text =
                $"Hold inside START. Goal: {requiredSuccessfulJumps} successful jump(s).";
            returnButton.SetActive(false);

            Cursor.visible = false;
            customCursor.gameObject.SetActive(true);

            RefreshWorkoutAnimation(0f);
            UpdateDisplay();
        }

        private void Update()
        {
            UpdateCustomCursor();

            switch (state)
            {
                case WorkoutState.WaitingForStart:
                    UpdateStartCountdown();
                    break;

                case WorkoutState.Active:
                    UpdateActiveWorkout();
                    break;
            }
        }

        private void UpdateStartCountdown()
        {
            if (!IsPointerInsideCircle(startZone))
            {
                startHoldTimer = 0f;
                startFill.fillAmount = 0f;
                feedbackText.text = "PLACE CURSOR";
                return;
            }

            startHoldTimer += Time.deltaTime;
            startFill.fillAmount = Mathf.Clamp01(startHoldTimer / startHoldDuration);

            int secondsRemaining = Mathf.CeilToInt(startHoldDuration - startHoldTimer);
            feedbackText.text = Mathf.Max(1, secondsRemaining).ToString();

            if (startHoldTimer >= startHoldDuration)
            {
                StartActiveWorkout();
            }
        }

        private void StartActiveWorkout()
        {
            state = WorkoutState.Active;
            timeRemaining = workoutDuration;
            instructionsText.text =
                $"Trace clockwise circles. Goal: {requiredSuccessfulJumps} successful jump(s).";
            ShowFeedback("GO!", successTextColor, successTrackColor);

            if (TryGetPointerOrbitData(out float angle, out bool onTrack) && onTrack)
            {
                BeginOrbit(angle);
            }
            else
            {
                waitingForOrbitStart = true;
            }

            UpdateDisplay();
        }

        private void UpdateActiveWorkout()
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                EndWorkout();
                return;
            }

            UpdateFeedback();
            UpdateOrbit();
            UpdateDisplay();
        }

        private void UpdateOrbit()
        {
            if (!TryGetPointerOrbitData(out float angle, out bool onTrack))
            {
                RegisterMiss();
                return;
            }

            if (waitingForOrbitStart)
            {
                if (onTrack && IsNearStartAngle(angle))
                {
                    BeginOrbit(angle);
                }

                return;
            }

            orbitElapsed += Time.deltaTime;

            if (orbitElapsed > maximumOrbitDuration)
            {
                RegisterMiss();
                return;
            }

            if (!onTrack)
            {
                offTrackTimer += Time.deltaTime;

                if (offTrackTimer >= offTrackGraceDuration)
                {
                    RegisterMiss();
                }

                return;
            }

            offTrackTimer = 0f;

            if (!hasPreviousAngle)
            {
                previousAngle = angle;
                hasPreviousAngle = true;
                return;
            }

            float angleDelta = Mathf.DeltaAngle(previousAngle, angle);
            previousAngle = angle;

            if (Mathf.Abs(angleDelta) > maximumAngleStep)
            {
                RegisterMiss();
                return;
            }

            if (angleDelta < 0f)
            {
                reverseDegrees += -angleDelta;

                if (reverseDegrees >= reverseToleranceDegrees)
                {
                    RegisterMiss();
                }

                return;
            }

            orbitProgressDegrees += angleDelta;
            RefreshWorkoutAnimation(Mathf.Clamp01(orbitProgressDegrees / 360f));

            if (orbitProgressDegrees >= completionDegrees && IsNearStartAngle(angle))
            {
                CompleteOrbit(angle);
            }
        }

        private void CompleteOrbit(float currentAngle)
        {
            if (orbitElapsed < minimumOrbitDuration)
            {
                RegisterMiss();
                return;
            }

            successfulJumps++;
            bool perfect = Mathf.Abs(orbitElapsed - idealOrbitDuration) <= perfectTimeTolerance;

            ShowFeedback(
                perfect ? "PERFECT!" : "GOOD!",
                perfect ? perfectTextColor : successTextColor,
                perfect ? perfectTrackColor : successTrackColor);

            BeginOrbit(currentAngle);
        }

        private void RegisterMiss()
        {
            if (waitingForOrbitStart || state != WorkoutState.Active)
            {
                return;
            }

            misses++;
            waitingForOrbitStart = true;
            ResetOrbitValues();
            RefreshWorkoutAnimation(0f);
            ShowFeedback("MISS!", missedTextColor, missedTrackColor);
        }

        private void BeginOrbit(float startingAngle)
        {
            ResetOrbitValues();
            previousAngle = startingAngle;
            hasPreviousAngle = true;
            waitingForOrbitStart = false;

            if (feedbackTimer <= 0f)
            {
                feedbackText.text = string.Empty;
                feedbackText.color = normalTextColor;
                orbitTrackImage.color = normalTrackColor;
            }
        }

        private void ResetOrbitValues()
        {
            orbitElapsed = 0f;
            offTrackTimer = 0f;
            orbitProgressDegrees = 0f;
            reverseDegrees = 0f;
            previousAngle = 0f;
            hasPreviousAngle = false;
        }

        private bool TryGetPointerOrbitData(out float clockwiseAngle, out bool onTrack)
        {
            clockwiseAngle = 0f;
            onTrack = false;

            if (Mouse.current == null)
            {
                return false;
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue();

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    orbitArea, mousePosition, null, out Vector2 localPoint))
            {
                return false;
            }

            Vector2 fromCenter = localPoint - orbitArea.rect.center;
            float counterClockwiseAngle = Mathf.Atan2(fromCenter.y, fromCenter.x) * Mathf.Rad2Deg;

            // Bottom is 0 degrees. Increasing values move clockwise.
            clockwiseAngle = Mathf.Repeat(270f - counterClockwiseAngle, 360f);
            onTrack = Mathf.Abs(fromCenter.magnitude - orbitRadius) <= trackTolerance;
            return true;
        }

        private bool IsPointerInsideCircle(RectTransform circle)
        {
            if (Mouse.current == null)
            {
                return false;
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue();

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    circle, mousePosition, null, out Vector2 localPoint))
            {
                return false;
            }

            Vector2 fromCenter = localPoint - circle.rect.center;
            float radius = Mathf.Min(circle.rect.width, circle.rect.height) * 0.5f;
            return fromCenter.sqrMagnitude <= radius * radius;
        }

        private bool IsNearStartAngle(float angle)
        {
            return angle <= startAngleTolerance || angle >= 360f - startAngleTolerance;
        }

        private void UpdateCustomCursor()
        {
            if (customCursor == null || customCursorImage == null || Mouse.current == null)
            {
                return;
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue();
            customCursor.position = new Vector3(mousePosition.x, mousePosition.y, 0f);

            Color cursorColor = waitingCursorColor;

            if (state == WorkoutState.Active &&
                TryGetPointerOrbitData(out _, out bool onTrack))
            {
                cursorColor = onTrack ? onTrackCursorColor : offTrackCursorColor;
            }

            customCursorImage.color = cursorColor;
            customCursor.SetAsLastSibling();
        }

        private void ShowFeedback(string message, Color textColor, Color trackColor)
        {
            feedbackText.text = message;
            feedbackText.color = textColor;
            orbitTrackImage.color = trackColor;
            feedbackTimer = feedbackDuration;
        }

        private void UpdateFeedback()
        {
            if (feedbackTimer <= 0f)
            {
                return;
            }

            feedbackTimer -= Time.deltaTime;

            if (feedbackTimer > 0f)
            {
                return;
            }

            orbitTrackImage.color = normalTrackColor;
            feedbackText.color = normalTextColor;
            feedbackText.text = waitingForOrbitStart ? "RETURN TO START" : string.Empty;
        }

        private void EndWorkout()
        {
            if (state != WorkoutState.Active)
            {
                return;
            }

            state = WorkoutState.Finished;
            timeRemaining = 0f;
            RefreshWorkoutAnimation(0f);

            bool succeeded =
                successfulJumps >= requiredSuccessfulJumps;

            bool accepted =
                gameFlow.FinishWorkout(
                    attemptId,
                    succeeded,
                    selectedDifficulty);

            if (accepted)
            {
                int energySpent =
                    gameFlow.GetWorkoutEnergyCost(
                        ExerciseType.JumpRope);

                if (succeeded && workoutAudioSource != null &&
                    workoutSuccessClip != null)
                {
                    workoutAudioSource.PlayOneShot(workoutSuccessClip);
                }

                string result = succeeded
                    ? "Workout complete!"
                    : "Workout failed.";

                instructionsText.text =
                    $"{result}\n" +
                    $"Performance: {successfulJumps} jumps | " +
                    $"{misses} misses\n" +
                    $"Energy Bonus: {gameFlow.LastRewardMessage}\n" +
                    $"Energy Spent: {energySpent}\n" +
                    $"Energy Remaining: " +
                    $"{gameFlow.CurrentEnergy}/{gameFlow.MaximumEnergy}";

                feedbackText.text = succeeded
                    ? "SUCCESS!"
                    : "FAILED";

                feedbackText.color = succeeded
                    ? successTextColor
                    : missedTextColor;
            }
            else
            {
                instructionsText.text =
                    "Workout result rejected.";
                feedbackText.text = "ERROR";
                feedbackText.color = missedTextColor;
            }
            startFill.fillAmount = 0f;
            orbitTrackImage.color = disabledTrackColor;
            returnButton.SetActive(true);
            RestoreSystemCursor();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            timeText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}";
            jumpsText.text = $"Jumps: {successfulJumps}";
            missesText.text = $"Misses: {misses}";
        }

        private void RefreshWorkoutAnimation(float orbitProgress)
        {
            if (workoutAnimationImage != null)
            {
                workoutAnimationImage.sprite = orbitProgress < 0.5f
                    ? selectedJumpRopeFrame1
                    : selectedJumpRopeFrame2;
            }
        }

        private void SelectWorkoutAnimationFrames()
        {
            selectedJumpRopeFrame1 = jumpRopeFrame1;
            selectedJumpRopeFrame2 = jumpRopeFrame2;

            if (gameFlow.CurrentForm == PlayerForm.Mid &&
                midJumpRopeFrame1 != null &&
                midJumpRopeFrame2 != null)
            {
                selectedJumpRopeFrame1 = midJumpRopeFrame1;
                selectedJumpRopeFrame2 = midJumpRopeFrame2;
            }
            else if (gameFlow.CurrentForm == PlayerForm.Final &&
                     finalJumpRopeFrame1 != null &&
                     finalJumpRopeFrame2 != null)
            {
                selectedJumpRopeFrame1 = finalJumpRopeFrame1;
                selectedJumpRopeFrame2 = finalJumpRopeFrame2;
            }
        }

        private void RestoreSystemCursor()
        {
            Cursor.visible = true;

            if (customCursor != null)
            {
                customCursor.gameObject.SetActive(false);
            }
        }

        public void ReturnToGym()
        {
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            RestoreSystemCursor();
        }
    }
}