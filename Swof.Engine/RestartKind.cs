namespace Swof.Engine;

public enum RestartKind
{
    None,
    Kickoff,
    KickIn,
    GoalClearance,
    Corner,
    FreeKick,
    Penalty,
    TenMetreKick,

    /// <summary>A free kick that may not be shot: another player has to touch the ball before a goal counts.</summary>
    IndirectFreeKick
}
