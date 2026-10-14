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

      gameFlow.ReceiveWorkoutResult(lastResult);
    }

    [ContextMenu("4. Test Mismatched Results")]
    private void TestMismatchedResults()
    {
      if (!CanTestActiveWorkout())
      {
        return;
      }

      var wrongExercise = new WorkoutRequest(
          request.AttemptId,
          ExerciseType.Treadmill,
          request.Mode);

      if (!CheckRejected(
          "Wrong exercise",
          new WorkoutResult(wrongExercise, 0.85f, 12, 1f, 120f)))
      {
        return;
      }

      var wrongMode = new WorkoutRequest(
          request.AttemptId,
          request.Exercise,
          WorkoutMode.Competition);

      CheckRejected(
          "Wrong mode",
          new WorkoutResult(wrongMode, 0.85f, 12, 1f, 120f));
    }

    [ContextMenu("5. Test Invalid Performance")]
    private void TestInvalidPerformance()
    {
      if (!CanTestActiveWorkout())
      {
        return;
      }

      WorkoutResult[] invalidResults =
      {
        new WorkoutResult(request, -0.1f, 12, 1f, 120f),

        new WorkoutResult(request, 1.1f, 12, 1f, 120f),

        new WorkoutResult(request, float.NaN, 12, 1f, 120f),

        new WorkoutResult(request, 0.85f, -1, 1f, 120f),

        new WorkoutResult(request, 0.85f, 12, -1f, 120f),

        new WorkoutResult(
            request, 0.85f, 12, float.PositiveInfinity, 120f),

        new WorkoutResult(request, 0.85f, 12, 1f, float.NaN),

        new WorkoutResult(
            request, 0.85f, 12, 1f, float.PositiveInfinity)
    };

      for (int i = 0; i < invalidResults.Length; i++)
      {
        if (!CheckRejected(
            $"Invalid performance test {i + 1}",
            invalidResults[i]))
        {
          return;
        }
      }
    }

    private bool CanTestActiveWorkout()
    {
      if (!Application.isPlaying ||
          gameFlow == null ||
          request == null ||
          hasFinished ||
          !gameFlow.HasActiveWorkout)
      {
        Debug.LogWarning(
            "Enter Play Mode and start an unfinished test workout first.");

        return false;
      }

      return true;
    }

    private bool CheckRejected(string testName, WorkoutResult result)
    {
      bool accepted = gameFlow.ReceiveWorkoutResult(result);

      if (accepted || !gameFlow.HasActiveWorkout)
      {
        Debug.LogError(
            $"FAIL: {testName}. Expected rejection with the workout still active.");

        return false;
      }

      Debug.Log($"PASS: {testName}.");
      return true;
    }
  }
}