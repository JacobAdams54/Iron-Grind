using System;
using UnityEngine;
using IronGrind.Saving;

namespace IronGrind.Workouts
{
  public class GameFlow : MonoBehaviour
  {
    [Header("Audio")]
    [SerializeField] private AudioSource gymMusicSource;
    [SerializeField] private AudioClip gymMusicClip;

    [SerializeField] private int strength = 1;
    [SerializeField] private int speed = 1;

    [SerializeField] private int currentDay = 1;

    [SerializeField] private int currentEnergy = 3;
    [SerializeField] private int maximumEnergy = 3;

    [SerializeField] private int cash = 0;

    // Competitions won so far (0 = Local not won yet).
    [SerializeField] private int competitionsWon = 0;

    // Chance (0 to 1) of getting injured each day steroids are active.
    [SerializeField] private float steroidInjuryChance = 0.15f;

    // Chance (0 to 1) that a Mystery Supplement makes you sick.
    [SerializeField] private float supplementSickChance = 0.25f;

    // Jump Rope weekly bonus
    private bool jumpRopeBonusEarnedThisWeek;
    private bool jumpRopeBonusActive;

    // Shop item state
    private int proteinBonus;
    private bool hasWristWraps;
    private bool hasRunningShoes;
    private bool caffeineUsed;
    private bool preWorkoutBoughtToday;
    private int spotterCharges;

    // Steroids and injury state
    private int steroidDaysRemaining;
    private int injuryDaysRemaining;

    // Sickness from the Mystery Supplement
    private bool sickTomorrow;
    private int sickDaysRemaining;

    // Competition state
    private bool competitionRunning;
    private const int DaysPerCompetition = 5;
    private const int TotalCompetitions = 3;
    private const int FinalFirstPlacePrize = 1000000;
    private const int FinalSecondPlacePrize = 500000;
    private bool finalResultApplied;
    private readonly int[] finalBenchScores = new int[4];
    private readonly int[] finalBenchPoints = new int[4];
    private readonly int[] finalTreadmillScores = new int[4];
    private readonly int[] finalTreadmillPoints = new int[4];

    public int[] FinalBenchScores =>
      (int[])finalBenchScores.Clone();
    public int[] FinalBenchPoints =>
      (int[])finalBenchPoints.Clone();

    public int CurrentDay => currentDay;
    public int CurrentEnergy => currentEnergy;
    public int MaximumEnergy =>
      maximumEnergy +
      (jumpRopeBonusActive ? 1 : 0) +
      (preWorkoutBoughtToday ? 1 : 0);

    public int Cash => cash;

    // Active consumables
    public int ProteinBonus => proteinBonus;
    public bool PreWorkoutActive => preWorkoutBoughtToday;
    public bool SteroidsActive => steroidDaysRemaining > 0;
    public int SteroidDaysRemaining => steroidDaysRemaining;

    // Consumables and upgrades
    public bool HasSpotterPass => spotterCharges > 0;
    public bool HasJumpRopeBonus =>
      jumpRopeBonusEarnedThisWeek;
    public bool HasWristWraps => hasWristWraps;
    public bool HasRunningShoes => hasRunningShoes;
    public bool HasCaffeineUpgrade => caffeineUsed;

    public bool IsInjured => injuryDaysRemaining > 0;
    public bool IsSick => sickDaysRemaining > 0;
    public bool WillBeSickTomorrow => sickTomorrow;
    public int InjuryDaysRemaining => injuryDaysRemaining;
    public string LastDayMessage { get; private set; } = "";
    public string LastShopMessage { get; private set; } = "";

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

    public bool CanEndDay =>
      !HasActiveWorkout &&
      (currentEnergy == 0 || IsInjured || IsSick);

    public int CompetitionsWon => competitionsWon;
    public bool GameWon => competitionsWon >= TotalCompetitions;
    public int NextCompetitionDay =>
      DaysPerCompetition * (competitionsWon + 1);

    public string NextCompetitionName =>
      competitionsWon == 0 ? "Local" :
      competitionsWon == 1 ? "Regional" : "Final";

    // True from a competition's day until it is won.
    public bool CompetitionPending =>
      competitionsWon < TotalCompetitions &&
      currentDay >= NextCompetitionDay;

    // The player has finished the day's training and can compete.
    public bool CompetitionAvailable =>
      CompetitionPending && CanEndDay && !competitionRunning;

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
      if (HasActiveWorkout || competitionRunning)
      {
        return false;
      }

      if (IsInjured || IsSick)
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
      if (!CanStartWorkout(exercise))
      {
        Debug.LogWarning("This workout is not available right now.");
        return Guid.Empty;
      }

      int energyCost = GetWorkoutEnergyCost(exercise);

      currentEnergy -= energyCost;

      // Save right away so quitting mid-workout can't refund the Energy.
      SaveGame();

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
          {
            int baseGain = GetRewardWithSpotter(
              ExerciseType.BenchPress, difficulty, succeeded,
              out bool spotterUsed);

            LastStrengthGain = ApplyBonuses(baseGain, true);
            strength += LastStrengthGain;

            LastRewardMessage = $"+{LastStrengthGain} Strength";

            if (spotterUsed)
            {
              LastRewardMessage += " (Your spotter saved the lift!)";
            }

            break;
          }

        case ExerciseType.Treadmill:
          {
            int baseGain = GetRewardWithSpotter(
              ExerciseType.Treadmill, difficulty, succeeded,
              out bool spotterUsed);

            LastSpeedGain = ApplyBonuses(baseGain, false);
            speed += LastSpeedGain;

            LastRewardMessage = $"+{LastSpeedGain} Speed";

            if (spotterUsed)
            {
              LastRewardMessage += " (Your spotter saved the run!)";
            }

            break;
          }

        case ExerciseType.JumpRope:
          HandleJumpRopeResult(succeeded);
          break;
      }

      SaveGame();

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

      // First success this week: normal bonus.
      if (!jumpRopeBonusEarnedThisWeek)
      {
        jumpRopeBonusEarnedThisWeek = true;
        LastRewardMessage =
          "+1 maximum Energy starting tomorrow.";
        return;
      }

      LastRewardMessage = jumpRopeBonusActive
        ? "Jump Rope Energy bonus is already active."
        : "Jump Rope Energy bonus is already pending.";
    }

    // Spotter Pass: a failed Heavy bench press or treadmill run
    // pays the Light success reward instead, and uses up the pass.
    private int GetRewardWithSpotter(
      ExerciseType exercise,
      WorkoutDifficulty difficulty,
      bool succeeded,
      out bool spotterUsed)
    {
      spotterUsed = false;

      if (!succeeded &&
          difficulty == WorkoutDifficulty.Heavy &&
          spotterCharges > 0)
      {
        spotterCharges--;
        spotterUsed = true;
        difficulty = WorkoutDifficulty.Light;
        succeeded = true;
      }

      return exercise == ExerciseType.BenchPress
        ? GetBenchPressReward(difficulty, succeeded)
        : GetTreadmillReward(difficulty, succeeded);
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

    // Applies shop item bonuses to a base workout reward.
    private int ApplyBonuses(int baseGain, bool isStrength)
    {
      // A failed Heavy lift stays at 0, no bonuses.
      if (baseGain <= 0)
      {
        return 0;
      }

      float gain = baseGain;

      if (isStrength && hasWristWraps)
      {
        gain += 1;
      }

      if (!isStrength && hasRunningShoes)
      {
        gain += 1;
      }

      if (isStrength && SteroidsActive)
      {
        gain *= 1.5f;
      }

      // Protein shake: +1 to the next workout only.
      gain += proteinBonus;
      proteinBonus = 0;

      return Mathf.CeilToInt(gain);
    }

    // Mystery Supplement: may make you sick, otherwise one of three
    // equally likely outcomes.
    private void RollMysterySupplement()
    {
      if (UnityEngine.Random.value < supplementSickChance)
      {
        sickTomorrow = true;
        LastShopMessage =
          "Mystery Supplement: you feel sick. " +
          "You'll have to rest tomorrow.";
        return;
      }

      switch (UnityEngine.Random.Range(0, 3))
      {
        case 0:
          strength += 2;
          LastShopMessage = "Mystery Supplement: +2 Strength!";
          break;

        case 1:
          speed += 2;
          LastShopMessage = "Mystery Supplement: +2 Speed!";
          break;

        default:
          LastShopMessage = "Mystery Supplement: it did nothing...";
          break;
      }
    }

    public bool CanBuy(ShopItemType item)
    {
      switch (item)
      {
        case ShopItemType.Steroids:
          return !SteroidsActive && !IsInjured;

        case ShopItemType.WristWraps:
          return !hasWristWraps;

        case ShopItemType.RunningShoes:
          return !hasRunningShoes;

        case ShopItemType.PreWorkout:
          return !preWorkoutBoughtToday;

        case ShopItemType.CaffeinePill:
          return !caffeineUsed;

        case ShopItemType.SpotterPass:
          return spotterCharges == 0;

        case ShopItemType.MysterySupplement:
          return !IsSick && !sickTomorrow;

        default:
          return true;
      }
    }

    public bool CanBuyItem(ShopItemType item, int cost)
    {
      return !HasActiveWorkout &&
        !competitionRunning &&
        cost >= 0 &&
        cash >= cost &&
        CanBuy(item);
    }

    public bool TryBuyItem(ShopItemType item, int cost)
    {
      if (!CanBuyItem(item, cost))
      {
        return false;
      }

      cash -= cost;
      LastShopMessage = "";

      switch (item)
      {
        case ShopItemType.ProteinShake:
          proteinBonus += 1;
          break;

        case ShopItemType.Steroids:
          steroidDaysRemaining = 3;
          break;

        case ShopItemType.PreWorkout:
          currentEnergy += 1;
          preWorkoutBoughtToday = true;
          break;

        case ShopItemType.WristWraps:
          hasWristWraps = true;
          break;

        case ShopItemType.RunningShoes:
          hasRunningShoes = true;
          break;

        case ShopItemType.CaffeinePill:
          maximumEnergy += 1;
          currentEnergy += 1;
          caffeineUsed = true;
          break;

        case ShopItemType.SpotterPass:
          spotterCharges = 1;
          break;

        case ShopItemType.MysterySupplement:
          RollMysterySupplement();
          break;
      }

      Debug.Log(
        $"Bought {item}. Cash left: {cash}");

      SaveGame();

      return true;
    }

  //temporary method to add cash for testing purposes and the competition can use this to add cash for the player as well
    public void AddCash(int amount)
    {
      if (amount <= 0)
      {
        return;
      }

      cash += amount;
      SaveGame();
    }

    // Starts a competition. Returns false if one isn't available.
    public bool BeginCompetition()
    {
      if (!CompetitionAvailable)
      {
        return false;
      }

      competitionRunning = true;
      finalResultApplied = false;
      ClearFinalResults();

      // Quitting mid-competition counts as a loss.
      // Winning saves the game again.
      SaveSystem.Delete();

      return true;
    }

    private void ClearFinalResults()
    {
      for (int i = 0; i < 4; i++)
      {
        finalBenchScores[i] = 0;
        finalBenchPoints[i] = 0;
        finalTreadmillScores[i] = 0;
        finalTreadmillPoints[i] = 0;
      }
    }

    public int[] CalculatePlacements(int[] scores)
    {
      int[] placements = new int[4];

      for (int competitor = 0; competitor < 4; competitor++)
      {
        int place = 1;

        for (int other = 0; other < 4; other++)
        {
          if (other == competitor)
          {
            continue;
          }

          if (scores[other] > scores[competitor])
          {
            place++;
          }
          else if (scores[other] == scores[competitor] &&
                   other < competitor)
          {
            place++;
          }
        }

        placements[competitor] = place;
      }

      return placements;
    }

    public void RecordFinalBenchEvent(
      int playerScore,
      int[] rivalScores,
      out int[] placements,
      out int[] points,
      out int playerPlace)
    {
      finalBenchScores[0] = playerScore;
      for (int i = 0; i < 3; i++)
      {
        finalBenchScores[i + 1] = rivalScores[i];
      }

      placements = CalculatePlacements(finalBenchScores);
      points = new int[4];

      for (int i = 0; i < 4; i++)
      {
        points[i] = 5 - placements[i];
        finalBenchPoints[i] = points[i];
      }

      playerPlace = placements[0];
    }

    public void WinCompetition(int prize)
    {
      if (!competitionRunning)
      {
        return;
      }

      competitionRunning = false;
      competitionsWon++;
      cash += Mathf.Max(0, prize);
      SaveGame();
    }

    // Each event earns 4, 3, 2 or 1 points for its placement.
    public int FinishFinalCompetition(
      int playerTreadmillScore,
      int[] rivalScores,
      out int[] treadmillScores,
      out int[] treadmillPlacements,
      out int[] combinedPoints,
      out int[] overallPlacements,
      out int prize)
    {
      prize = 0;
      combinedPoints = new int[4];
      overallPlacements = new int[4];

      if (!competitionRunning || competitionsWon != 2 ||
          finalResultApplied)
      {
        treadmillScores = new int[4];
        treadmillPlacements = new int[4];
        return 0;
      }

      finalTreadmillScores[0] = playerTreadmillScore;
      for (int i = 0; i < 3; i++)
      {
        finalTreadmillScores[i + 1] = rivalScores[i];
      }

      treadmillScores = (int[])finalTreadmillScores.Clone();
      treadmillPlacements = CalculatePlacements(treadmillScores);

      for (int i = 0; i < 4; i++)
      {
        finalTreadmillPoints[i] = 5 - treadmillPlacements[i];
        combinedPoints[i] =
          finalBenchPoints[i] + finalTreadmillPoints[i];
      }

      overallPlacements = CalculatePlacements(combinedPoints);
      int playerPlace = overallPlacements[0];

      finalResultApplied = true;

      if (playerPlace <= 2)
      {
        prize = playerPlace == 1
          ? FinalFirstPlacePrize
          : FinalSecondPlacePrize;
        WinCompetition(prize);
      }
      else
      {
        // Keep activities blocked until Restart returns to the menu.
        SaveSystem.Delete();
      }

      return playerPlace;
    }

    private void Awake()
    {
      LoadGame();
    }

    private void Start()
    {
      if (gymMusicSource != null && gymMusicClip != null)
      {
        gymMusicSource.clip = gymMusicClip;
        gymMusicSource.loop = true;
        gymMusicSource.Play();
      }
    }

    private void LoadGame()
    {
      SaveData data = SaveSystem.Load();

      if (data == null)
      {
        return;
      }

      strength = data.strength;
      speed = data.speed;
      currentDay = data.currentDay;
      currentEnergy = data.currentEnergy;
      maximumEnergy = data.maximumEnergy;
      cash = data.cash;

      jumpRopeBonusEarnedThisWeek = data.jumpRopeBonusEarnedThisWeek;
      jumpRopeBonusActive = data.jumpRopeBonusActive;

      proteinBonus = data.proteinBonus;
      hasWristWraps = data.hasWristWraps;
      hasRunningShoes = data.hasRunningShoes;
      caffeineUsed = data.caffeineUsed;
      preWorkoutBoughtToday = data.preWorkoutBoughtToday;
      spotterCharges = data.spotterCharges;

      steroidDaysRemaining = data.steroidDaysRemaining;
      injuryDaysRemaining = data.injuryDaysRemaining;

      sickTomorrow = data.sickTomorrow;
      sickDaysRemaining = data.sickDaysRemaining;

      competitionsWon = data.competitionsWon;
    }

    public void SaveGame()
    {
      SaveSystem.Save(new SaveData
      {
        strength = strength,
        speed = speed,
        currentDay = currentDay,
        currentEnergy = currentEnergy,
        maximumEnergy = maximumEnergy,
        cash = cash,

        jumpRopeBonusEarnedThisWeek = jumpRopeBonusEarnedThisWeek,
        jumpRopeBonusActive = jumpRopeBonusActive,

        proteinBonus = proteinBonus,
        hasWristWraps = hasWristWraps,
        hasRunningShoes = hasRunningShoes,
        caffeineUsed = caffeineUsed,
        preWorkoutBoughtToday = preWorkoutBoughtToday,
        spotterCharges = spotterCharges,

        steroidDaysRemaining = steroidDaysRemaining,
        injuryDaysRemaining = injuryDaysRemaining,

        sickTomorrow = sickTomorrow,
        sickDaysRemaining = sickDaysRemaining,

        competitionsWon = competitionsWon
      });
    }

    public void EndDay()
    {
      if (HasActiveWorkout)
      {
        Debug.LogWarning(
          "Cannot end the day during a workout.");

        return;
      }

      if (!CanEndDay)
      {
        Debug.LogWarning(
          $"Cannot end the day with " +
          $"{currentEnergy} Energy remaining.");

        return;
      }

      if (CompetitionPending)
      {
        Debug.LogWarning(
          "Finish the competition before ending the day.");

        return;
      }

      currentDay++;

      LastDayMessage = "";

      proteinBonus = 0;
      preWorkoutBoughtToday = false;

      if (injuryDaysRemaining > 0)
      {
        injuryDaysRemaining--;

        LastDayMessage = injuryDaysRemaining > 0
          ? $"Still injured. {injuryDaysRemaining} day(s) of rest left."
          : "You've recovered.";
      }
      else if (steroidDaysRemaining > 0)
      {
        steroidDaysRemaining--;

        if (UnityEngine.Random.value < steroidInjuryChance)
        {
          injuryDaysRemaining = 2;
          steroidDaysRemaining = 0;
          LastDayMessage =
            "Steroids injured you! Rest for 2 days.";
        }
        else if (steroidDaysRemaining == 0)
        {
          LastDayMessage = "Steroids wore off.";
        }
      }

      // Sickness: the day after a bad supplement is a rest day.
      string sickMessage = "";

      if (sickDaysRemaining > 0)
      {
        sickDaysRemaining--;
        sickMessage = "You're feeling better.";
      }

      if (sickTomorrow)
      {
        sickTomorrow = false;
        sickDaysRemaining = 1;
        sickMessage = "You're sick from the supplement. " +
                      "Rest today.";
      }

      if (sickMessage != "")
      {
        LastDayMessage = LastDayMessage == ""
          ? sickMessage
          : LastDayMessage + " " + sickMessage;
      }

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

      SaveGame();

      Debug.Log(
        $"Day {currentDay} started. " +
        $"Energy restored to " +
        $"{currentEnergy}/{MaximumEnergy}. " +
        $"Jump Rope bonus: {JumpRopeBonusStatus}. " +
        LastDayMessage);
    }
  }
}
