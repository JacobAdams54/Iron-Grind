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
    [SerializeField] private int workoutEnergyCost = 1;

    public int CurrentDay => currentDay;
    public int CurrentEnergy => currentEnergy;
    public int MaximumEnergy => maximumEnergy;

    public int Strength => strength;
    public int Speed => speed;

    public int LastStrengthGain { get; private set; }
    public int LastSpeedGain { get; private set; }
    public string LastRewardMessage { get; private set; } = "";

    private Guid activeAttemptId = Guid.Empty;
    private ExerciseType activeExercise;

    public bool HasActiveWorkout =>
      activeAttemptId != Guid.Empty;

    public Guid StartWorkout(ExerciseType exercise)
    {
      if (HasActiveWorkout)
      {
        Debug.LogWarning(
          "Cannot start another workout right now.");

        return Guid.Empty;
      }

      if (currentEnergy < workoutEnergyCost)
      {
        Debug.LogWarning(
          "Not enough Energy to start a workout.");

        return Guid.Empty;
      }

      currentEnergy -= workoutEnergyCost;

      activeAttemptId = Guid.NewGuid();
      activeExercise = exercise;

      LastStrengthGain = 0;
      LastSpeedGain = 0;
      LastRewardMessage = "";

      Debug.Log(
        $"Started {exercise}. " +
        $"Energy: {currentEnergy}/{maximumEnergy}. " +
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
          LastRewardMessage =
            "Jump Rope workout completed.";
          break;
      }

      Debug.Log(
        $"{activeExercise} finished. " +
        LastRewardMessage);

      return true;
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

   private int GetTreadmillReward(WorkoutDifficulty difficulty, bool succeeded)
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
      currentEnergy = maximumEnergy;

      Debug.Log(
        $"Day {currentDay} started. " +
        $"Energy restored to " +
        $"{currentEnergy}/{maximumEnergy}.");
    }
  }
}