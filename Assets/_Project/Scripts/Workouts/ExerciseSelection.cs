using System;
using UnityEngine;

namespace IronGrind.Workouts
{
  public class ExerciseSelection : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;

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
      gameFlow.StartWorkout(ExerciseType.Treadmill);
    }

    public void SelectJumpRope()
    {
      gameFlow.StartWorkout(ExerciseType.JumpRope);
    }
  }
}