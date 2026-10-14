using System;
using UnityEngine;

namespace IronGrind.Workouts
{
  public class GameFlow : MonoBehaviour
  {
    private readonly WorkoutResultHandler resultHandler =
        new WorkoutResultHandler();

    public bool HasActiveWorkout => resultHandler.HasActiveWorkout;

    public WorkoutRequest StartWorkout(
        ExerciseType exercise,
        WorkoutMode mode = WorkoutMode.Training)
    {
      var request = new WorkoutRequest(
          Guid.NewGuid(),
          exercise,
          mode);

      if (!resultHandler.TryBeginWorkout(request))
      {
        Debug.LogWarning("Cannot start another workout right now.");
        return null;
      }

      Debug.Log($"Started {exercise}. Attempt: {request.AttemptId}");
      return request;
    }

    public bool ReceiveWorkoutResult(WorkoutResult result)
    {
      if (!resultHandler.TryConsumeResult(result))
      {
        Debug.LogWarning("Workout result rejected.");
        return false;
      }

      Debug.Log(
          $"Accepted {result.Exercise} result: " +
          $"{result.Reps} reps, " +
          $"{result.Accuracy * 100f:0}% accuracy, " +
          $"{result.DurationSeconds:0.0} seconds.");

      return true;
    }
  }
}