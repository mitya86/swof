namespace Swof.Engine.AI;

/// <summary>
/// Which way a match is going for one team, from snapshots alone: shots against it and balls it loses in its own
/// half, less the same for the other team, with older play slowly forgotten.
/// </summary>
/// <remarks>
/// Measured over 24,000 stretches of 40 seconds between unequal teams, shots and the half where the ball is lost say
/// how the next stretch will go; where the ball spends its time adds nothing once those are counted. Between equal
/// teams none of it says anything, so a short run of play is luck and the memory has to be long.
/// </remarks>
/// <param name="team">The team whose trouble it reads.</param>
/// <param name="memorySeconds">After this many seconds of play, what happened counts about a third as much.</param>
public sealed class RunOfPlay(TeamSide team, float memorySeconds)
{
    /// <summary>How much a ball lost in the team's own half counts, beside a shot against it.</summary>
    public const float LossInOwnHalf = 0.4f;

    private long _lastFeedback;
    private float _lastClock;
    private TeamSide? _holders;
    private float _lastHeldX;

    /// <summary>
    /// How much worse the team has had of it lately, in shots: above zero it is being outplayed. It grows with
    /// evidence, so little play reads as nothing either way.
    /// </summary>
    public float Trouble { get; private set; }

    /// <summary>Watches one tick. Call once per tick.</summary>
    public void Watch(MatchSnapshot match)
    {
        ArgumentNullException.ThrowIfNull(match);
        Trouble *= MathF.Exp(-MathF.Max(0f, match.ClockSeconds - _lastClock) / memorySeconds);
        _lastClock = match.ClockSeconds;

        foreach (var feedback in match.FeedbackEvents)
        {
            if (feedback.Sequence <= _lastFeedback)
            {
                continue;
            }

            _lastFeedback = feedback.Sequence;
            if (feedback.Type == GameplayFeedbackType.ShotContact && feedback.Team is { } shooters)
            {
                Trouble += shooters == team ? -1f : 1f;
            }
        }

        if (match.Players.FirstOrDefault(player => player.HasPossession) is not { } possessor)
        {
            return;
        }

        if (_holders is { } losers && losers != possessor.Team)
        {
            var attack = losers == TeamSide.Home ? 1f : -1f;
            if (_lastHeldX * attack < 0f)
            {
                Trouble += losers == team ? LossInOwnHalf : -LossInOwnHalf;
            }
        }

        _holders = possessor.Team;
        _lastHeldX = match.Ball.Position.X;
    }
}
