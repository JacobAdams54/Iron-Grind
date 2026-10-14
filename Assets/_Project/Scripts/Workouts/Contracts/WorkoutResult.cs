using System;

namespace IronGrind.Workouts
{
  public sealed class WorkoutResult
  {
    public Guid AttemptId { get; }
    public ExerciseType Exercise { get; }
    public WorkoutMode Mode { get; }
    public WorkoutCompletionState CompletionState { get; }

    public float Accuracy { get; }
    public int Reps { get; }
    public float DurationSeconds { get; }
    public float RawScore { get; }

    public WorkoutResult(
        WorkoutRequest request,
        float accuracy,
        int reps,
        float durationSeconds,
        float rawScore)
    {
      if (request == null)
      {
        throw new ArgumentNullException(nameof(request));
      }

      AttemptId = request.AttemptId;
      Exercise = request.Exercise;
      Mode = request.Mode;
      CompletionState = WorkoutCompletionState.Completed;

      Accuracy = accuracy;
      Reps = reps;
      DurationSeconds = durationSeconds;
      RawScore = rawScore;
    }
  }
}