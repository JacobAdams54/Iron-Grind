using System;
using UnityEngine;
using UnityEngine.UI;

namespace IronGrind.Workouts
{
  public class ExerciseSelection : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;
    [SerializeField] private Button jumpRopeButton;

    private void Update()
    {
      if (jumpRopeButton != null)
      {
        jumpRopeButton.interactable =
          gameFlow.CanStartWorkout(ExerciseType.JumpRope);
      }
    }

    public void SelectBenchPress()
    {
      Guid attemptId = gameFlow.StartWorkout(ExerciseType.BenchPress);

      if (attemptId == Guid.Empty)
      {
        return;
      }

      GameObject prefab =
        Resources.Load<GameObject>("Workouts/BenchPressWorkout");

      if (prefab == null)
      {
        Debug.LogError("Bench Press workout prefab could not be loaded.");
        gameFlow.FinishWorkout(attemptId);
        return;
      }

      GameObject workoutObject =
        Instantiate(prefab, transform, false);

      workoutObject.transform.SetAsLastSibling();

      BenchPressWorkout workout =
        workoutObject.GetComponent<BenchPressWorkout>();

      workout.Begin(gameFlow, attemptId);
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