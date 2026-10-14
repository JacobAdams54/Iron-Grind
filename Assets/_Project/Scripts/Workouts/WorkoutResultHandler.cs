using System;
using System.Collections.Generic;

namespace IronGrind.Workouts
{
  public sealed class WorkoutResultHandler
  {
    private WorkoutRequest activeRequest;
    private readonly HashSet<Guid> completedAttempts = new HashSet<Guid>();

    public bool HasActiveWorkout => activeRequest != null;

    public bool TryBeginWorkout(WorkoutRequest request)
    {
      if (request == null || HasActiveWorkout)
      {
        return false;
      }

      if (completedAttempts.Contains(request.AttemptId))
      {
        return false;
      }

      activeRequest = request;
      return true;
    }

    public bool TryConsumeResult(WorkoutResult result)
    {
      if (result == null || activeRequest == null)
      {
        return false;
      }

      if (result.AttemptId != activeRequest.AttemptId ||
          result.Exercise != activeRequest.Exercise ||
          result.Mode != activeRequest.Mode)
      {
        return false;
      }

      if (result.CompletionState != WorkoutCompletionState.Completed)
      {
        return false;
      }

      if (!IsFinite(result.Accuracy) ||
          result.Accuracy < 0f ||
          result.Accuracy > 1f ||
          result.Reps < 0 ||
          !IsFinite(result.DurationSeconds) ||
          result.DurationSeconds < 0f ||
          !IsFinite(result.RawScore))
      {
        return false;
      }

      if (!completedAttempts.Add(result.AttemptId))
      {
        return false;
      }

      activeRequest = null;
      return true;
    }

    private static bool IsFinite(float value)
    {
      return !float.IsNaN(value) && !float.IsInfinity(value);
    }
  }
}