using System;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
  public class ExerciseSelection : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;

    private Button benchPressButton;
    private Button treadmillButton;
    private Button jumpRopeButton;

    private void Awake()
    {
      foreach (Button button in GetComponentsInChildren<Button>(true))
      {
        switch (button.gameObject.name)
        {
          case "BenchPressButton":
            benchPressButton = button;
            break;

          case "TreadmillButton":
            treadmillButton = button;
            break;

          case "JumpRopeButton":
            jumpRopeButton = button;
            break;
        }
      }
    }

    private void Update()
    {
      if (gameFlow == null)
      {
        return;
      }

      RefreshWorkoutButton(benchPressButton, ExerciseType.BenchPress);
      RefreshWorkoutButton(treadmillButton, ExerciseType.Treadmill);
      RefreshWorkoutButton(jumpRopeButton, ExerciseType.JumpRope);
    }

    private void RefreshWorkoutButton(
      Button button,
      ExerciseType exercise)
    {
      if (button != null)
      {
        button.interactable = gameFlow.CanStartWorkout(exercise);
      }
    }

    public void SelectBenchPress()
    {
      GameObject prefab =
        Resources.Load<GameObject>("Workouts/BenchPressWorkout");

      if (prefab == null || prefab.GetComponent<BenchPressWorkout>() == null)
      {
        Debug.LogError("Bench Press workout prefab is missing or invalid.");
        return;
      }

      Guid attemptId = gameFlow.StartWorkout(ExerciseType.BenchPress);

      if (attemptId == Guid.Empty)
      {
        return;
      }

      GameObject workoutObject = Instantiate(prefab, transform, false);
      workoutObject.transform.SetAsLastSibling();
      workoutObject.GetComponent<BenchPressWorkout>().Begin(gameFlow, attemptId);
    }

    public void SelectTreadmill()
    {
      GameObject prefab = Resources.Load<GameObject>("Workouts/TreadmillWorkout");

      if (prefab == null || prefab.GetComponent<TreadmillWorkout>() == null)
      {
        Debug.LogError("Treadmill workout prefab could not be loaded.");
        return;
      }

      Guid attemptId = gameFlow.StartWorkout(ExerciseType.Treadmill);

      if (attemptId == Guid.Empty)
      {
        return;
      }

      GameObject workoutObject = Instantiate(prefab, transform, false);

      workoutObject.transform.SetAsLastSibling();

      TreadmillWorkout workout = workoutObject.GetComponent<TreadmillWorkout>();

      workout.Begin(gameFlow, attemptId);
    }

    public void SelectJumpRope()
    {
      GameObject prefab =
        Resources.Load<GameObject>(
          "Workouts/JumpRopeWorkout");

      if (prefab == null)
      {
        Debug.LogError(
          "Jump Rope workout prefab could not be loaded.");

        return;
      }

      if (prefab.GetComponent<JumpRopeWorkout>() == null)
      {
        Debug.LogError(
          "JumpRopeWorkout component is missing.");

        return;
      }

      // Start only after confirming the prefab is valid.
      Guid attemptId =
        gameFlow.StartWorkout(ExerciseType.JumpRope);

      if (attemptId == Guid.Empty)
      {
        return;
      }

      GameObject workoutObject =
        Instantiate(prefab, transform, false);

      workoutObject.transform.SetAsLastSibling();

      JumpRopeWorkout workout =
        workoutObject.GetComponent<JumpRopeWorkout>();

      workout.Begin(gameFlow, attemptId);
    }
  }
}