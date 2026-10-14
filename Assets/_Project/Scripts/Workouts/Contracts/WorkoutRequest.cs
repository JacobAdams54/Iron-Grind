using System;

namespace IronGrind.Workouts
{
  public sealed class WorkoutRequest
  {
    public Guid AttemptId { get; }
    public ExerciseType Exercise { get; }
    public WorkoutMode Mode { get; }

    public WorkoutRequest(
        Guid attemptId,
        ExerciseType exercise,
        WorkoutMode mode)
    {
      if (attemptId == Guid.Empty)
      {
        throw new ArgumentException(
            "A workout request must have an attempt ID.",
            nameof(attemptId));
      }

      AttemptId = attemptId;
      Exercise = exercise;
      Mode = mode;
    }
  }
}