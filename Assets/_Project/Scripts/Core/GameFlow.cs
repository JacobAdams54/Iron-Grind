using System;
using UnityEngine;

namespace IronGrind.Workouts
{
  public class GameFlow : MonoBehaviour
  {
    [SerializeField] private int strength = 1;
    [SerializeField] private int speed = 1;

    [SerializeField] private int currentDay = 1;

    [SerializeField] private int currentEnergy = 3;
    [SerializeField] private int maximumEnergy = 3;

    private bool jumpRopeBonusEarnedThisWeek;
    private bool jumpRopeBonusActive;

    public int CurrentDay => currentDay;
    public int CurrentEnergy => currentEnergy;
    public int MaximumEnergy =>
      maximumEnergy + (jumpRopeBonusActive ? 1 : 0);

    public string JumpRopeBonusStatus
    {
      get
      {
        if (jumpRopeBonusActive)
        {
          return "Active";
        }

        if (jumpRopeBonusEarnedThisWeek)
        {
          return "Pending";
        }

        return "Not Earned";
      }
    }

    public bool JumpRopeAvailable =>
      !jumpRopeBonusEarnedThisWeek;

    public int Strength => strength;
    public int Speed => speed;

    public int LastStrengthGain { get; private set; }
    public int LastSpeedGain { get; private set; }
    public string LastRewardMessage { get; private set; } = "";

    private Guid activeAttemptId = Guid.Empty;
    private ExerciseType activeExercise;

    public bool HasActiveWorkout =>
      activeAttemptId != Guid.Empty;

    public int GetWorkoutEnergyCost(ExerciseType exercise)
    {
      switch (exercise)
      {
        case ExerciseType.BenchPress:
        case ExerciseType.Treadmill:
          return 1;

        case ExerciseType.JumpRope:
          return 2;

        default:
          throw new ArgumentOutOfRangeException(
            nameof(exercise), exercise, "Unknown exercise type.");
      }
    }

    public bool CanStartWorkout(ExerciseType exercise)
    {
      if (HasActiveWorkout)
      {
        return false;
      }

      if (exercise == ExerciseType.JumpRope &&
          !JumpRopeAvailable)
      {
        return false;
      }

      return currentEnergy >= GetWorkoutEnergyCost(exercise);
    }

    public Guid StartWorkout(ExerciseType exercise)
    {
      if (HasActiveWorkout)
      {
        Debug.LogWarning(
          "Cannot start another workout right now.");

        return Guid.Empty;
      }

      if (exercise == ExerciseType.JumpRope &&
          !JumpRopeAvailable)
      {
        Debug.LogWarning(
          "Jump Rope has already been completed this week.");

        return Guid.Empty;
      }

      int energyCost = GetWorkoutEnergyCost(exercise);

      if (currentEnergy < energyCost)
      {
        Debug.LogWarning(
          $"Not enough Energy. {exercise} costs " +
          $"{energyCost} Energy.");

        return Guid.Empty;
      }

      currentEnergy -= energyCost;

      activeAttemptId = Guid.NewGuid();
      activeExercise = exercise;

      LastStrengthGain = 0;
      LastSpeedGain = 0;
      LastRewardMessage = "";

      Debug.Log(
        $"Started {exercise}. " +
        $"Cost: {energyCost} Energy. " +
        $"Energy: {currentEnergy}/{MaximumEnergy}. " +
        $"Attempt: {activeAttemptId}");

      return activeAttemptId;
    }

    public bool FinishWorkout(
      Guid attemptId,
      bool succeeded = true,
      WorkoutDifficulty difficulty =
        WorkoutDifficulty.Normal)
    {
      if (!HasActiveWorkout ||
          attemptId != activeAttemptId)
      {
        Debug.LogWarning("Workout result rejected.");
        return false;
      }

      activeAttemptId = Guid.Empty;

      LastStrengthGain = 0;
      LastSpeedGain = 0;
      LastRewardMessage = "";

      switch (activeExercise)
      {
        case ExerciseType.BenchPress:
          LastStrengthGain = GetBenchPressReward(difficulty, succeeded);

          strength += LastStrengthGain;

          LastRewardMessage =
            $"+{LastStrengthGain} Strength";
          break;

        case ExerciseType.Treadmill:
          LastSpeedGain = GetTreadmillReward(difficulty, succeeded);
          speed += LastSpeedGain;

          LastRewardMessage =
            $"+{LastSpeedGain} Speed";
          break;

        case ExerciseType.JumpRope:
          HandleJumpRopeResult(succeeded);
          break;
      }

      Debug.Log(
        $"{activeExercise} finished. " +
        LastRewardMessage);

      return true;
    }

    private void HandleJumpRopeResult(bool succeeded)
    {
      if (!succeeded)
      {
        LastRewardMessage =
          "Jump Rope failed. No Energy bonus earned.";
        return;
      }

      if (jumpRopeBonusEarnedThisWeek)
      {
        LastRewardMessage = jumpRopeBonusActive
          ? "Jump Rope Energy bonus is already active."
          : "Jump Rope Energy bonus is already pending.";
        return;
      }

      jumpRopeBonusEarnedThisWeek = true;
      LastRewardMessage =
        "+1 maximum Energy starting tomorrow.";
    }

    private int GetBenchPressReward(
      WorkoutDifficulty difficulty,
      bool succeeded)
    {
      switch (difficulty)
      {
        case WorkoutDifficulty.Light:
          return succeeded ? 3 : 2;

        case WorkoutDifficulty.Normal:
          return succeeded ? 4 : 1;

        case WorkoutDifficulty.Heavy:
          return succeeded ? 8 : 0;

        default:
          return 0;
      }
    }

    private int GetTreadmillReward(
      WorkoutDifficulty difficulty,
      bool succeeded)
    {
      switch (difficulty)
      {
        case WorkoutDifficulty.Light:
          return succeeded ? 3 : 2;

        case WorkoutDifficulty.Normal:
          return succeeded ? 4 : 1;

        case WorkoutDifficulty.Heavy:
          return succeeded ? 8 : 0;

        default:
          return 0;
      }
    }

    public void EndDay()
    {
      if (HasActiveWorkout)
      {
        Debug.LogWarning(
          "Cannot end the day during a workout.");

        return;
      }

      currentDay++;

      if (currentDay == 6 || currentDay == 11)
      {
        jumpRopeBonusEarnedThisWeek = false;
        jumpRopeBonusActive = false;
      }
      else if (jumpRopeBonusEarnedThisWeek)
      {
        jumpRopeBonusActive = true;
      }

      currentEnergy = MaximumEnergy;

      Debug.Log(
        $"Day {currentDay} started. " +
        $"Energy restored to " +
        $"{currentEnergy}/{MaximumEnergy}. " +
        $"Jump Rope bonus: {JumpRopeBonusStatus}.");
    }
  }
}