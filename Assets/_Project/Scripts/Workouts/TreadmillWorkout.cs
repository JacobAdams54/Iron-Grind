using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
    public class TreadmillWorkout : MonoBehaviour
    {
        [SerializeField] private GameObject difficultyPanel;
        [SerializeField] private GameObject workoutPanel;
        [SerializeField] private GameObject returnButton;

        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private TMP_Text instructionsText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text repsText;

        [SerializeField] private RectTransform pointer;
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private RectTransform safeZone;
        [SerializeField] private float safeZoneRange = 145f;
        [SerializeField] private float normalSafeZoneShrink = 2f;
        [SerializeField] private float heavySafeZoneShrink = 4f;
        [SerializeField] private float safeZoneMinimumSize = 12f;
        [SerializeField] private float lightSpeed = 500f;
        [SerializeField] private float normalSpeed = 750f;
        [SerializeField] private float heavySpeed = 1000f;

        [SerializeField] private float workoutDuration = 20f;
        private int targetReps;

        [Header("Workout Animation")]
        [SerializeField] private Image workoutAnimationImage;
        [SerializeField] private Sprite treadmillFrame1;
        [SerializeField] private Sprite treadmillFrame2;
        [SerializeField] private float animationFrameDuration = 0.25f;

        [Header("Mid Form Animation")]
        [SerializeField] private Sprite midTreadmillFrame1;
        [SerializeField] private Sprite midTreadmillFrame2;

        [Header("Final Form Animation")]
        [SerializeField] private Sprite finalTreadmillFrame1;
        [SerializeField] private Sprite finalTreadmillFrame2;

        [Header("Audio")]
        [SerializeField] private AudioSource workoutAudioSource;
        [SerializeField] private AudioClip workoutSuccessClip;


        private float shrinkPerHit;
        private float startingSafeZoneSize;
        private GameFlow gameFlow;
        private Guid attemptId;

        private WorkoutDifficulty selectedDifficulty;
        private float moveSpeed;
        private Vector3 targetPosition;

        private float timeLeft;
        private int reps;
        private int misses;

        private bool workoutStarted;
        private bool workoutActive;

        private float animationTimer;
        private bool showingSecondAnimationFrame;
        private Sprite selectedTreadmillFrame1;
        private Sprite selectedTreadmillFrame2;

        public void Begin(GameFlow flow, Guid id)
        {
            gameFlow = flow;
            attemptId = id;
            SelectWorkoutAnimationFrames();

            reps = 0;
            misses = 0;

            ResetWorkoutAnimation();

            workoutStarted = false;
            workoutActive = false;

            difficultyPanel.SetActive(true);
            workoutPanel.SetActive(false);
            returnButton.SetActive(false);
        }

        public void SelectLight()
        {
            StartSelectedWorkout(
                WorkoutDifficulty.Light,
                lightSpeed,
                0f,
                15);
        }

        public void SelectNormal()
        {
            StartSelectedWorkout(
                WorkoutDifficulty.Normal,
                normalSpeed,
                normalSafeZoneShrink,
                18);
        }

        public void SelectHeavy()
        {
            StartSelectedWorkout(
                WorkoutDifficulty.Heavy,
                heavySpeed,
                heavySafeZoneShrink,
                16);
        }

        private void StartSelectedWorkout(
            WorkoutDifficulty difficulty,
            float speed,
            float shrink,
            int selectedTargetReps)
        {
            if (workoutStarted)
            {
                return;
            }

            workoutStarted = true;

            shrinkPerHit = shrink;
            safeZone.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, startingSafeZoneSize);
            selectedDifficulty = difficulty;
            moveSpeed = speed;
            targetReps = selectedTargetReps;

            timeLeft = workoutDuration;
            reps = 0;
            misses = 0;

            ResetWorkoutAnimation();
            UpdateRepsText();

            difficultyPanel.SetActive(false);
            workoutPanel.SetActive(true);
            returnButton.SetActive(false);

            pointer.position = pointA.position;
            targetPosition = pointB.position;

            difficultyText.text = $"{selectedDifficulty} Treadmill";
            instructionsText.text =
                "Press SPACE when the pointer is in the green zone";
            UpdateTimeText();

            workoutActive = true;
        }

        private void Update()
        {
            if (!workoutActive)
            {
                return;
            }

            timeLeft -= Time.deltaTime;

            if (timeLeft <= 0f)
            {
                EndWorkout();
                return;
            }

            UpdateWorkoutAnimation();
            UpdateTimeText();
            MovePointer();

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                CheckHit();
            }
        }

        private void ResetWorkoutAnimation()
        {
            animationTimer = 0f;
            showingSecondAnimationFrame = false;
            RefreshWorkoutAnimation();
        }

        private void UpdateWorkoutAnimation()
        {
            if (animationFrameDuration <= 0f)
            {
                return;
            }

            animationTimer += Time.deltaTime;

            if (animationTimer >= animationFrameDuration)
            {
                animationTimer -= animationFrameDuration;

                showingSecondAnimationFrame =
                  !showingSecondAnimationFrame;

                RefreshWorkoutAnimation();
            }
        }

        private void RefreshWorkoutAnimation()
        {
            if (workoutAnimationImage == null)
            {
                return;
            }

            workoutAnimationImage.sprite =
              showingSecondAnimationFrame
                ? selectedTreadmillFrame2
                : selectedTreadmillFrame1;
        }

        private void SelectWorkoutAnimationFrames()
        {
            selectedTreadmillFrame1 = treadmillFrame1;
            selectedTreadmillFrame2 = treadmillFrame2;

            if (gameFlow.CurrentForm == PlayerForm.Mid &&
                midTreadmillFrame1 != null &&
                midTreadmillFrame2 != null)
            {
                selectedTreadmillFrame1 = midTreadmillFrame1;
                selectedTreadmillFrame2 = midTreadmillFrame2;
            }
            else if (gameFlow.CurrentForm == PlayerForm.Final &&
                     finalTreadmillFrame1 != null &&
                     finalTreadmillFrame2 != null)
            {
                selectedTreadmillFrame1 = finalTreadmillFrame1;
                selectedTreadmillFrame2 = finalTreadmillFrame2;
            }
        }

        private void MovePointer()
        {
            pointer.position = Vector3.MoveTowards(
                pointer.position,
                targetPosition,
                moveSpeed * Time.deltaTime);

            if (Vector3.Distance(pointer.position, pointA.position) < 0.1f)
            {
                targetPosition = pointB.position;
            }
            else if (Vector3.Distance(pointer.position, pointB.position) < 0.1f)
            {
                targetPosition = pointA.position;
            }
        }

        private void Awake()
        {
            startingSafeZoneSize = safeZone.rect.width;
        }
        private void UpdateRepsText()
        {
            repsText.text = $"Reps: {reps} / {targetReps}";
        }
        private void CheckHit()
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                    safeZone, pointer.position, null))
            {
                reps++;
                UpdateRepsText();

                Vector2 newPosition = safeZone.anchoredPosition;
                newPosition.x = UnityEngine.Random.Range(-safeZoneRange, safeZoneRange);
                safeZone.anchoredPosition = newPosition;
                if (shrinkPerHit > 0f)
                {
                    float newWidth = Mathf.Max(safeZoneMinimumSize, safeZone.rect.width - shrinkPerHit);
                    safeZone.SetSizeWithCurrentAnchors(
                        RectTransform.Axis.Horizontal, newWidth);
                }
            }
            else
            {
                misses++;
            }
        }

        private void EndWorkout()
        {
            workoutActive = false;
            ResetWorkoutAnimation();
            timeLeft = 0f;
            UpdateTimeText();

            bool succeeded = reps >= targetReps;
            float accuracy = CalculateAccuracy();
            string grade = CalculateGrade(accuracy);

            bool accepted = gameFlow.FinishWorkout(attemptId, succeeded, selectedDifficulty);

            if (accepted)
            {
                int energySpent =
                    gameFlow.GetWorkoutEnergyCost(
                        ExerciseType.Treadmill);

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
            returnButton.SetActive(true);
        }

        private float CalculateAccuracy()
        {
            int totalAttempts = reps + misses;
            if (totalAttempts == 0)
            {
                return 0f;
            }
            return (float)reps / totalAttempts;
        }

        private string CalculateGrade(float accuracy)
        {
            int sRankReps = Mathf.CeilToInt(targetReps * 1.5f);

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

        private void UpdateTimeText()
        {
            timeText.text = $"Time: {Mathf.CeilToInt(timeLeft)}";
        }

        public void ReturnToGym()
        {
            Destroy(gameObject);
        }
    }
}
