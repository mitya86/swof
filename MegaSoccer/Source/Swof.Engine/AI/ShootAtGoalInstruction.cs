using System.Numerics;

namespace Swof.Engine.AI;

/// <summary>Describes a shot the ball carrier can take now.</summary>
/// <param name="AimDirection">The normalized direction from the carrier to the aim point in the goal.</param>
/// <param name="Distance">The distance from the carrier to the goal centre.</param>
public readonly record struct ShootingChance(Vector2 AimDirection, float Distance);

/// <summary>
/// Recognizes a carrier inside shooting range with an open line to the side of the goal the goalkeeper has left.
/// </summary>
public sealed class ShootingChancePattern : IPlayerPattern<ShootingChance>
{
    internal const float MaximumShotDistance = 12f;
    // Squarer than 60 degrees off straight the goal mouth is too narrow to aim at.
    private const float MinimumGoalFacingCosine = 0.5f;
    private const float AimOffsetFromGoalCentre = 0.9f;
    private const float BlockedLaneClearance = 0.9f;

    /// <inheritdoc />
    public bool TryRecognize(PlayerDecisionContext context, out ShootingChance match)
    {
        ArgumentNullException.ThrowIfNull(context);
        match = default;

        var player = context.Player;
        if (context.Match.IsBallOutOfPlay
            || player.Role != PlayerRole.Outfield
            || !player.HasPossession)
        {
            return false;
        }

        // Of the restarts only a direct free kick, a penalty and a 10 m kick are shot; the rest go to a team-mate.
        var restart = context.Match.RestartTakerId == player.Id ? context.Match.UntakenRestart : RestartKind.None;
        var isSpotKick = restart is RestartKind.Penalty or RestartKind.TenMetreKick;
        if (restart is not (RestartKind.None or RestartKind.FreeKick) && !isSpotKick)
        {
            return false;
        }

        var field = context.Match.Field;
        var goalX = player.Team == TeamSide.Home ? field.Right : field.Left;
        var distance = Vector2.Distance(player.Position, new Vector2(goalX, 0f));
        // A penalty or 10 m kick is shot from wherever it is given: there is nobody in the way and nothing better to do.
        if (!isSpotKick
            && (distance > MaximumShotDistance
                || MathF.Abs(goalX - player.Position.X) < distance * MinimumGoalFacingCosine))
        {
            return false;
        }

        var goalkeeper = context.Match.Players.FirstOrDefault(candidate =>
            candidate.Team != player.Team && candidate.Role == PlayerRole.Goalkeeper);
        var aimY = goalkeeper is null
            ? 0f
            : goalkeeper.Position.Y > 0f ? -AimOffsetFromGoalCentre : AimOffsetFromGoalCentre;
        var aimPoint = new Vector2(goalX, aimY);
        var isBlocked = !isSpotKick && context.Match.Players.Any(candidate =>
            candidate.Team != player.Team
            && candidate.Role == PlayerRole.Outfield
            && SafePossessionPattern.DistanceToSegment(candidate.Position, player.Position, aimPoint)
                < BlockedLaneClearance);
        if (isBlocked)
        {
            return false;
        }

        var aim = aimPoint - player.Position;
        if (isSpotKick && MathF.Abs(aim.Y) > MathF.Abs(aim.X))
        {
            // Beside the goal line the nearest of the eight facings runs along the line, and a kick that way never
            // turns into the goal. The diagonal does: the engine brings it inside the posts.
            aim = new Vector2(MathF.Sign(aim.X), MathF.Sign(aim.Y));
        }

        match = new ShootingChance(Vector2.Normalize(aim), distance);
        return true;
    }
}

/// <summary>
/// Shoots with the same held button a human uses: face the goal, hold until the engine releases the shot,
/// then give the ball the touch the player's <see cref="ShotTouch"/> allows, or keep the stick neutral so the
/// follow-up movement does not bend it.
/// </summary>
public sealed class ShootAtGoalInstruction : IPlayerInstruction
{
    public const int FollowThroughTicks = 12;

    // Measured over 5,900 shots. One crossing the line closer to the middle than this is saved whatever is done to
    // it; one crossing wider gains nothing from a curl. Curled towards the far post, none went in.
    private const float CurlFromGoalCentre = 0.6f;
    private const float CurlToGoalCentre = 1.2f;
    private const float CurlInsidePost = 0.1f;
    // Metres the fullest curl moves a shot at shot pace, over the square of its distance.
    private const float FullCurlPerSquareMetre = 0.01f;
    // Closer in, a lifted shot is saved more often than a low one.
    private const float LiftFromDistance = 8f;
    // Below this share of the stick the engine reads no curl (PhysicsTuning.AftertouchInputDeadzone).
    private const float StickDeadzone = 0.18f;

    private readonly IPlayerPattern<ShootingChance> _pattern;
    private Vector2 _aimDirection;
    private bool _holding;
    private bool _holdConfirmed;
    private int _followThroughTicksRemaining;
    private Vector2 _touch;

    /// <summary>Creates the instruction with its independently replaceable shooting recognizer.</summary>
    /// <param name="pattern">The recognizer that supplies the aim direction.</param>
    public ShootAtGoalInstruction(IPlayerPattern<ShootingChance> pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        _pattern = pattern;
    }

    /// <inheritdoc />
    public PlayerInstructionCandidate? Evaluate(PlayerDecisionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var player = context.Player;
        if (context.Match.IsBallOutOfPlay)
        {
            _holding = false;
            _holdConfirmed = false;
            _followThroughTicksRemaining = 0;
            return null;
        }

        if (!player.HasPossession)
        {
            // A kick animation tells a released shot apart from being robbed during the wind-up.
            // Only a hold this instruction actually carried counts: a proposed shot can lose to a pass.
            if (_holdConfirmed && player.KickAnimation01 > 0f)
            {
                _followThroughTicksRemaining = FollowThroughTicks;
                _touch = TouchOnShot(context);
            }

            _holding = false;
            _holdConfirmed = false;
            if (context.Match.Ball.PossessorId is not null)
            {
                _followThroughTicksRemaining = 0;
            }

            if (_followThroughTicksRemaining <= 0)
            {
                return null;
            }

            _followThroughTicksRemaining--;
            return Committed(_touch, actionDown: false);
        }

        _followThroughTicksRemaining = 0;

        // The charge shows the button really is down for this player. A hold released early would be a
        // tap pass, so an in-progress hold outranks every other possession choice until the shot leaves.
        if (_holding && player.ActionCharge01 > 0f)
        {
            _holdConfirmed = true;
            return Committed(_aimDirection, actionDown: true);
        }

        _holding = false;
        _holdConfirmed = false;
        if (!_pattern.TryRecognize(context, out var chance))
        {
            return null;
        }

        _aimDirection = chance.AimDirection;
        _holding = true;
        if (context.Match.RestartTakerId == player.Id)
        {
            // A set kick at goal is not weighed against a pass.
            return Committed(_aimDirection, actionDown: true);
        }

        return new PlayerInstructionCandidate(
            PlayerInstructionKind.ShootAtGoal,
            PlayerInstructionPriorityBand.TacticalOpportunity,
            // An unpressured carry scores about 1, so an open carrier shoots from roughly 9 m and a
            // pressured one from the edge of range.
            0.9f + 0.4f * (1f - chance.Distance / ShootingChancePattern.MaximumShotDistance),
            new PlayerInput(_aimDirection, ActionDown: true));
    }

    private static Vector2 TouchOnShot(PlayerDecisionContext context)
    {
        var ball = context.Match.Ball;
        var field = context.Match.Field;
        var toGoalLine = (context.Player.Team == TeamSide.Home ? field.Right : field.Left) - ball.Position.X;
        if (context.ShotTouch == ShotTouch.None || ball.Velocity.X * toGoalLine <= 0f)
        {
            return Vector2.Zero;
        }

        var forward = Vector2.Normalize(ball.Velocity);
        var distance = toGoalLine / forward.X;
        var crossingY = ball.Position.Y + forward.Y * distance;
        var fromCentre = MathF.Abs(crossingY);
        var isNearPost = crossingY * ball.Position.Y > 0f;
        if (isNearPost && fromCentre is >= CurlFromGoalCentre and < CurlToGoalCentre)
        {
            var needed = field.GoalWidth * 0.5f - CurlInsidePost - fromCentre;
            var curl01 = Math.Clamp(needed / (FullCurlPerSquareMetre * distance * distance), 0f, 1f);
            // The stick is always fully over, so a gentler curl is a stick turned further back, which also lifts.
            var across = StickDeadzone + (1f - StickDeadzone) * curl01;
            var outward = new Vector2(-forward.Y, forward.X) * (MathF.Sign(crossingY) * MathF.Sign(forward.X));
            return outward * across - forward * MathF.Sqrt(MathF.Max(0f, 1f - across * across));
        }

        return context.ShotTouch == ShotTouch.CurlAndLift && distance >= LiftFromDistance ? -forward : Vector2.Zero;
    }

    private static PlayerInstructionCandidate Committed(Vector2 move, bool actionDown)
    {
        return new PlayerInstructionCandidate(
            PlayerInstructionKind.ShootAtGoal,
            PlayerInstructionPriorityBand.Urgent,
            1f,
            new PlayerInput(move, actionDown));
    }
}
