namespace Swof.Engine;

public enum MatchEventType
{
    None,
    GoalScored,
    TouchlineOut,
    GoalLineOut,
    Foul,
    FourSeconds,
    HalfTime,
    FullTime,

    /// <summary>A goalkeeper played the ball again from a team-mate before an opponent had touched it.</summary>
    GoalkeeperBackPass
}
