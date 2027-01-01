namespace Swof.Engine.AI;

/// <summary>
/// Provides the immutable match view from which one computer-controlled player makes a decision.
/// </summary>
public sealed class PlayerDecisionContext
{
    /// <summary>
    /// Creates a decision context for one player in a match snapshot.
    /// </summary>
    /// <param name="match">The immutable authoritative snapshot visible to the decision layer.</param>
    /// <param name="playerId">The player whose independent instructions will be evaluated.</param>
    /// <param name="tactic">The tactic the player's team has been given; the high press when omitted.</param>
    /// <param name="habits">How this player tends to play; neutral when omitted.</param>
    /// <param name="traits">What kind of person this player is; neutral when omitted.</param>
    /// <param name="shotTouch">What this player does with the stick after a shot; nothing when omitted.</param>
    /// <exception cref="InvalidOperationException">The player is not present in the snapshot.</exception>
    public PlayerDecisionContext(MatchSnapshot match, int playerId, TeamTactic? tactic = null, PlayerHabits? habits = null, PlayerTraits? traits = null, ShotTouch shotTouch = ShotTouch.None)
    {
        ArgumentNullException.ThrowIfNull(match);

        Match = match;
        Tactic = tactic ?? TeamTactic.HighPress;
        Habits = habits ?? PlayerHabits.Neutral;
        Traits = traits ?? PlayerTraits.Neutral;
        ShotTouch = shotTouch;
        Player = match.Players.FirstOrDefault(player => player.Id == playerId)
            ?? throw new InvalidOperationException($"Player {playerId} is not present in the match snapshot.");
    }

    /// <summary>Gets the immutable match snapshot used for this decision.</summary>
    public MatchSnapshot Match { get; }

    /// <summary>Gets the player making this decision.</summary>
    public PlayerSnapshot Player { get; }

    /// <summary>Gets the tactic the player's team has been given.</summary>
    public TeamTactic Tactic { get; }

    /// <summary>Gets how this player tends to play.</summary>
    public PlayerHabits Habits { get; }

    /// <summary>Gets what kind of person this player is.</summary>
    public PlayerTraits Traits { get; }

    /// <summary>Gets what this player does with the stick after a shot.</summary>
    public ShotTouch ShotTouch { get; }
}
