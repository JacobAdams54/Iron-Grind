using System;
using System.IO;
using UnityEngine;

namespace IronGrind.Saving
{
  [Serializable]
  public class CampaignSnapshot
  {
    public int strength;
    public int speed;
    public int currentDay;
    public int currentEnergy;
    public int maximumEnergy;
    public int cash;

    public bool jumpRopeBonusEarnedThisWeek;
    public bool jumpRopeBonusActive;

    public int proteinBonus;
    public bool hasWristWraps;
    public bool hasRunningShoes;
    public bool caffeineUsed;
    public bool preWorkoutBoughtToday;
    public int spotterCharges;
    public int workoutsStartedToday;

    public int steroidDaysRemaining;
    public int injuryDaysRemaining;

    public bool sickTomorrow;
    public int sickDaysRemaining;

    public int competitionsWon;
  }

  [Serializable]
  public class SaveData
  {
    public const int CurrentVersion = 3;
    public int version = CurrentVersion;

    public int strength;
    public int speed;
    public int currentDay;
    public int currentEnergy;
    public int maximumEnergy;
    public int cash;

    public bool jumpRopeBonusEarnedThisWeek;
    public bool jumpRopeBonusActive;

    public int proteinBonus;
    public bool hasWristWraps;
    public bool hasRunningShoes;
    public bool caffeineUsed;
    public bool preWorkoutBoughtToday;
    public int spotterCharges;
    public int workoutsStartedToday;

    public int steroidDaysRemaining;
    public int injuryDaysRemaining;

    public bool sickTomorrow;
    public int sickDaysRemaining;

    public int competitionsWon;
    public bool competitionInProgress;
    public CampaignSnapshot blockCheckpoint;
  }

  public static class SaveSystem
  {
    private static string FilePath =>
      Path.Combine(Application.persistentDataPath, "save.json");

    public static bool Exists()
    {
      return File.Exists(FilePath);
    }

    public static void Save(SaveData data)
    {
      File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    public static SaveData Load()
    {
      if (!Exists())
      {
        return null;
      }

      try
      {
        SaveData data = JsonUtility.FromJson<SaveData>(
          File.ReadAllText(FilePath));

        if (data == null ||
            (data.version != 2 &&
             data.version != SaveData.CurrentVersion))
        {
          return null;
        }

        return data;
      }
      catch (Exception e)
      {
        Debug.LogWarning("Could not read save file: " + e.Message);
        return null;
      }
    }

    public static void Delete()
    {
      if (Exists())
      {
        File.Delete(FilePath);
      }
    }
  }
}