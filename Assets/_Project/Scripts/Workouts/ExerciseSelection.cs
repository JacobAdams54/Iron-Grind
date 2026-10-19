using UnityEngine;

namespace IronGrind.Workouts
{
  public class ExerciseSelection : MonoBehaviour
  {
    [SerializeField] private GameFlow gameFlow;

    public void SelectBenchPress()
    {
      gameFlow.StartWorkout(ExerciseType.BenchPress);
    }

    public void SelectTreadmill()
    {
      gameFlow.StartWorkout(ExerciseType.Treadmill);
    }

    public void SelectJumpRope()
    {
      gameFlow.StartWorkout(ExerciseType.JumpRope);
    }
  }
}