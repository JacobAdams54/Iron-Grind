using System;
using UnityEngine;

namespace IronGrind.Workouts
{
  public class GameFlow : MonoBehaviour
  {

    private Guid activeAttemptId = Guid.Empty;
    public bool HasActiveWorkout => activeAttemptId != Guid.Empty;
    private ExerciseType activeExercise;
    public Guid StartWorkout(ExerciseType exercise)
    {
      if (HasActiveWorkout)
      {
        Debug.LogWarning("Cannot start another workout right now.");
        return Guid.Empty;
      }

      activeAttemptId = Guid.NewGuid();

      activeExercise = exercise;

      Debug.Log($"Started {exercise}. Attempt: {activeAttemptId}");
      return activeAttemptId;
    }

    public bool FinishWorkout(Guid attemptId)
    {
      if (!HasActiveWorkout || attemptId != activeAttemptId)
      {
        Debug.LogWarning("Workout result rejected.");
        return false;
      }

      activeAttemptId = Guid.Empty;
      Debug.Log($"{activeExercise} workout finished.");

      // Stat gains will be added here.

      return true;
    }
  }
}