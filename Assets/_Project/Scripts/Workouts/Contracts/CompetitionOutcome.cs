using System;

namespace IronGrind.Workouts
{
    public sealed class CompetitionOutcome
    {
        public Guid AttemptId { get; }
        public int Placement { get; }
        public int CashAwarded { get; }

        public CompetitionOutcome(
            Guid attemptId,
            int placement,
            int cashAwarded)
        {
            AttemptId = attemptId;
            Placement = placement;
            CashAwarded = cashAwarded;
        }
    }
}