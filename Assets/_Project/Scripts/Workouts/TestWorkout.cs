using UnityEngine;

namespace IronGrind.Workouts
{
  public class TestWorkout : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;

    private WorkoutRequest request;
    private WorkoutResult lastResult;
    private bool hasFinished;
    private float startTime;

    [ContextMenu("1. Start Test Workout")]
    private void StartTestWorkout()
    {
      if (!Application.isPlaying)
      {
        Debug.LogWarning("Enter Play Mode first.");
        return;
      }

      if (gameFlow == null)
      {
        Debug.LogError("Assign GameFlow in the Inspector.");
        return;
      }

      var newRequest = gameFlow.StartWorkout(
          ExerciseType.BenchPress);

      if (newRequest == null)
      {
        return;
      }

      request = newRequest;
      hasFinished = false;
      startTime = Time.time;
    }

    [ContextMenu("2. Finish Test Workout")]
    private void FinishTestWorkout()
    {
      if (!Application.isPlaying ||
          request == null ||
          hasFinished)
      {
        Debug.LogWarning("No unfinished test workout.");
        return;
      }

      // Mark finished before delivering the result.
      hasFinished = true;

      lastResult = new WorkoutResult(
          request,
          accuracy: 0.85f,
          reps: 12,
          durationSeconds: Time.time - startTime,
          rawScore: 120f);

      gameFlow.ReceiveWorkoutResult(lastResult);
    }

    [ContextMenu("3. Send Duplicate Result")]
    private void SendDuplicateResult()
    {
      if (!Application.isPlaying || lastResult == null)
      {
        Debug.LogWarning("Finish a test workout first.");
        return;
      }

      // Deliberately resend it to test the receiving guard.
      gameFlow.ReceiveWorkoutResult(lastResult);
    }
  }
}