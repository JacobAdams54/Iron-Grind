using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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

        [SerializeField] private RectTransform pointer;
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private RectTransform safeZone;
        [SerializeField] private float safeZoneSize = 70f;
        [SerializeField] private float safeZoneRange = 145f;

        [SerializeField] private float lightSpeed = 500f;
        [SerializeField] private float normalSpeed = 750f;
        [SerializeField] private float heavySpeed = 1000f;

        [SerializeField] private float workoutDuration = 20f;

        private GameFlow gameFlow;
        private Guid attemptId;

        private WorkoutDifficulty selectedDifficulty;
        private float moveSpeed;
        private Vector3 targetPosition;

        private float timeLeft;
        private int hits;
        private int misses;

        private bool workoutStarted;
        private bool workoutActive;

        public void Begin(GameFlow flow, Guid id)
        {
            gameFlow = flow;
            attemptId = id;

            hits = 0;
            misses = 0;

            workoutStarted = false;
            workoutActive = false;

            difficultyPanel.SetActive(true);
            workoutPanel.SetActive(false);
            returnButton.SetActive(false);
        }

        public void SelectLight()
        {
            StartSelectedWorkout(WorkoutDifficulty.Light, lightSpeed);
        }

        public void SelectNormal()
        {
            StartSelectedWorkout(WorkoutDifficulty.Normal, normalSpeed);
        }

        public void SelectHeavy()
        {
            StartSelectedWorkout(WorkoutDifficulty.Heavy, heavySpeed);
        }

        private void StartSelectedWorkout(
            WorkoutDifficulty difficulty,
            float speed)
        {
            if (workoutStarted)
            {
                return;
            }

            workoutStarted = true;

            selectedDifficulty = difficulty;
            moveSpeed = speed;

            timeLeft = workoutDuration;
            hits = 0;
            misses = 0;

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

        private void CheckHit()
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                    safeZone, pointer.position, null))
            {
                hits++;

                Vector2 newPosition = safeZone.anchoredPosition;
                newPosition.x = UnityEngine.Random.Range(
                    -safeZoneRange, safeZoneRange);
                safeZone.anchoredPosition = newPosition;
            }
            else
            {
                misses++;
            }
        }

        private void EndWorkout()
        {
            workoutActive = false;
            timeLeft = 0f;
            UpdateTimeText();

            bool accepted = gameFlow.FinishWorkout(attemptId);

            if (accepted)
            {
                instructionsText.text =
                    $"Workout complete!\n" +
                    $"Hits: {hits}  Misses: {misses}\n" +
                    $"{gameFlow.LastRewardMessage}";
            }
            else
            {
                instructionsText.text = "Workout result rejected.";
            }

            returnButton.SetActive(true);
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
