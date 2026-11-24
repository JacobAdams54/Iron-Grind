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

    [SerializeField] private int currentEnergy = 1;
    [SerializeField] private int maximumEnergy = 1;

    [SerializeField] private int cash = 0;

    // Competitions won so far (0 = Local not won yet).
    [SerializeField] private int competitionsWon = 0;

    // Chance (0 to 1) of getting injured each day steroids are active.
    [SerializeField] private float steroidInjuryChance = 0.1f;

    // Chance (0 to 1) that a Mystery Supplement makes you sick.
    [SerializeField] private float supplementSickChance = 0.2f;

    // Jump Rope bonus for the current three-day block
    private bool jumpRopeBonusEarnedThisWeek;
    private bool jumpRopeBonusActive;

    // Shop item state
    private int proteinBonus;
    private bool hasWristWraps;
    private bool hasRunningShoes;
    private bool caffeineUsed;
    private bool preWorkoutBoughtToday;
    private int spotterCharges;
    private int workoutsStartedToday;

    // Steroids and injury state
    private int steroidDaysRemaining;
    private int injuryDaysRemaining;

    // Sickness from the Mystery Supplement
    private bool sickTomorrow;
    private int sickDaysRemaining;

    // Competition state
    private bool competitionRunning;
    private const int DaysPerCompetition = 3;
    private const int TotalCompetitions = 3;
    private const int FinalFirstPlacePrize = 1000000;
    private const int MaximumWorkoutsPerDay = 3;
    private bool finalResultApplied;
    private CampaignSnapshot blockCheckpoint;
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
    public int WorkoutsStartedToday => workoutsStartedToday;
    public int MaximumWorkoutsPerDayCount => MaximumWorkoutsPerDay;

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
      !competitionRunning &&
      !CompetitionPending &&
      !GameWon;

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
      CompetitionPending && !HasActiveWorkout && !competitionRunning;

    public int GetWorkoutEnergyCost(ExerciseType exercise)
    {
      switch (exercise)
      {
        case ExerciseType.BenchPress:
        case ExerciseType.Treadmill:
          return 1;

        case ExerciseType.JumpRope:
          return 1;

        default:
          throw new ArgumentOutOfRangeException(
            nameof(exercise), exercise, "Unknown exercise type.");
      }
    }

    public bool CanStartWorkout(ExerciseType exercise)
    {
      if (GameWon || HasActiveWorkout || competitionRunning)
      {
        return false;
      }

      if (workoutsStartedToday >= MaximumWorkoutsPerDay)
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
      activeAttemptId = Guid.NewGuid();
      activeExercise = exercise;
      workoutsStartedToday++;

      // Save right away so quitting mid-workout can't refund the Energy.
      SaveGame();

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

      // First success this block earns the one-time bonus.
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
          return succeeded ? 6 : 2;

        case WorkoutDifficulty.Normal:
          return succeeded ? 10 : 2;

        case WorkoutDifficulty.Heavy:
          return succeeded ? 14 : 0;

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
          return succeeded ? 6 : 2;

        case WorkoutDifficulty.Normal:
          return succeeded ? 10 : 2;

        case WorkoutDifficulty.Heavy:
          return succeeded ? 14 : 0;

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
        gain += 2;
      }

      if (!isStrength && hasRunningShoes)
      {
        gain += 2;
      }

      if (isStrength && SteroidsActive)
      {
        gain *= 1.5f;
      }

      // Protein shake: +4 to the next rewarded workout only.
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
          strength += 6;
          LastShopMessage = "Mystery Supplement: +6 Strength!";
          break;

        case 1:
          speed += 6;
          LastShopMessage = "Mystery Supplement: +6 Speed!";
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
          return !preWorkoutBoughtToday &&
            workoutsStartedToday < MaximumWorkoutsPerDay;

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
        !GameWon &&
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
          proteinBonus += 4;
          break;

        case ShopItemType.Steroids:
          steroidDaysRemaining = 2;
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

      SaveGame();

      return true;
    }

    public void LoseCompetition()
    {
      if (!competitionRunning)
      {
        return;
      }

      competitionRunning = false;
      RestoreBlockCheckpoint();
      SaveGame();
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

      if (playerPlace == 1)
      {
        prize = FinalFirstPlacePrize;
        WinCompetition(prize);
      }
      else
      {
        LoseCompetition();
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
        if (!SaveSystem.Exists())
        {
          blockCheckpoint = CaptureCurrentState();
          SaveGame();
        }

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
      workoutsStartedToday = data.workoutsStartedToday;

      steroidDaysRemaining = data.steroidDaysRemaining;
      injuryDaysRemaining = data.injuryDaysRemaining;

      sickTomorrow = data.sickTomorrow;
      sickDaysRemaining = data.sickDaysRemaining;

      competitionsWon = data.competitionsWon;

      bool needsSave =
        data.version != SaveData.CurrentVersion ||
        data.blockCheckpoint == null ||
        data.competitionInProgress;

      blockCheckpoint = data.blockCheckpoint;
      if (blockCheckpoint == null)
      {
        blockCheckpoint = CaptureCurrentState();
      }

      if (data.competitionInProgress)
      {
        RestoreBlockCheckpoint();
      }

      if (needsSave)
      {
        SaveGame();
      }
    }

    public void SaveGame()
    {
      if (blockCheckpoint == null)
      {
        blockCheckpoint = CaptureCurrentState();
      }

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
        workoutsStartedToday = workoutsStartedToday,

        steroidDaysRemaining = steroidDaysRemaining,
        injuryDaysRemaining = injuryDaysRemaining,

        sickTomorrow = sickTomorrow,
        sickDaysRemaining = sickDaysRemaining,

        competitionsWon = competitionsWon,
        competitionInProgress = competitionRunning,
        blockCheckpoint = blockCheckpoint
      });
    }

    private CampaignSnapshot CaptureCurrentState()
    {
      return new CampaignSnapshot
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
        workoutsStartedToday = workoutsStartedToday,

        steroidDaysRemaining = steroidDaysRemaining,
        injuryDaysRemaining = injuryDaysRemaining,

        sickTomorrow = sickTomorrow,
        sickDaysRemaining = sickDaysRemaining,

        competitionsWon = competitionsWon
      };
    }

    private void RestoreBlockCheckpoint()
    {
      if (blockCheckpoint == null)
      {
        Debug.LogError("No training block checkpoint is available.");
        return;
      }

      strength = blockCheckpoint.strength;
      speed = blockCheckpoint.speed;
      currentDay = blockCheckpoint.currentDay;
      currentEnergy = blockCheckpoint.currentEnergy;
      maximumEnergy = blockCheckpoint.maximumEnergy;
      cash = blockCheckpoint.cash;

      jumpRopeBonusEarnedThisWeek =
        blockCheckpoint.jumpRopeBonusEarnedThisWeek;
      jumpRopeBonusActive = blockCheckpoint.jumpRopeBonusActive;

      proteinBonus = blockCheckpoint.proteinBonus;
      hasWristWraps = blockCheckpoint.hasWristWraps;
      hasRunningShoes = blockCheckpoint.hasRunningShoes;
      caffeineUsed = blockCheckpoint.caffeineUsed;
      preWorkoutBoughtToday = blockCheckpoint.preWorkoutBoughtToday;
      spotterCharges = blockCheckpoint.spotterCharges;
      workoutsStartedToday = blockCheckpoint.workoutsStartedToday;

      steroidDaysRemaining = blockCheckpoint.steroidDaysRemaining;
      injuryDaysRemaining = blockCheckpoint.injuryDaysRemaining;

      sickTomorrow = blockCheckpoint.sickTomorrow;
      sickDaysRemaining = blockCheckpoint.sickDaysRemaining;

      competitionsWon = blockCheckpoint.competitionsWon;
      finalResultApplied = false;
    }

    public void EndDay()
    {
      if (GameWon)
      {
        Debug.LogWarning("The campaign is complete.");
        return;
      }

      if (HasActiveWorkout)
      {
        Debug.LogWarning(
          "Cannot end the day during a workout.");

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
      workoutsStartedToday = 0;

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

      if (currentDay == 4 || currentDay == 7)
      {
        jumpRopeBonusEarnedThisWeek = false;
        jumpRopeBonusActive = false;
      }
      else if (jumpRopeBonusEarnedThisWeek)
      {
        jumpRopeBonusActive = true;
      }

      currentEnergy = MaximumEnergy;

      if (currentDay == 1 || currentDay == 4 || currentDay == 7)
      {
        blockCheckpoint = CaptureCurrentState();
      }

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
