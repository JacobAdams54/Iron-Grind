using System;

namespace IronGrind.Workouts
{
    public sealed class TrainingOutcome
    {
        public Guid AttemptId { get; }
        public int StrengthGain { get; }
        public int SpeedGain { get; }
        public int EnergySpent { get; }
        public bool ConditionedGranted { get; }

        public TrainingOutcome(
            Guid attemptId,
            int strengthGain,
            int speedGain,
            int energySpent,
            bool conditionedGranted)
        {
            AttemptId = attemptId;
            StrengthGain = strengthGain;
            SpeedGain = speedGain;
            EnergySpent = energySpent;
            ConditionedGranted = conditionedGranted;
        }
    }
}