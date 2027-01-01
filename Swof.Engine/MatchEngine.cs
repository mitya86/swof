using System.Numerics;
using Swof.Engine.AI;

namespace Swof.Engine;

public sealed partial class MatchEngine
{
    private const float DefensiveControlSwitchHysteresis = 2.25f;
    private const float DefensiveWrongSidePenalty = 0.75f;

    private readonly Dictionary<int, PlayerActionInputState> _playerActionStates = new();
    private int _ballCollectionCooldownTicks;
    private int? _passReceiverId;
    private float _passTurnRemaining;
    // A person was given the receiver at the kick, so their stick is still about another player.
    private bool _passReceiverChangedHands;
    private PlayerInputBuffer? _redBuffer;
    private PlayerInput? _redInput;
    private int? _releasedByPlayerId;
    private int _releasedByCollectionBlockTicks;
    private int _aftertouchTicksRemaining;
    private int? _aftertouchPlayerId;
    private int _dribbleSecureTicksRemaining;
    private int _newPossessionProtectionTicks;
    // While these ticks last, the other team is held away from the spot a restart is taken from.
    private int _restartWallTicks;
    private TeamSide _restartWallTeam;
    private Vector2 _restartWallSpot;
    private float _restartWallRadius;
    private float _restartPlayedDistance;
    private RestartKind _restartWallKind;
    // A penalty or 10 m kick: the taker stays on the spot and everyone else waits behind the ball.
    private int? _spotKickTakerId;
    private Vector2 _restartWallInward;
    // Set while a kick-in or indirect free kick has been kicked and nobody else has touched the ball: a goal does not count.
    private bool _restartNotToScoreUntouched;
    // The team whose goalkeeper has released the ball and may not play it again until an opponent has touched it.
    private TeamSide? _goalkeeperBarredTeam;
    private float _dribbleRisk;
    private float _dribbleSustain01;
    private Vector2 _previousDribbleMoveDirection = Vector2.Zero;
    private float _previousDribbleSideDistance;
    private float _lastDribbleTurn01;
    private Vector2 _aftertouchBasisForward = Vector2.UnitX;
    private Vector2 _aftertouchBasisRight = Vector2.UnitY;
    private bool _aftertouchCurveApplied;
    private bool _aftertouchHeightApplied;
    private TeamSide? _shotTeamWhileActionHeld;
    private int? _shotActionPlayerId;
    // Per person: whether the button is down, and whether it has been since before they got the player they have now.
    private readonly bool[] _userButtonDown;
    private readonly bool[] _userButtonIgnored;
    private int _goalkeeperPossessionTicks;
    private int _ticksSinceBallReleased;
    private TeamSide? _lastPossessionTeam;
    private float _accumulatedSeconds;

    public MatchEngine(
        MatchState state,
        PhysicsTuning? tuning = null,
        TeamSide? userControlledTeam = TeamSide.Home,
        bool opponentMovementEnabled = true)
    {
        State = state;
        _userButtonDown = new bool[state.UserPlayerIds.Count];
        _userButtonIgnored = new bool[state.UserPlayerIds.Count];
        Tuning = tuning ?? PhysicsTuning.Default;
        State.SlideFoul = new SlideFoulRule(Tuning.SlideFoulBehindDot, Tuning.SlideTackleHitDistance + Tuning.FootReach);
        UserControlledTeam = userControlledTeam;
        OpponentMovementEnabled = opponentMovementEnabled;
        var initialPossessor = State.Ball.PossessorId is int possessorId
            ? State.Players.FirstOrDefault(player => player.Id == possessorId)
            : null;
        _lastPossessionTeam = initialPossessor?.Team;
        State.LastTouchTeam ??= initialPossessor?.Team;
        if (initialPossessor is not null && initialPossessor.Team != UserControlledTeam)
        {
            SelectUserDefenderForOpponentPossession(initialPossessor.Position, forceSwitch: true);
        }

        CurrentSnapshot = MatchSnapshot.FromState(State);
        PreviousSnapshot = CurrentSnapshot;
    }

    public enum Attempt { Live, Goal, Save, Miss }
    public bool IsPractice { get; private init; }
    public Attempt Result { get; private set; }
    private int looseTicks;

    public static MatchEngine Practice()
    {
        var field = FieldDimensions.Default;
        var tuning = PhysicsTuning.Default;
        var striker = CreatePlayer(9, "Tavi", 9, TeamSide.Home, FutsalOutfieldRole.Pivo,
            new Vector2(8, 0), tuning, Azimuth.East, PlayerAttributes.DefaultOutfield);
        striker.HasPossession = true;
        var keeper = CreateGoalkeeper(8, "Orin", 1, TeamSide.Away,
            new Vector2(field.Right - tuning.GoalkeeperGoalLineOffset, 0), tuning);
        var ball = new BallState
        {
            Radius = tuning.BallRadius,
            PossessorId = striker.Id,
            ControlKind = BallControlKind.Feet,
            Position = striker.Position + Vector2.UnitX * tuning.DribbleLeadDistance
        };
        return new MatchEngine(new MatchState(field, [striker, keeper], ball, striker.Id), tuning) { IsPractice = true };
    }

    private void CheckPractice()
    {
        var ball = State.Ball;
        var field = State.Field;
        looseTicks = ball.IsPossessed ? 0 : looseTicks + 1;
        if (ball.ControlKind == BallControlKind.GoalkeeperHands) Result = Attempt.Save;
        else if (ball.Position.X > field.Right && ball.Position.Y >= field.GoalTop && ball.Position.Y <= field.GoalBottom)
            Result = Attempt.Goal;
        else if (ball.Position.X < field.Left || ball.Position.X > field.Right ||
                ball.Position.Y < field.Top || ball.Position.Y > field.Bottom || looseTicks >= 150)
            Result = Attempt.Miss;
    }

    public MatchState State { get; }
    public PhysicsTuning Tuning { get; private set; }
    /// <summary>The team a person plays, or null when computers play both and neither is treated differently.</summary>
    public int? RedId { get; private set; }
    public bool Duel => RedId.HasValue;
    public void StartDuel() => UpdateRed();
    bool HumanTeam(TeamSide team) => Duel || team == UserControlledTeam;
    void UpdateRed()
    {
        var red = State.Players.Where(p => p.Team == TeamSide.Away);
        var next = red.FirstOrDefault(p => p.HasPossession);
        if (next == null && !State.IsBallOutOfPlay && State.Ball.PossessorId == null)
            next = red.FirstOrDefault(p => p.Id == _passReceiverId);
        if (next == null)
        {
            var current = red.FirstOrDefault(p => p.Id == RedId && !p.IsGoalkeeper);
            if (current != null && _playerActionStates.TryGetValue(current.Id, out var action) && action.PreviousActionDown)
                return;
            float Score(PlayerState p) => DefensiveControlScore(p, State.Ball.Position);
            next = red.Where(p => !p.IsGoalkeeper).OrderBy(p => p.IsSliding || p.IsRecoveringFromSlide)
                .ThenBy(Score).ThenBy(p => p.Id).First();
            if (current != null && !current.IsSliding && !current.IsRecoveringFromSlide
                && Score(current) <= Score(next) + DefensiveControlSwitchHysteresis) return;
        }
        if (next.Id == RedId) return;
        if (RedId is int old) _playerActionStates.Remove(old);
        RedId = next.Id;
        _playerActionStates.Remove(next.Id);
    }

    public TeamSide? UserControlledTeam { get; }
    public bool OpponentMovementEnabled { get; }
    public MatchSnapshot PreviousSnapshot { get; private set; }
    public MatchSnapshot CurrentSnapshot { get; private set; }
    public float RenderAlpha => Math.Clamp(_accumulatedSeconds / Tuning.TickSeconds, 0f, 1f);

    /// <summary>
    /// The eight outfielders a default match has, in the order they are created: Home fixo, left ala, right ala,
    /// pivo, then Away the same. Squads are not data yet, so this is the only way in.
    /// </summary>
    public static IReadOnlyList<PlayerAttributes> DefaultSquad { get; } =
    [
        new(4, 4, 4, 4, 4, 4, 4), PlayerAttributes.DefaultOutfield, new(15, 15, 15, 15, 15, 15, 15), PlayerAttributes.DefaultOutfield,
        new(4, 4, 4, 4, 4, 4, 4), PlayerAttributes.DefaultOutfield, new(15, 15, 15, 15, 15, 15, 15), PlayerAttributes.DefaultOutfield
    ];

    /// <summary>What Home's outfielders are called when nobody names them, in the order of <see cref="DefaultSquad"/>.</summary>
    private static readonly string[] DefaultHomeNames = ["Mara", "Rook", "Vale", "Tavi"];

    public static MatchEngine CreateDefault(
        PhysicsTuning? tuning = null,
        bool opponentMovementEnabled = true,
        IReadOnlyList<PlayerAttributes>? outfieldAttributes = null,
        int seed = 0,
        TeamSide? userControlledTeam = TeamSide.Home,
        bool startWithKickoff = false,
        int userCount = 1,
        IReadOnlyList<string>? homeNames = null)
    {
        if (userCount is not (1 or 2))
        {
            // ponytail: the relay itself counts in turn for any number; three and four people need the stable
            // assignment of docs "Multiplayer ownership" and a way to tell them apart on the screen.
            throw new ArgumentOutOfRangeException(nameof(userCount), userCount, "One or two people can play.");
        }

        tuning ??= PhysicsTuning.Default;
        var field = FieldDimensions.Default;
        var squad = outfieldAttributes ?? DefaultSquad;
        if (squad.Count != 8)
        {
            throw new ArgumentException("Eight outfield attribute sets are required.", nameof(outfieldAttributes));
        }

        var names = homeNames ?? DefaultHomeNames;
        if (names.Count != 4)
        {
            throw new ArgumentException("Four Home outfield names are required.", nameof(homeNames));
        }

        var players = new List<PlayerState>
        {
            CreatePlayer(1, names[0], 10, TeamSide.Home, FutsalOutfieldRole.Fixo, new Vector2(-12f, 0f), tuning, Azimuth.East, squad[0]),
            CreatePlayer(2, names[1], 6, TeamSide.Home, FutsalOutfieldRole.LeftAla, new Vector2(-7f, -5f), tuning, Azimuth.East, squad[1]),
            CreatePlayer(3, names[2], 8, TeamSide.Home, FutsalOutfieldRole.RightAla, new Vector2(-7f, 5f), tuning, Azimuth.East, squad[2]),
            CreatePlayer(9, names[3], 9, TeamSide.Home, FutsalOutfieldRole.Pivo, new Vector2(-2.5f, 0f), tuning, Azimuth.East, squad[3]),
            CreatePlayer(4, "Kade", 9, TeamSide.Away, FutsalOutfieldRole.Fixo, new Vector2(12f, 0f), tuning, Azimuth.West, squad[4]),
            CreatePlayer(5, "Neri", 7, TeamSide.Away, FutsalOutfieldRole.LeftAla, new Vector2(7f, 5f), tuning, Azimuth.West, squad[5]),
            CreatePlayer(6, "Sol", 11, TeamSide.Away, FutsalOutfieldRole.RightAla, new Vector2(7f, -5f), tuning, Azimuth.West, squad[6]),
            CreatePlayer(10, "Bram", 10, TeamSide.Away, FutsalOutfieldRole.Pivo, new Vector2(2.5f, 0f), tuning, Azimuth.West, squad[7]),
            CreateGoalkeeper(
                7,
                "Ivo",
                1,
                TeamSide.Home,
                new Vector2(field.Left + tuning.GoalkeeperGoalLineOffset, 0f),
                tuning),
            CreateGoalkeeper(
                8,
                "Orin",
                1,
                TeamSide.Away,
                new Vector2(field.Right - tuning.GoalkeeperGoalLineOffset, 0f),
                tuning)
        };
        players[0].HasPossession = true;

        var ball = new BallState
        {
            Radius = tuning.BallRadius,
            Position = players[0].Position + players[0].Facing.ToUnitVector() * tuning.DribbleLeadDistance,
            PossessorId = players[0].Id,
            ControlKind = BallControlKind.Feet
        };

        var engine = new MatchEngine(
            // With nobody playing there is no active player; 0 is no player's id.
            new MatchState(field, players, ball, activePlayerId: userControlledTeam is null ? 0 : 1, secondUserPlayerId: userCount == 2 ? 2 : null) { Seed = seed },
            tuning,
            userControlledTeam,
            opponentMovementEnabled: opponentMovementEnabled);
        if (startWithKickoff)
        {
            // Without this a match opens with the Home fixo on the ball nine metres from its own goal,
            // which the scenarios are built on. Home takes it because Away takes the second half's.
            // The turn starts before the first person, so the first kickoff is theirs.
            engine.State.LeadUser = userCount - 1;
            engine.StopForRestart(new MatchEvent(
                MatchEventType.None,
                RestartKind.Kickoff,
                TeamSide.Home,
                Position: Vector2.Zero,
                Description: "Kickoff to Home."));
            engine.ResetForKickoff(TeamSide.Home);
            engine.UpdateUntakenRestart();
            engine.CurrentSnapshot = MatchSnapshot.FromState(engine.State);
            engine.PreviousSnapshot = engine.CurrentSnapshot;
        }

        return engine;
    }

    public int Step(float deltaSeconds, PlayerInput input)
    {
        if (deltaSeconds <= 0f)
        {
            return 0;
        }

        _accumulatedSeconds += deltaSeconds;
        var ticks = 0;
        while (_accumulatedSeconds >= Tuning.TickSeconds)
        {
            AdvanceOneTick(PlayerControlFrame.ForPlayer(State.ActivePlayerId, input));
            _accumulatedSeconds -= Tuning.TickSeconds;
            ticks++;
        }

        return ticks;
    }

    public int Step(float deltaSeconds, PlayerInputBuffer inputBuffer)
    {
        ArgumentNullException.ThrowIfNull(inputBuffer);
        if (deltaSeconds <= 0f)
        {
            return 0;
        }

        _accumulatedSeconds += deltaSeconds;
        var ticks = 0;
        while (_accumulatedSeconds >= Tuning.TickSeconds)
        {
            AdvanceOneTick(PlayerControlFrame.ForPlayer(
                State.ActivePlayerId,
                inputBuffer.ConsumeForTick()));
            _accumulatedSeconds -= Tuning.TickSeconds;
            ticks++;
        }

        return ticks;
    }

    /// <summary>
    /// Advances the fixed-tick simulation while autonomous brains fill every outfield slot not assigned to the active user.
    /// </summary>
    /// <param name="deltaSeconds">Elapsed presentation time to add to the fixed-tick accumulator.</param>
    /// <param name="inputBuffer">The active user's buffered input.</param>
    /// <param name="computerPlayers">The controller that supplies unassigned outfield inputs.</param>
    /// <param name="afterTick">Called with the snapshot after each tick, for anything that must see every tick.</param>
    /// <returns>The number of fixed simulation ticks processed.</returns>
    public int Step(
        float deltaSeconds,
        PlayerInputBuffer inputBuffer,
        ComputerPlayerController computerPlayers,
        Action<MatchSnapshot>? afterTick = null,
        PlayerInputBuffer? redBuffer = null)
    {
        ArgumentNullException.ThrowIfNull(inputBuffer);
        _redBuffer = redBuffer;
        return Step(deltaSeconds, [inputBuffer], computerPlayers, afterTick);
    }

    /// <summary>
    /// Advances the fixed-tick simulation with one buffered input per person; each goes to the player that person
    /// has at that tick, and autonomous brains fill the other outfield slots.
    /// </summary>
    /// <param name="deltaSeconds">Elapsed presentation time to add to the fixed-tick accumulator.</param>
    /// <param name="inputBuffers">One buffer per person, in the order of <see cref="MatchState.UserPlayerIds"/>.</param>
    /// <param name="computerPlayers">The controller that supplies unassigned outfield inputs.</param>
    /// <param name="afterTick">Called with the snapshot after each tick, for anything that must see every tick.</param>
    /// <returns>The number of fixed simulation ticks processed.</returns>
    public int Step(
        float deltaSeconds,
        IReadOnlyList<PlayerInputBuffer> inputBuffers,
        ComputerPlayerController computerPlayers,
        Action<MatchSnapshot>? afterTick = null)
    {
        ArgumentNullException.ThrowIfNull(inputBuffers);
        ArgumentNullException.ThrowIfNull(computerPlayers);
        if (deltaSeconds <= 0f)
        {
            return 0;
        }

        _accumulatedSeconds += deltaSeconds;
        var ticks = 0;
        while (_accumulatedSeconds >= Tuning.TickSeconds)
        {
            // The person on Red in a duel is not one of State.UserPlayerIds; CreateControlFrame adds this input.
            _redInput = RedId is null ? null : _redBuffer?.ConsumeForTick();
            AdvanceOneTick(CreateControlFrame([.. inputBuffers.Select(buffer => buffer.ConsumeForTick())], computerPlayers));
            afterTick?.Invoke(CurrentSnapshot);
            _accumulatedSeconds -= Tuning.TickSeconds;
            ticks++;
        }

        return ticks;
    }

    public void StepTick(PlayerInput input)
    {
        AdvanceOneTick(PlayerControlFrame.ForPlayer(State.ActivePlayerId, input));
        _accumulatedSeconds = 0f;
    }

    /// <summary>
    /// Advances exactly one authoritative tick using simultaneous per-player inputs.
    /// </summary>
    /// <param name="frame">The resolved control frame for this tick.</param>
    public void StepTick(PlayerControlFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        AdvanceOneTick(frame);
        _accumulatedSeconds = 0f;
    }

    /// <summary>
    /// Advances exactly one authoritative tick while autonomous brains fill slots not assigned to the active user.
    /// </summary>
    /// <param name="input">The active user's input.</param>
    /// <param name="computerPlayers">The controller that supplies unassigned outfield inputs.</param>
    public void StepTick(PlayerInput input, ComputerPlayerController computerPlayers)
    {
        StepTick(CreateControlFrame([input], computerPlayers));
    }

    /// <summary>
    /// The control frame for the next tick: each person's input on the player that person has now, and a decision
    /// from the computer for every other outfielder. Call it once per tick; stepping the same frames through a new
    /// match with the same seed replays it.
    /// </summary>
    /// <param name="userInputs">One input per person, in the order of <see cref="MatchState.UserPlayerIds"/>.</param>
    /// <param name="computerPlayers">The controller that supplies unassigned outfield inputs.</param>
    /// <returns>The frame to give <see cref="StepTick(PlayerControlFrame)"/>.</returns>
    /// <exception cref="ArgumentException">The number of inputs is not the number of people.</exception>
    public PlayerControlFrame CreateControlFrame(IReadOnlyList<PlayerInput> userInputs, ComputerPlayerController computerPlayers)
    {
        ArgumentNullException.ThrowIfNull(userInputs);
        ArgumentNullException.ThrowIfNull(computerPlayers);
        if (userInputs.Count != State.UserPlayerIds.Count)
        {
            throw new ArgumentException($"{State.UserPlayerIds.Count} people play, but there are {userInputs.Count} inputs.", nameof(userInputs));
        }

        var assignedInputs = new Dictionary<int, PlayerInput>();
        for (var user = 0; user < userInputs.Count; user++)
        {
            var input = userInputs[user];
            _userButtonDown[user] = input.ActionDown;
            _userButtonIgnored[user] &= input.ActionDown;
            assignedInputs.Add(
                State.UserPlayerIds[user],
                _userButtonIgnored[user] ? input with { ActionDown = false } : input);
        }

        if (RedId is int redId && _redInput is { } redInput)
        {
            assignedInputs[redId] = redInput;
        }

        ContinueRun(assignedInputs);
        return computerPlayers.CreateControlFrame(CurrentSnapshot, assignedInputs);
    }

    public MatchSnapshot GetRenderSnapshot()
    {
        if (CurrentSnapshot.IsBallOutOfPlay || CurrentSnapshot.Period != PreviousSnapshot.Period)
            return CurrentSnapshot;
        return MatchSnapshot.Interpolate(PreviousSnapshot, CurrentSnapshot, RenderAlpha);
    }

    public void ApplyTuning(PhysicsTuning tuning)
    {
        Tuning = tuning;
        State.SlideFoul = new SlideFoulRule(tuning.SlideFoulBehindDot, tuning.SlideTackleHitDistance + tuning.FootReach);
        State.Ball.Radius = tuning.BallRadius;

        foreach (var player in State.Players)
        {
            var speed01 = player.Attributes.Speed01;
            player.Radius = tuning.PlayerRadius;
            player.MaxSpeedPerTick = player.IsGoalkeeper
                ? tuning.GoalkeeperMaxSpeedPerTick
                : tuning.PlayerMaxSpeedPerTick * Lerp(0.82f, 1.1f, speed01);
            player.AccelerationPerTick = player.IsGoalkeeper
                ? tuning.GoalkeeperAccelerationPerTick
                : tuning.PlayerAccelerationPerTick;
            player.FrictionPerTick = tuning.PlayerFrictionPerTick;
        }
    }

    private void AdvanceOneTick(PlayerControlFrame frame)
    {
        if (Result != Attempt.Live) return;
        ValidateControlFrame(frame);
        PreviousSnapshot = CurrentSnapshot;
        if (_tackler is { } defender)
        {
            _tackler = null;
            var kit = Kit(defender);
            if (CanTackle(defender) && State.Ball.PossessorId is int carrierId && InRange(defender, carrierId))
            {
                var carrier = State.Players.Single(p => p.HasPossession);
                kit.Origin = defender.Position;
                kit.Tackle = State.Tick;
                if (kit.FuelTackle)
                {
                    kit.Dribble = State.Tick - DribbleRechargeTicks;
                }
                KnockBallLoose(carrier, defender);
                State.Ball.Velocity = SafeNormalize(defender.Position - State.Ball.Position, defender.Facing.ToUnitVector()) * Tuning.PassSpeedPerTick;
                State.AddFeedback(GameplayFeedbackType.TackleStarted, defender, defender.Position, SafeNormalize(carrier.Position - defender.Position, defender.Facing.ToUnitVector()), 1f);
            }
        }
        SimulateTick(frame);
        CheckExchange();
        if (Duel) UpdateRed();
        _quickPass = null;
        keyboardShooter = null;
        if (State.IsBallOutOfPlay || State.Ball.PossessorId != _dribbler ||
            (State.ActivePlayerId != _dribbler && RedId != _dribbler) || State.Tick - _dribbleStart >= dodgeDuration)
            _dribbler = null;
        // Again after the tick, so a taker's first decision already knows that this is a restart.
        UpdateUntakenRestart();
        CurrentSnapshot = MatchSnapshot.FromState(State);
    }

    private void UpdateUntakenRestart()
    {
        State.RestartTakerId = _restartWallTicks > 0
            ? State.Players.FirstOrDefault(player => player.HasPossession && player.Team == _restartWallTeam)?.Id
            : null;
        State.UntakenRestart = State.RestartTakerId is null ? RestartKind.None : _restartWallKind;
    }

    private void SimulateTick(PlayerControlFrame frame)
    {
        State.Tick++;

        if (State.IsBallOutOfPlay)
        {
            if (State.IsMatchOver)
            {
                return;
            }

            // Futsal uses a stopped clock, so match time does not advance here.
            HoldActionsDuringStoppage(frame);
            State.RestartTicksRemaining--;
            if (State.RestartTicksRemaining <= 0)
            {
                ResumeFromRestart();
            }

            return;
        }

        if (!IsPractice) State.ClockSeconds += Tuning.TickSeconds;
        if (State.ClockSeconds >= Tuning.HalfLengthSeconds * State.Period)
        {
            EndPeriod();
            return;
        }

        State.LastEvent = MatchEvent.None;
        _restartNotToScoreUntouched &= !State.Ball.IsPossessed;
        if (State.LastTouchTeam != _goalkeeperBarredTeam)
        {
            _goalkeeperBarredTeam = null;
        }

        foreach (var player in State.Players)
        {
            player.KickAnimation01 = Math.Max(
                0f,
                player.KickAnimation01 - 1f / Math.Max(1, Tuning.KickAnimationTicks));
        }

        _ballCollectionCooldownTicks = Math.Max(0, _ballCollectionCooldownTicks - 1);
        if (State.Ball.IsPossessed || State.IsBallOutOfPlay)
        {
            // The pass is over once anyone has the ball or it has left the court.
            _passReceiverId = null;
        }

        _newPossessionProtectionTicks = Math.Max(0, _newPossessionProtectionTicks - 1);
        _releasedByCollectionBlockTicks = Math.Max(0, _releasedByCollectionBlockTicks - 1);
        if (_releasedByCollectionBlockTicks == 0)
        {
            _releasedByPlayerId = null;
        }

        if (_restartWallTicks > 0)
        {
            var takerStillOnTheSpot = State.Players.Any(player => player.HasPossession && player.Team == _restartWallTeam)
                && Vector2.Distance(State.Ball.Position, _restartWallSpot) <= _restartPlayedDistance;
            _restartWallTicks = takerStillOnTheSpot ? _restartWallTicks - 1 : 0;
            if (takerStillOnTheSpot && _restartWallTicks == 0)
            {
                GiveRestartToOtherTeam();
                return;
            }
        }

        UpdateUntakenRestart();
        foreach (var playerId in frame.PlayerIds)
        {
            var controlledPlayer = State.Players.Single(player => player.Id == playerId);
            // A restart is kicked, not run in: until the ball is played the taker stands and the stick only aims.
            var takesRestart = State.RestartTakerId == controlledPlayer.Id && _spotKickTakerId is null;
            var standing = controlledPlayer.Position;
            var aimed = controlledPlayer.Facing;
            var move = frame.GetInputOrEmpty(playerId).NormalizedMove;
            if (controlledPlayer.Id == _passReceiverId
                && (_passReceiverChangedHands || controlledPlayer.Id == RedId))
            {
                // Control moves to the receiver at the kick, while the person still holds the stick where the
                // passer was going. Steered by it, the receiver ran off the ball's line and the pass rolled out
                // of play. Until the pass ends he comes to meet the ball, and the stick is his from his first touch.
                // A person who already had the receiver when the pass was played keeps the stick.
                var toBall = State.Ball.Position - controlledPlayer.Position;
                move = toBall.LengthSquared() > 0.0001f ? Vector2.Normalize(toBall) : Vector2.Zero;
            }

            MoveControlledPlayer(controlledPlayer, move);
            if (takesRestart)
            {
                controlledPlayer.Position = standing;
                controlledPlayer.Velocity = Vector2.Zero;
                if (_restartWallKind != RestartKind.Kickoff
                    && Vector2.Dot(controlledPlayer.Facing.ToUnitVector(), _restartWallInward) < -0.01f)
                {
                    // Aiming off the court would put the ball straight back out.
                    controlledPlayer.Facing = aimed;
                }
            }

            if (_restartWallTicks > 0 && _spotKickTakerId == controlledPlayer.Id)
            {
                // The stick only aims a penalty or 10 m kick.
                controlledPlayer.Position = _restartWallSpot - _restartWallInward * Tuning.DribbleLeadDistance;
                controlledPlayer.Velocity = Vector2.Zero;
            }
            else if (_restartWallTicks > 0 && (controlledPlayer.Team != _restartWallTeam || _spotKickTakerId is not null))
            {
                KeepAwayFromRestart(controlledPlayer);
            }

            // After the wall: beside a line it can push a player off the court.
            ResolvePlayerBounds(controlledPlayer);
        }

        MoveGoalkeepers();

        var releasedBallThisTick = ProcessPlayerActions(frame);

        if (!releasedBallThisTick && TryAutoDistributeGoalkeeper())
        {
            releasedBallThisTick = true;
        }

        if (State.IsBallOutOfPlay)
        {
            // The goalkeeper ran out the count.
            return;
        }

        var possessor = State.Players.FirstOrDefault(player => player.HasPossession);
        FollowTheBallWhenDefending(possessor);
        if (possessor is not null)
        {
            ControlBall(possessor);
            if (possessor.HasPossession && !possessor.IsGoalkeeper)
            {
                TryGoalkeeperCatch(State.Ball.Position);
            }
        }
        else if (!releasedBallThisTick)
        {
            var aftertouchInput = _aftertouchPlayerId is int aftertouchPlayerId
                ? frame.GetInputOrEmpty(aftertouchPlayerId).NormalizedMove
                : Vector2.Zero;
            ApplyAftertouchInput(aftertouchInput);
            var previousBallPosition = State.Ball.Position;
            MoveLooseBall();
            if (!TryGoalkeeperCatch(previousBallPosition))
            {
                TryCollectBall();
            }
        }

        if (State.IsBallOutOfPlay)
        {
            // A back-pass stopped play; a slider must not reach the player placed for the free kick.
            return;
        }

        foreach (var slidingPlayer in State.Players
                     .Where(player => player.IsSliding)
                     .OrderBy(player => player.Id))
        {
            HandleSlidingBallInteraction(slidingPlayer);
            if (State.IsBallOutOfPlay)
            {
                // A foul stopped play; a second slider must not reach the player placed for the free kick.
                break;
            }
        }

        if (IsPractice) CheckPractice();
        else CheckBallRules();
    }

    private void ValidateControlFrame(PlayerControlFrame frame)
    {
        foreach (var playerId in frame.PlayerIds)
        {
            if (!State.Players.Any(player => player.Id == playerId))
            {
                throw new ArgumentException(
                    $"Control frame references player {playerId}, who is not in this match.",
                    nameof(frame));
            }
        }
    }

    private bool ProcessPlayerActions(PlayerControlFrame frame)
    {
        var playerIds = frame.PlayerIds
            .Concat(_playerActionStates.Keys)
            .Distinct()
            .OrderBy(playerId => playerId)
            .ToArray();
        var releasedBallThisTick = false;

        foreach (var playerId in playerIds)
        {
            var player = State.Players.FirstOrDefault(candidate => candidate.Id == playerId);
            if (player is null)
            {
                _playerActionStates.Remove(playerId);
                continue;
            }

            var input = frame.GetInputOrEmpty(playerId);
            if (!_playerActionStates.TryGetValue(playerId, out var actionState))
            {
                actionState = new PlayerActionInputState();
                _playerActionStates.Add(playerId, actionState);
            }

            releasedBallThisTick |= ProcessPlayerAction(player, input, actionState);
        }

        return releasedBallThisTick;
    }

    private bool ProcessPlayerAction(
        PlayerState player,
        PlayerInput input,
        PlayerActionInputState actionState)
    {
        if (_quickPass is { } receiver && receiver.Team == player.Team && (player.Id == State.ActivePlayerId || player.Id == RedId)
            && player.HasPossession && !input.ActionDown && !actionState.PreviousActionDown)
        {
            PassBall(player, receiver);
            return true;
        }

        var actionPressed = !actionState.PreviousActionDown && input.ActionDown;
        var actionReleased = actionState.PreviousActionDown && !input.ActionDown;
        if (actionPressed)
        {
            actionState.ActionCommittedThisHold = false;
            if (player.HasPossession)
            {
                State.AddFeedback(
                    GameplayFeedbackType.ActionAccepted,
                    player,
                    player.Position,
                    player.Facing.ToUnitVector(),
                    0.32f);
            }
        }

        if (actionPressed
            && player.Role == PlayerRole.Outfield
            && !player.HasPossession
            && !player.IsSliding
            && !player.IsRecoveringFromSlide)
        {
            StartSlidingTackle(player);
            actionState.ActionCommittedThisHold = true;
        }

        var releasedBallThisTick = false;
        if (input.ActionDown)
        {
            actionState.ActionHeldTicks = Math.Min(
                actionState.ActionHeldTicks + 1,
                Tuning.MaxKickHoldTicks);
            player.ActionCharge01 = !actionState.ActionCommittedThisHold && player.HasPossession
                ? Math.Clamp((float)actionState.ActionHeldTicks / (Tuning.TapPassMaxTicks + 1), 0f, 1f)
                : 0f;

            if (!actionState.ActionCommittedThisHold
                && player.HasPossession
                && (player.Id == keyboardShooter || actionState.ActionHeldTicks > Tuning.TapPassMaxTicks))
            {
                KickBall(player);
                actionState.ActionCommittedThisHold = true;
                _shotTeamWhileActionHeld = player.Team;
                _shotActionPlayerId = player.Id;
                releasedBallThisTick = true;
            }
        }

        if (actionReleased)
        {
            // Releasing without the ball does nothing: the only tackle is the slide started on the press.
            if (!actionState.ActionCommittedThisHold && player.HasPossession)
            {
                UseAction(player, actionState.ActionHeldTicks);
                releasedBallThisTick = true;
            }

            actionState.ActionCommittedThisHold = false;
            actionState.ActionHeldTicks = 0;
            player.ActionCharge01 = 0f;
            if (_shotActionPlayerId == player.Id)
            {
                _shotTeamWhileActionHeld = null;
                _shotActionPlayerId = null;
            }
        }

        actionState.PreviousActionDown = input.ActionDown;
        return releasedBallThisTick;
    }

    // The teams change ends as a turn of the view only (MatchSnapshot.AsSeen): Home defends the west goal all match.
    // ponytail: no penalty shoot-out; add it with competition modes.
    private void EndPeriod()
    {
        if (State.Period >= 2)
        {
            StopForRestart(new MatchEvent(
                MatchEventType.FullTime,
                RestartKind.None,
                Team: null,
                Position: State.Ball.Position,
                Description: $"Full time: Home {State.HomeScore} - {State.AwayScore} Away."));
            State.IsMatchOver = true;
            return;
        }

        State.Period++;
        State.HomeFouls = 0;
        State.AwayFouls = 0;
        StopForRestart(new MatchEvent(
            MatchEventType.HalfTime,
            RestartKind.Kickoff,
            Team: null,
            Position: Vector2.Zero,
            Description: "Half-time."));
        // Home takes the opening kickoff, so Away starts the second half.
        ResetForKickoff(TeamSide.Away);
    }

    public void ResumeFromRestart()
    {
        if (!State.IsBallOutOfPlay || State.IsMatchOver)
        {
            return;
        }

        State.IsBallOutOfPlay = false;
        State.RestartTicksRemaining = 0;
        State.LastEvent = MatchEvent.None;
    }

    /// <summary>
    /// Keeps a button that is held through a stoppage from reading as a fresh press when play resumes,
    /// which would fire an unintended pass, shot or slide on the first live tick.
    /// </summary>
    private void HoldActionsDuringStoppage(PlayerControlFrame frame)
    {
        foreach (var playerId in frame.PlayerIds)
        {
            if (!_playerActionStates.TryGetValue(playerId, out var actionState))
            {
                actionState = new PlayerActionInputState();
                _playerActionStates.Add(playerId, actionState);
            }

            var actionDown = frame.GetInputOrEmpty(playerId).ActionDown;
            actionState.PreviousActionDown = actionDown;
            actionState.ActionCommittedThisHold = actionDown;
            actionState.ActionHeldTicks = 0;
        }
    }

    internal static Vector2 GuideRun(Vector2 stick, Vector2 normal, Vector2 delta, Vector2 velocity)
    {
        float distance = delta.Length();
        if (stick == Vector2.Zero || distance < .05f || distance > 7f) return normal;
        var intercept = delta + velocity * Math.Min(8f, distance * 2.5f);
        if (intercept.LengthSquared() < .01f) return normal;
        var aim = Vector2.Normalize(intercept);
        float alignment = Vector2.Dot(Vector2.Normalize(stick), aim);
        if (alignment < .65f) return normal;
        return Vector2.Normalize(Vector2.Lerp(normal, aim, .45f));
    }

    private void MoveControlledPlayer(PlayerState player, Vector2 move)
    {
        if (!OpponentMovementEnabled && player.Team != UserControlledTeam)
        {
            player.Velocity = Vector2.Zero;
            return;
        }

        if (player.IsGoalkeeper)
        {
            // In the classic Sensible control model the goalkeeper is not an extra
            // freely selected runner. Directional input only aims a held-ball release.
            if (IsHoldingBallInHands(player) && move.LengthSquared() > 0.0001f)
            {
                var aimed = player.Facing;
                player.Facing = Azimuth.FromVector(move).Quantized(8);
                if (FacesOwnGoalLine(player))
                {
                    player.Facing = aimed;
                }
            }

            player.Velocity = Vector2.Zero;
            return;
        }

        if (player.IsSliding)
        {
            player.Position += player.Velocity * MovementScale(player);
            player.SlideTicksRemaining--;
            if (player.SlideTicksRemaining <= 0)
            {
                player.SlideTicksRemaining = 0;
                player.SlideRecoveryTicksRemaining = Tuning.SlideRecoveryTicks;
                player.Velocity = Vector2.Zero;
            }

            return;
        }

        if (player.IsRecoveringFromSlide)
        {
            player.SlideRecoveryTicksRemaining--;
            player.Velocity = Vector2.Zero;
            return;
        }

        if (move.LengthSquared() <= 0.0001f)
        {
            player.Velocity = Approach(player.Velocity, Vector2.Zero, Tuning.PlayerDecelerationPerTick);
        }
        else
        {
            player.Facing = Azimuth.FromVector(move).Quantized(8);
            var desiredDirection = player.Facing.ToUnitVector();
            if (!State.Ball.IsPossessed && !State.IsBallOutOfPlay && Kit(player).Help &&
                (player.Id == State.ActivePlayerId || player.Id == RedId) && player.Id != _passReceiverId)
                desiredDirection = GuideRun(move, desiredDirection, State.Ball.Position - player.Position, State.Ball.Velocity);
            var runningFactor = HumanTeam(player.Team) ? 0.8f * 1.05f : 0.8f;
            var standardPace = Tuning.PlayerMaxSpeedPerTick * Lerp(0.82f, 1.1f, PlayerAttributes.DefaultOutfield.Speed01);
            var kit = Kit(player);
            bool sprinting = player.Id == Sprinter || player.Id == Red.Sprint;
            bool turboDash = sprinting && player.Id == Dribbler && kit.InMixWithRow(11, 0);
            var pace = sprinting ? player.MaxSpeedPerTick * kit.DashSpeed
                : standardPace * runningFactor;
            if (player.Id == Dribbler && (!sprinting || turboDash)) pace *= kit.DribbleSpeed;
            var desiredVelocity = desiredDirection * pace;
            var response = ComputePlayerMovementResponse(player, desiredDirection);
            // Reach the combined speed within the short dash even from a standing start.
            if (turboDash) response = Math.Max(response, pace / 12f);
            player.Velocity = Approach(player.Velocity, desiredVelocity, response);
        }

        player.Position += player.Velocity * MovementScale(player);
    }

    private void MoveGoalkeepers()
    {
        var field = State.Field;
        _ticksSinceBallReleased = State.Ball.IsPossessed ? int.MaxValue / 2 : _ticksSinceBallReleased + 1;
        foreach (var goalkeeper in State.Players.Where(player => player.IsGoalkeeper))
        {
            if (!OpponentMovementEnabled && goalkeeper.Team != UserControlledTeam)
            {
                goalkeeper.Velocity = Vector2.Zero;
                continue;
            }

            if (goalkeeper.HasPossession)
            {
                goalkeeper.Velocity = Vector2.Zero;
                continue;
            }

            var attributes = goalkeeper.GoalkeeperAttributes ?? GoalkeeperAttributes.Default;
            var target = GoalkeeperGuardPosition(goalkeeper, attributes, out var isSavingShot);
            var response = Tuning.GoalkeeperAccelerationPerTick * Lerp(0.8f, 1.2f, attributes.Reflexes01);

            // A shot is read late: the goalkeeper holds its ground for a reaction time before stepping across.
            var reactionTicks = Tuning.GoalkeeperReactionTicks * Lerp(1.25f, 0.75f, attributes.Reflexes01);
            var boosted = Incoming(goalkeeper) && isSavingShot;
            if (boosted) response *= 2.4f;
            var desiredVelocity = !boosted && isSavingShot && _ticksSinceBallReleased < reactionTicks
                ? Vector2.Zero
                : SafeNormalize(target - goalkeeper.Position, goalkeeper.Facing.ToUnitVector())
                    * Tuning.GoalkeeperMaxSpeedPerTick * (boosted ? 1.8f : 1f);
            goalkeeper.Velocity = Approach(goalkeeper.Velocity, desiredVelocity, response);

            var step = goalkeeper.Velocity * MovementScale(goalkeeper);
            if (Vector2.DistanceSquared(goalkeeper.Position, target) <= step.LengthSquared())
            {
                goalkeeper.Position = target;
                goalkeeper.Velocity = Vector2.Zero;
            }
            else
            {
                goalkeeper.Position += step;
            }

            var toBall = State.Ball.Position - goalkeeper.Position;
            if (toBall.LengthSquared() > 0.0001f)
            {
                goalkeeper.Facing = Azimuth.FromVector(toBall).Quantized(8);
            }

            ResolveGoalkeeperZone(goalkeeper);
        }
    }

    /// <summary>
    /// Places the goalkeeper on the line from the goal centre to the ball: out toward the edge of its
    /// reach while the ball is far away, back near its line as the ball comes within shooting range.
    /// </summary>
    private Vector2 GoalkeeperGuardPosition(
        PlayerState goalkeeper,
        GoalkeeperAttributes attributes,
        out bool isSavingShot)
    {
        isSavingShot = false;
        var field = State.Field;
        var isHome = goalkeeper.Team == TeamSide.Home;
        var goalCentre = new Vector2(isHome ? field.Left : field.Right, 0f);
        var outward = isHome ? Vector2.UnitX : -Vector2.UnitX;
        // A dead ball is claimed only where the goalkeeper is allowed to stand.
        var ballFromGoal = State.Ball.Position - goalCentre;
        var ballDepth = Vector2.Dot(ballFromGoal, outward);
        if (!State.Ball.IsPossessed
            && State.Ball.Velocity.Length() < Tuning.GoalkeeperClaimBallSpeedPerTick
            && ballDepth >= 0f
            && ballDepth <= Tuning.GoalkeeperMaxAdvanceDistance
            && MathF.Abs(ballFromGoal.Y) <= field.GoalWidth * 0.5f + Tuning.GoalkeeperLateralPadding)
        {
            return State.Ball.Position;
        }

        // A loose ball travelling at this goal is a shot to save: step across to the nearest point of its path.
        var ballSpeedTowardGoal = -Vector2.Dot(State.Ball.Velocity, outward);
        if (!State.Ball.IsPossessed && ballSpeedTowardGoal > Tuning.GoalkeeperClaimBallSpeedPerTick)
        {
            var ticksToGoalLine = MathF.Abs(State.Ball.Position.X - goalCentre.X) / ballSpeedTowardGoal;
            var crossing = State.Ball.Position + State.Ball.Velocity * ticksToGoalLine;
            if (MathF.Abs(crossing.Y) <= field.GoalWidth * 0.5f + Tuning.GoalkeeperLateralPadding)
            {
                isSavingShot = true;
                return ClosestPointOnSegment(goalkeeper.Position, State.Ball.Position, crossing);
            }
        }

        var toBall = State.Ball.Position - goalCentre;
        var ballDistance = toBall.Length();
        var advance01 = Math.Clamp(
            (ballDistance - Tuning.GoalkeeperRetreatBallDistance)
                / MathF.Max(0.01f, Tuning.GoalkeeperAdvanceBallDistance - Tuning.GoalkeeperRetreatBallDistance),
            0f,
            1f);
        var advance = Lerp(
            Tuning.GoalkeeperGoalLineOffset,
            Tuning.GoalkeeperMaxAdvanceDistance,
            advance01 * (0.75f + attributes.Positioning01 * 0.25f));
        var offset = SafeNormalize(toBall, outward) * advance;

        // Even with the ball on the byline the goalkeeper stays a step off its line, at the near post.
        var depth = MathF.Max(Tuning.GoalkeeperGoalLineOffset * 0.5f, Vector2.Dot(offset, outward));
        return new Vector2(
            goalCentre.X + outward.X * depth,
            Math.Clamp(
                offset.Y,
                field.GoalTop - Tuning.GoalkeeperLateralPadding,
                field.GoalBottom + Tuning.GoalkeeperLateralPadding));
    }

    private bool TryAutoDistributeGoalkeeper()
    {
        var goalkeeper = State.Players.FirstOrDefault(IsHoldingBallInHands);
        if (goalkeeper is null)
        {
            _goalkeeperPossessionTicks = 0;
            return false;
        }

        _goalkeeperPossessionTicks++;
        if (_goalkeeperPossessionTicks >= Tuning.GoalkeeperUserDistributionTimeoutTicks)
        {
            AwardIndirectFreeKickAgainst(goalkeeper, MatchEventType.FourSeconds, "Four seconds.");
            return false;
        }

        // A person's goalkeeper waits for the person.
        if (HumanTeam(goalkeeper.Team)
            || _goalkeeperPossessionTicks < Tuning.GoalkeeperAiDistributionDelayTicks)
        {
            return false;
        }

        var target = FindGoalkeeperDistributionTarget(goalkeeper);
        if (target is not null)
        {
            goalkeeper.Facing = Azimuth.FromVector(target.Position - goalkeeper.Position).Quantized(8);
            PassBall(goalkeeper);
        }
        else
        {
            KickBall(goalkeeper);
        }

        return true;
    }

    private PlayerState? FindGoalkeeperDistributionTarget(PlayerState goalkeeper)
    {
        return State.Players
            .Where(player => player.Team == goalkeeper.Team && player.Role == PlayerRole.Outfield)
            .Where(player => !IsHeadingIntoGoalOf(goalkeeper.Team, goalkeeper.Position, player.Position - goalkeeper.Position))
            .OrderBy(player => Vector2.DistanceSquared(player.Position, goalkeeper.Position))
            .ThenBy(player => player.Id)
            .FirstOrDefault();
    }

    private float ComputePlayerMovementResponse(PlayerState player, Vector2 desiredDirection)
    {
        var speed = player.Velocity.Length();
        var speed01 = Math.Clamp(speed / MathF.Max(0.0001f, player.MaxSpeedPerTick), 0f, 1f);
        var forwardAcceleration = Lerp(
            Tuning.PlayerBurstAccelerationPerTick,
            Tuning.PlayerSustainAccelerationPerTick,
            speed01);
        if (speed <= 0.0001f)
        {
            return Math.Max(0f, forwardAcceleration);
        }

        var currentDirection = player.Velocity / speed;
        var alignment = Math.Clamp(Vector2.Dot(currentDirection, desiredDirection), -1f, 1f);
        if (alignment >= 0f)
        {
            // Digital football controls need intent to read quickly. Momentum still rounds the path,
            // but lateral steering cannot inherit the sluggish top-speed acceleration rate.
            var turn01 = MathF.Pow(1f - alignment, 0.75f);
            return Math.Max(0f, Lerp(forwardAcceleration, Tuning.PlayerTurnAccelerationPerTick, turn01));
        }

        return Math.Max(
            0f,
            Lerp(Tuning.PlayerTurnAccelerationPerTick, Tuning.PlayerReverseAccelerationPerTick, -alignment));
    }

    private void ControlBall(PlayerState player)
    {
        if (IsHoldingBallInHands(player))
        {
            HoldBallInGoalkeeperHands(player);
            return;
        }

        if (player.Id == _dribbler && State.Tick - _dodgeStart is > 0 and <= 12)
        {
            var shift = _sideStep * (.15f * MathF.Sin(MathF.PI * (State.Tick - _dodgeStart) / 13f));
            var next = State.Ball.Position + shift;
            if (Math.Abs(next.X) < State.Field.Right && Math.Abs(next.Y) < State.Field.Bottom)
            {
                var old = player.Position;
                player.Position += shift;
                ResolvePlayerBounds(player);
                State.Ball.Position += player.Position - old;
            }
        }
        MoveControlledBall(player);
        AlignControlledBallToFacing(player);
        SettleControlledBallWhenStationary(player);
        EvaluateDribbleControlRisk(player);
        if (!player.HasPossession)
        {
            return;
        }

        if (!IsBallInControlEnvelope(player))
        {
            LoseBall(player);
            return;
        }

        TouchBallOnStride(player);
        State.Ball.Height = 0f;
        State.Ball.VerticalVelocity = 0f;
        State.Ball.PossessorId = player.Id;
        State.Ball.ControlKind = BallControlKind.Feet;

        TryPassiveRepossession(player);
    }

    private void HoldBallInGoalkeeperHands(PlayerState goalkeeper)
    {
        goalkeeper.Velocity = Vector2.Zero;
        State.Ball.Position = goalkeeper.Position
            + goalkeeper.Facing.ToUnitVector() * Tuning.GoalkeeperHeldBallForwardOffset;
        State.Ball.Velocity = Vector2.Zero;
        State.Ball.Height = Tuning.GoalkeeperHeldBallHeight;
        State.Ball.VerticalVelocity = 0f;
        State.Ball.CurveSpinZ = 0f;
        State.Ball.PossessorId = goalkeeper.Id;
        State.Ball.ControlKind = BallControlKind.GoalkeeperHands;
    }

    private void AlignControlledBallToFacing(PlayerState player)
    {
        var speed = player.Velocity.Length();
        if (speed <= Tuning.StationaryControlSpeedThresholdPerTick)
        {
            return;
        }

        var facing = player.Facing.ToUnitVector();
        var right = new Vector2(-facing.Y, facing.X);
        var offset = State.Ball.Position - player.Position;
        var forward = Vector2.Dot(offset, facing);
        var side = Vector2.Dot(offset, right);

        if (forward < Tuning.MovingFrontAlignMinForwardDistance)
        {
            var needed = Tuning.MovingFrontAlignMinForwardDistance - forward;
            State.Ball.Position += facing * Math.Min(needed, Tuning.MovingFrontAlignPositionPerTick);
        }

        var lateralStep = Tuning.MovingFrontAlignPositionPerTick;
        State.Ball.Position -= right * Math.Clamp(side, -lateralStep, lateralStep);

        var velocity = State.Ball.Velocity;
        var velocityForward = Vector2.Dot(velocity, facing);
        var velocitySide = Vector2.Dot(velocity, right);
        velocitySide = ApproachScalar(velocitySide, 0f, Tuning.MovingFrontAlignVelocityPerTick);
        State.Ball.Velocity = facing * Math.Max(0f, velocityForward) + right * velocitySide;
    }

    private void SettleControlledBallWhenStationary(PlayerState player)
    {
        var speed = player.Velocity.Length();
        if (speed > Tuning.StationaryControlSpeedThresholdPerTick)
        {
            return;
        }

        var control01 = player.Attributes.BallControl01;
        var restingLead = Tuning.DribbleLeadDistance
            + Lerp(Tuning.StationaryLowControlLeadExtra, Tuning.StationaryHighControlLeadExtra, control01);
        var targetPosition = player.Position + player.Facing.ToUnitVector() * restingLead;
        State.Ball.Position = Approach(State.Ball.Position, targetPosition, Tuning.StationaryBallSettlePositionPerTick);
        State.Ball.Velocity = Approach(State.Ball.Velocity, Vector2.Zero, Tuning.StationaryBallSettleVelocityPerTick);

        var maxDistance = (Reach(player) + Tuning.PossessionDistance) * Tuning.StationaryPossessionClampFactor;
        var offset = State.Ball.Position - player.Position;
        var distance = offset.Length();
        if (distance > maxDistance)
        {
            var direction = SafeNormalize(offset, player.Facing.ToUnitVector());
            State.Ball.Position = player.Position + direction * maxDistance;
            State.Ball.Velocity = Vector2.Zero;
        }
    }

    private void MoveControlledBall(PlayerState player)
    {
        State.Ball.Position += State.Ball.Velocity;
        State.Ball.Velocity = Approach(State.Ball.Velocity, player.Velocity, Tuning.DribbleControlFrictionPerTick);

        if (player.Velocity.LengthSquared() < 0.0001f)
        {
            player.DribbleStepDistance = 0f;
        }
    }

    private void TouchBallOnStride(PlayerState player)
    {
        var playerSpeed = player.Velocity.Length();
        if (playerSpeed <= 0.0001f)
        {
            return;
        }

        player.DribbleStepDistance += playerSpeed;
        var control01 = player.Attributes.BallControl01;
        var stepDistance = Lerp(Tuning.DribbleMinStepDistance, Tuning.DribbleMaxStepDistance, control01);
        if (player.DribbleStepDistance < stepDistance)
        {
            return;
        }

        player.DribbleStepDistance -= stepDistance;
        var facing = player.Facing.ToUnitVector();
        var speed01 = Math.Clamp(playerSpeed / player.MaxSpeedPerTick, 0f, 1f);
        var turnPenalty = ComputeDribbleTurnPenalty(player, facing, speed01, control01);
        var impulse = Tuning.DribbleTouchImpulsePerTick * (1f + speed01 + turnPenalty);
        var playerSpeedAlongFacing = Math.Max(0f, Vector2.Dot(player.Velocity, facing));
        var ballLead = Vector2.Dot(State.Ball.Position - player.Position, facing);
        var comfortableLead = Lerp(Tuning.DribbleMaxLeadDistance, Tuning.DribbleMinLeadDistance, control01)
            + speed01 * Lerp(Tuning.DribbleLowControlSpeedLead, Tuning.DribbleHighControlSpeedLead, control01);
        var nextSpeed = ballLead > comfortableLead
            ? playerSpeedAlongFacing * 0.92f
            : playerSpeedAlongFacing + impulse;

        State.Ball.Velocity = facing * nextSpeed;
        State.Ball.Velocity = ClampLength(State.Ball.Velocity, player.MaxSpeedPerTick * 1.18f);
        _dribbleSecureTicksRemaining = Tuning.DribbleSecureTicksAfterTouch;
        _dribbleRisk *= 0.92f;
    }

    private float ComputeDribbleTurnPenalty(PlayerState player, Vector2 facing, float speed01, float control01)
    {
        var movementDirection = SafeNormalize(player.Velocity, facing);
        var alignment = Math.Clamp(Vector2.Dot(movementDirection, facing), -1f, 1f);
        var turn01 = (1f - alignment) * 0.5f;
        return turn01 * speed01 * Lerp(Tuning.DribbleLowControlTurnPenalty, Tuning.DribbleHighControlTurnPenalty, control01);
    }

    /// <summary>How far from a player's centre its feet meet the ball: the two bodies touching, plus the reach of a leg.</summary>
    private float Reach(PlayerState player)
    {
        return player.Radius + State.Ball.Radius + Tuning.FootReach;
    }

    private bool IsBallInControlEnvelope(PlayerState player)
    {
        var offset = State.Ball.Position - player.Position;
        var distance = offset.Length();
        var control01 = player.Attributes.BallControl01;
        var maxDistance = Reach(player)
            + Lerp(Tuning.DribbleLowControlMaxDistance, Tuning.DribbleHighControlMaxDistance, control01);
        if (distance > maxDistance)
        {
            return false;
        }

        if (distance <= 0.0001f)
        {
            return true;
        }

        var closeControlDistance = Reach(player) + Lerp(0.05f, 0.45f, control01);
        if (distance <= closeControlDistance)
        {
            return true;
        }

        var behindAlignment = Vector2.Dot(offset / distance, player.Facing.ToUnitVector());
        var minBehindAlignment = Lerp(-0.1f, -0.9f, control01);
        return behindAlignment > minBehindAlignment;
    }

    private void LoseBall(PlayerState player)
    {
        var control01 = player.Attributes.BallControl01;
        var facing = player.Facing.ToUnitVector();
        var right = new Vector2(-facing.Y, facing.X);
        var side = Vector2.Dot(State.Ball.Position - player.Position, right);
        var sideSign = side >= 0f ? 1f : -1f;
        var looseSpeed = Tuning.DribbleMistouchLooseSpeedPerTick * Lerp(1.12f, 0.68f, control01);
        var turnSideInfluence = Math.Clamp(_lastDribbleTurn01 * 0.18f, 0f, 0.18f);
        var forwardCarry = Math.Max(0f, Vector2.Dot(player.Velocity, facing));
        var forwardReleaseSpeed = Math.Max(forwardCarry * 0.9f, looseSpeed * 0.95f);
        var wobbleSpeed = looseSpeed * turnSideInfluence;

        player.HasPossession = false;
        player.DribbleStepDistance = 0f;
        State.Ball.PossessorId = null;
        State.Ball.ControlKind = BallControlKind.None;
        State.Ball.Velocity = facing * forwardReleaseSpeed + right * (sideSign * wobbleSpeed);
        _ballCollectionCooldownTicks = Math.Max(_ballCollectionCooldownTicks, Tuning.DribbleMistouchCollectionCooldownTicks);
        _releasedByPlayerId = player.Id;
        _releasedByCollectionBlockTicks = Math.Max(_releasedByCollectionBlockTicks, Tuning.DribbleMistouchCollectionCooldownTicks);
        _aftertouchTicksRemaining = 0;
        _aftertouchPlayerId = null;
        _dribbleSecureTicksRemaining = 0;
        _dribbleRisk = 0f;
        _dribbleSustain01 = 0f;
        _previousDribbleMoveDirection = Vector2.Zero;
        _previousDribbleSideDistance = 0f;
        _lastDribbleTurn01 = 0f;
    }

    private int dodgeDuration = 180;
    private const int DribbleTicks = 180;
    private const int DribbleRechargeTicks = 360;
    private long _dribbleStart = -DribbleRechargeTicks;
    private long _dodgeStart = -100;
    private int? _dribbler;
    private Vector2 _sideStep;
    public sealed class Powers
    {
        public bool Help = true;
        // Each row replaces one action. 0 is the original, 1 through 3 are alternatives.
        public readonly int[] Equipped = new int[5];
        public readonly bool[] Owned = new bool[15];
        // Each leaf is one owned power. A split restores the two original branches.
        public sealed record Mix(int Members, int Rows, Mix? Left = null, Mix? Right = null)
        {
            public bool Includes(int id) => (Members & (1 << id)) != 0;
            public bool Uses(int row) => (Rows & (1 << row)) != 0;
        }

        private readonly List<Mix> mixes = new();
        public IReadOnlyList<Mix> Mixes => mixes;
        public int MixNumber(int id) => mixes.FindIndex(m => m.Includes(id)) + 1;
        public Mix Group(int id) => mixes.Find(m => m.Includes(id)) ?? new Mix(1 << id, 1 << (id / 3));
        public bool InMixWithRow(int id, int row) => mixes.Exists(m => m.Includes(id) && m.Uses(row));

        // Two separate mixes can share a button. Pressing it activates both, but only
        // explicitly combining those mixes links all their remaining buttons.
        public int Actions(int row)
        {
            int rows = 1 << row;
            foreach (var mix in mixes)
            {
                if (mix.Uses(row)) rows |= mix.Rows;
            }
            return rows;
        }

        public bool Linked(int row) => mixes.Exists(m => m.Uses(row));
        public bool Has(int id) => Linked(id / 3) ? MixNumber(id) != 0 : Equipped[id / 3] == id % 3 + 1;

        public bool Combine(int first, int second)
        {
            if ((uint)first >= Owned.Length || (uint)second >= Owned.Length ||
                !Owned[first] || !Owned[second]) return false;
            var a = Group(first);
            var b = Group(second);
            if ((a.Members & b.Members) != 0) return false;
            int index = mixes.FindIndex(m => m.Includes(first) || m.Includes(second));
            mixes.Remove(a);
            mixes.Remove(b);
            mixes.Insert(index < 0 ? mixes.Count : index, new Mix(a.Members | b.Members, a.Rows | b.Rows, a, b));
            return true;
        }

        public void Split(int id)
        {
            int index = MixNumber(id) - 1;
            if (index < 0) return;
            var mix = mixes[index];
            mixes.RemoveAt(index);
            if (mix.Right?.Left != null) mixes.Insert(index, mix.Right);
            if (mix.Left?.Left != null) mixes.Insert(index, mix.Left);
        }

        public int DashCooldown => Has(2) ? 120 : 240;
        public bool CornerShot => Has(5);
        public int SaveCooldown => Has(8) ? 150 : SaveRechargeTicks;
        public float DribbleSpeed => Has(11) ? 1.25f : 1f;
        public bool FuelTackle => Has(14);
        public int DashDuration => Has(1) ? 96 : 48;
        public float DashSpeed => Has(0) ? 2.1f : 1.55f;
        public float ShotSpeed => Has(3) ? 2f : 1.55f;
        public int ShotCooldown => Has(4) ? 150 : 360;
        public int SaveDuration => Has(7) ? 210 : 120;
        public float CatchBonus => Has(6) ? 1.75f : 1.05f;
        public int DodgeDuration => Has(9) ? 270 : DribbleTicks;
        public int DodgeCooldown => Has(10) ? 240 : DribbleRechargeTicks;
        public float Reach => Has(12) ? 1.35f : 1f;
        public int TackleCooldown => Has(13) ? 150 : 300;
        public long Dribble = -DribbleRechargeTicks, Save = -1000, SaveChargeStart = -1000, Catch = -1000, Tackle = -300;
        public int Sprint, Fire;
        public bool Cancelled;
        public Vector2 Origin;
    }
    public Powers Blue { get; } = new();
    public Powers Red { get; } = new();
    Powers Kit(PlayerState p) => p.Team == TeamSide.Home ? Blue : Red;
    public PlayerState RedPlayer => State.Players.Single(p => p.Id == RedId);
    public float DribbleMeter(Powers kit) => Math.Clamp((State.Tick - kit.Dribble) / (float)kit.DodgeCooldown, 0f, 1f);
    public float DribbleCharge => DribbleMeter(Blue);
    public int? Dribbler => State.Tick - _dribbleStart < dodgeDuration ? _dribbler : null;
    public void ActivateDribble(bool red = false)
    {
        var player = red ? RedPlayer : State.ActivePlayer;
        if (DribbleMeter(Kit(player)) < 1 || !MaySprint(player) || State.Ball.PossessorId != player.Id ||
           State.Ball.ControlKind != BallControlKind.Feet) return;
        dodgeDuration = Kit(player).DodgeDuration;
        _dribbler = player.Id;
        _dodgeStart = -100;
        Kit(player).Dribble = _dribbleStart = State.Tick;
    }

    private bool Dodge(PlayerState carrier, PlayerState opponent)
    {
        if (carrier.Id != _dribbler || State.Tick - _dribbleStart > dodgeDuration ||
            opponent.Team == carrier.Team) return false;
        if (State.Tick - _dodgeStart >= 24)
        {
            var facing = carrier.Facing.ToUnitVector();
            var side = new Vector2(-facing.Y, facing.X);
            if (Vector2.Dot(side, opponent.Position - carrier.Position) > 0) side = -side;
            bool Room(Vector2 v)
            {
                var spot = State.Ball.Position + 1.3f * v;
                return Math.Abs(spot.X) < State.Field.Right - .4f && Math.Abs(spot.Y) < State.Field.Bottom - .4f;
            }
            _sideStep = Room(side) ? side : Room(-side) ? -side : Vector2.Zero;
            _dodgeStart = State.Tick;
        }
        return true;
    }

    private void TryPassiveRepossession(PlayerState possessor)
    {
        if (_newPossessionProtectionTicks > 0)
        {
            return;
        }

        var challenger = State.Players
            .Where(player => player.Team != possessor.Team && player.Role == PlayerRole.Outfield)
            // A player on the ground wins the ball with the slide itself, not by lying beside it.
            .Where(player => !player.IsSliding && !player.IsRecoveringFromSlide)
            .Select(player => new
            {
                Player = player,
                Distance = Vector2.Distance(player.Position, State.Ball.Position)
            })
            .Where(candidate => candidate.Distance <= playerBallContestDistance(candidate.Player))
            .OrderBy(candidate => candidate.Distance)
            .FirstOrDefault()
            ?.Player;

        if (challenger is null)
        {
            return;
        }

        if (Dodge(possessor, challenger)) return;
        var score = ComputePassiveContestScore(possessor, challenger);
        if (score >= Tuning.PassiveContestCleanWinMargin)
        {
            possessor.HasPossession = false;
            challenger.HasPossession = true;
            BeginControlledPossession(challenger);
            return;
        }

        if (score >= 0f)
        {
            KnockBallLoose(possessor, challenger);
        }

        float playerBallContestDistance(PlayerState player)
        {
            return Reach(player) + Tuning.PassiveContestDistance;
        }
    }

    private float ComputePassiveContestScore(PlayerState possessor, PlayerState challenger)
    {
        var possessorControl = possessor.Attributes.BallControl01;
        var challengerTackling = challenger.Attributes.EffectiveTackling / 7f;
        var ballOffset = State.Ball.Position - possessor.Position;
        var controlDistance = MathF.Max(0.0001f, ballOffset.Length());
        var exposedBall01 = Math.Clamp(
            (controlDistance - Tuning.DribbleLeadDistance) /
            MathF.Max(0.0001f, Tuning.DribbleHighControlMaxDistance),
            0f,
            1f);
        var possessorFacing = possessor.Facing.ToUnitVector();
        var challengerDirection = SafeNormalize(challenger.Position - possessor.Position, -possessorFacing);
        var frontChallenge01 = (Vector2.Dot(challengerDirection, possessorFacing) + 1f) * 0.5f;
        var challengerSpeed01 = Math.Clamp(challenger.Velocity.Length() / MathF.Max(0.0001f, challenger.MaxSpeedPerTick), 0f, 1f);
        var possessorSpeed01 = Math.Clamp(possessor.Velocity.Length() / MathF.Max(0.0001f, possessor.MaxSpeedPerTick), 0f, 1f);

        return challengerTackling * 0.58f
            + exposedBall01 * 0.28f
            + frontChallenge01 * 0.12f
            + challengerSpeed01 * 0.08f
            - possessorControl * 0.46f
            - (1f - exposedBall01) * 0.18f
            - possessorSpeed01 * 0.06f
            - Tuning.PassiveContestPossessorAdvantage;
    }

    PlayerState? _tackler;
    public long LastTackle => Blue.Tackle;
    public Vector2 TackleOrigin => Blue.Origin;
    public float TackleMeter(Powers kit) => Math.Clamp((State.Tick - kit.Tackle) / (float)kit.TackleCooldown, 0f, 1f);
    public float TackleCharge => TackleMeter(Blue);
    public Vector2 TackleRadii { get; set; } = new(5, 5);
    public bool CanTackle(PlayerState defender) => TackleMeter(Kit(defender)) == 1 && !State.IsMatchOver
        && _restartWallTicks == 0 && UserControlledTeam != null && MaySprint(defender)
        && State.Ball.ControlKind == BallControlKind.Feet
        && State.Players.Any(p => p.Id == State.Ball.PossessorId && p.HasPossession && !p.IsGoalkeeper && p.Team != defender.Team);
    public bool CanSuperTackle => CanTackle(State.ActivePlayer);
    public bool InRange(PlayerState defender, int id)
    {
        var delta = State.Players.Single(p => p.Id == id).Position - defender.Position;
        return (delta / (TackleRadii * Kit(defender).Reach)).LengthSquared() <= 1f;
    }
    public bool InTackleRange(int id) => InRange(State.ActivePlayer, id);
    public void RequestTackle(bool red = false)
    {
        var defender = red ? RedPlayer : State.ActivePlayer;
        if (CanTackle(defender)) _tackler = defender;
    }

    private void KnockBallLoose(PlayerState possessor, PlayerState challenger)
    {
        var direction = SafeNormalize(State.Ball.Position - challenger.Position, possessor.Facing.ToUnitVector());
        possessor.HasPossession = false;
        possessor.DribbleStepDistance = 0f;
        State.Ball.PossessorId = null;
        State.Ball.ControlKind = BallControlKind.None;
        State.Ball.Velocity = direction * Tuning.PassiveContestKnockLooseSpeedPerTick + challenger.Velocity * 0.25f;
        State.LastTouchTeam = challenger.Team;
        _ballCollectionCooldownTicks = Math.Max(_ballCollectionCooldownTicks, 2);
        _releasedByPlayerId = possessor.Id;
        _releasedByCollectionBlockTicks = Math.Max(_releasedByCollectionBlockTicks, Tuning.DispossessedCollectionBlockTicks);
        _aftertouchTicksRemaining = 0;
        _aftertouchPlayerId = null;
        State.Ball.CurveSpinZ = 0f;
    }

    private void UseAction(PlayerState activePlayer, int heldTicks)
    {
        if (heldTicks <= Tuning.TapPassMaxTicks)
        {
            PassBall(activePlayer);
        }
        else
        {
            KickBall(activePlayer);
        }
    }

    private int? keyboardShooter;
    public void RequestKeyboardShot(bool red)
    {
        keyboardShooter = red ? RedId : State.ActivePlayerId;
    }

    private PlayerState? _quickPass;

    public PlayerState? PassGuide
    {
        get
        {
            var player = RedId is int red && State.Ball.PossessorId == red ? State.Players.Single(p => p.Id == red) : State.ActivePlayer;
            if (State.IsBallOutOfPlay || !HumanTeam(player.Team) || (player.IsGoalkeeper && !Duel)
                || !player.HasPossession || State.Ball.PossessorId != player.Id || _spotKickTakerId != null
                || player.ActionCharge01 > 0)
                return null;

            return FindPassTarget(player, player.Facing.ToUnitVector());
        }
    }

    public void RequestQuickPass(bool red = false)
    {
        if (PassGuide is { } target && (target.Team == TeamSide.Away) == red) _quickPass = target;
    }

    private void PassBall(PlayerState player, PlayerState? selected = null)
    {
        var facing = player.Facing.ToUnitVector();
        var target = selected ?? FindPassTarget(player, facing);
        var direction = target is null
            ? facing
            : Vector2.Normalize(target.Position - player.Position);
        var targetDistance = target is null ? 0f : Vector2.Distance(player.Position, target.Position);
        var lift = targetDistance >= Tuning.LongPassDistance ? Tuning.PassLiftPerTick : 0f;

        _passReceiverChangedHands = target is not null && target.Team == UserControlledTeam && State.UserOf(target.Id) is null;
        if (target is not null)
        {
            // The relay: the receiver goes to the next person, and the passer stays with whoever passed.
            TransferUserControlToOutfielder(target);
        }

        var passSpeed = Tuning.PassSpeedPerTick * (IsExchange(player, target) ? .85f : 1f);
        ReleaseBall(player, direction, passSpeed, lift, Tuning.PassCollectionCooldownTicks, enableAftertouch: false,
            preserveDirectionAgainstRunnerCarry: HumanTeam(player.Team) && target is not null);
        State.AddFeedback(
            GameplayFeedbackType.PassContact,
            player,
            State.Ball.Position,
            direction,
            0.62f);
        _passReceiverId = target?.Id;
        _passTurnRemaining = HumanTeam(player.Team) && !player.IsGoalkeeper
            ? MathF.PI / 15f : 0f;
        player.ActionCharge01 = 0f;
        player.KickAnimation01 = 1f;
        player.Velocity = Vector2.Zero;
    }

    public int BoostShooter { get => Blue.Fire; set => Blue.Fire = value; }
    public int Sprinter { get => Blue.Sprint; set => Blue.Sprint = value; }
    public bool CanSprint => MaySprint(State.ActivePlayer);
    public bool MaySprint(PlayerState p) => !State.IsBallOutOfPlay && !p.IsGoalkeeper && !p.IsSliding
        && !p.IsRecoveringFromSlide
        // The receiver ID survives until the next tick, but the ball may already be at their feet.
        && (p.Id != _passReceiverId || p.HasPossession)
        && !(_restartWallTicks > 0 && p.HasPossession);
    private void KickBall(PlayerState player)
    {
        var facing = player.Facing.ToUnitVector();
        var direction = ResolveShotDirection(player, facing);
        var power01 = Math.Clamp(Tuning.ImmediateKickPower01, 0f, 1f);
        var speed = Lerp(Tuning.MinKickSpeedPerTick, Tuning.MaxKickSpeedPerTick, power01);
        var kit = Kit(player);
        if (kit.Fire == player.Id)
        {
            speed *= kit.ShotSpeed;
            if (kit.CornerShot)
            {
                var goalX = player.Team == TeamSide.Home ? State.Field.Right : State.Field.Left;
                var side = MathF.Abs(facing.Y) > 0.1f ? MathF.Sign(facing.Y) : player.Position.Y < -0.001f ? 1 : -1;
                var corner = new Vector2(goalX, side * (State.Field.GoalWidth / 2f - 0.25f));
                direction = SafeNormalize(corner - player.Position, direction);
            }
        }
        var lift01 = Math.Clamp((power01 - Tuning.KickLiftStartsAtPower) / (1f - Tuning.KickLiftStartsAtPower), 0f, 1f);
        var lift = Lerp(Tuning.MinKickLiftPerTick, Tuning.MaxKickLiftPerTick, lift01);

        ReleaseBall(
            player,
            direction,
            speed,
            lift,
            Tuning.KickCollectionCooldownTicks,
            enableAftertouch: true,
            preserveDirectionAgainstRunnerCarry: true);
        State.AddFeedback(
            GameplayFeedbackType.ShotContact,
            player,
            State.Ball.Position,
            direction,
            Math.Clamp(0.7f + power01 * 0.3f, 0f, 1f));
        player.ActionCharge01 = 0f;
        player.KickAnimation01 = 1f;
    }

    private void ReleaseBall(
        PlayerState player,
        Vector2 direction,
        float speed,
        float lift,
        int collectionCooldownTicks,
        bool enableAftertouch,
        bool preserveDirectionAgainstRunnerCarry = false)
    {
        var wasGoalkeeperDistribution = IsHoldingBallInHands(player);
        var runnerCarry = player.Velocity * Tuning.RunnerVelocityCarryToKick;
        var impulseDirection = preserveDirectionAgainstRunnerCarry
            ? CompensateForRunnerCarry(direction, speed, runnerCarry)
            : direction;
        player.HasPossession = false;
        State.Ball.PossessorId = null;
        State.Ball.ControlKind = BallControlKind.None;
        State.Ball.Position = player.Position + direction * (Reach(player) + 0.2f);
        State.Ball.Velocity = impulseDirection * speed + runnerCarry;
        State.Ball.Height = 0f;
        State.Ball.VerticalVelocity = lift;
        _ballCollectionCooldownTicks = collectionCooldownTicks;
        _releasedByPlayerId = player.Id;
        _releasedByCollectionBlockTicks = Tuning.KickCollectionCooldownTicks;
        _ticksSinceBallReleased = 0;
        _aftertouchPlayerId = enableAftertouch ? player.Id : null;
        _aftertouchTicksRemaining = enableAftertouch ? Tuning.AftertouchWindowTicks : 0;
        _aftertouchCurveApplied = false;
        _aftertouchHeightApplied = false;
        State.Ball.CurveSpinZ = 0f;
        _aftertouchBasisForward = SafeNormalize(State.Ball.Velocity, direction);
        _aftertouchBasisRight = new Vector2(-_aftertouchBasisForward.Y, _aftertouchBasisForward.X);

        _restartNotToScoreUntouched = State.RestartTakerId == player.Id
            && State.UntakenRestart is RestartKind.IndirectFreeKick or RestartKind.KickIn;
        if (wasGoalkeeperDistribution)
        {
            _goalkeeperPossessionTicks = 0;
            _goalkeeperBarredTeam = player.Team;
            TakeUserOffGoalkeeper();
        }
    }

    /// <summary>A person has the goalkeeper only while he holds the ball; then they get the nearest free outfielder.</summary>
    private void TakeUserOffGoalkeeper()
    {
        var goalkeeper = State.Players.FirstOrDefault(player => player.IsGoalkeeper && State.UserOf(player.Id) is not null);
        if (goalkeeper is null)
        {
            return;
        }

        var nextPlayer = State.Players
            .Where(candidate => candidate.Team == goalkeeper.Team && candidate.Role == PlayerRole.Outfield)
            .Where(candidate => State.UserOf(candidate.Id) is null)
            .OrderBy(candidate => Vector2.DistanceSquared(candidate.Position, State.Ball.Position))
            .ThenBy(candidate => candidate.Id)
            .FirstOrDefault();
        if (nextPlayer is not null)
        {
            MoveUser(State.UserOf(goalkeeper.Id)!.Value, nextPlayer.Id);
        }
    }

    private PlayerState? FindPassTarget(PlayerState passer, Vector2 facing)
    {
        var maxTargetDistance = MathF.Max(0f, Tuning.PassTargetMaxDistance);
        var maxTargetDistanceSquared = maxTargetDistance * maxTargetDistance;
        return State.Players
            .Where(player => player.Id != passer.Id
                && player.Team == passer.Team
                && player.Role == PlayerRole.Outfield)
            // A goalkeeper does not throw to a team-mate with his own goal behind that team-mate.
            .Where(player => !passer.IsGoalkeeper
                || !IsHeadingIntoGoalOf(passer.Team, passer.Position, player.Position - passer.Position))
            .Select(player =>
            {
                var offset = player.Position - passer.Position;
                var distanceSquared = offset.LengthSquared();
                if (distanceSquared <= 0.0001f)
                {
                    return new { Player = player, DistanceSquared = distanceSquared, Alignment = -1f };
                }

                var alignment = Vector2.Dot(Vector2.Normalize(offset), facing);
                return new { Player = player, DistanceSquared = distanceSquared, Alignment = alignment };
            })
            .Where(candidate => candidate.DistanceSquared <= maxTargetDistanceSquared)
            // A tap is a pass, so it always goes to a team-mate: the nearest one the passer is facing,
            // or with nobody there the one closest to where he faces. Kicked straight along one of the
            // eight facings instead, the ball ran off the court or to the other team.
            .OrderByDescending(candidate => candidate.Alignment >= Tuning.PassTargetConeCosine)
            .ThenBy(candidate => candidate.Alignment >= Tuning.PassTargetConeCosine ? candidate.DistanceSquared : -candidate.Alignment)
            .FirstOrDefault()
            ?.Player;
    }

    private Vector2 ResolveShotDirection(PlayerState player, Vector2 facing)
    {
        if (player.Role != PlayerRole.Outfield || Tuning.ShotGoalAimMaxDistance <= 0f)
        {
            return facing;
        }

        var field = State.Field;
        var goalX = player.Team == TeamSide.Home ? field.Right : field.Left;
        var toGoalCenter = new Vector2(goalX, 0f) - player.Position;
        var distanceToGoalCenter = toGoalCenter.Length();
        if (distanceToGoalCenter <= 0.0001f || distanceToGoalCenter > Tuning.ShotGoalAimMaxDistance)
        {
            return facing;
        }

        var alignment = Vector2.Dot(facing, toGoalCenter / distanceToGoalCenter);
        if (alignment < Tuning.ShotGoalAimMinAlignmentCosine)
        {
            return facing;
        }

        var distanceToGoalLine = goalX - player.Position.X;
        if (MathF.Abs(facing.X) <= 0.0001f || distanceToGoalLine / facing.X <= 0f)
        {
            return facing;
        }

        var projectedGoalLineY = player.Position.Y + facing.Y * distanceToGoalLine / facing.X;
        var goalHalfWidth = field.GoalWidth * 0.5f;
        var postMargin = Math.Clamp(Tuning.ShotGoalAimPostMargin, 0f, MathF.Max(0f, goalHalfWidth - 0.1f));
        var targetY = Math.Clamp(
            projectedGoalLineY,
            field.GoalTop + postMargin,
            field.GoalBottom - postMargin);

        // A digital diagonal expresses a goal-side choice near goal. It does not become
        // a literal 45-degree miss, while already goal-bound directions remain unchanged.
        return SafeNormalize(new Vector2(goalX, targetY) - player.Position, facing);
    }

    private void GuidePass()
    {
        if (_passTurnRemaining <= 0f || _passReceiverId is not int id)
            return;

        var receiver = State.Players.Single(p => p.Id == id);
        var offset = receiver.Position - State.Ball.Position;
        var velocity = State.Ball.Velocity;
        var speed = velocity.Length();
        // Stop helping if the ball passes the player or is knocked away.
        if (speed < 0.01f || Vector2.Dot(velocity, offset) <= 0f || receiver.IsSliding)
        {
            _passTurnRemaining = 0f;
            return;
        }

        // Ease toward the moving receiver by at most 1.5 degrees per tick, 12 total.
        var cross = velocity.X * offset.Y - velocity.Y * offset.X;
        var error = MathF.Atan2(cross, Vector2.Dot(velocity, offset));
        var limit = MathF.Min(MathF.PI / 120f, _passTurnRemaining);
        var turn = Math.Clamp(error * 0.25f, -limit, limit);
        _passTurnRemaining -= MathF.Abs(turn);
        var sideways = new Vector2(-velocity.Y, velocity.X);
        State.Ball.Velocity = velocity * MathF.Cos(turn) + sideways * MathF.Sin(turn);
    }

    private void MoveLooseBall()
    {
        GuidePass();
        if (MathF.Abs(State.Ball.CurveSpinZ) > 0.0001f && State.Ball.Velocity.LengthSquared() > 0.0001f)
        {
            var forward = Vector2.Normalize(State.Ball.Velocity);
            var right = new Vector2(-forward.Y, forward.X);
            var speed = State.Ball.Velocity.Length();
            var isAirborne = State.Ball.Height > 0f || State.Ball.VerticalVelocity > 0f;
            var surfaceFactor = isAirborne ? 1f : Tuning.GroundMagnusFactor;
            var curveModeFactor = Tuning.BallCurveMode == BallCurveMode.SwosLikeLut
                ? Tuning.SwosCurveMagnusMultiplier
                : 1f;
            var magnus = right * (
                State.Ball.CurveSpinZ
                * speed
                * Tuning.MagnusLateralPerTick
                * surfaceFactor
                * curveModeFactor);
            State.Ball.Velocity += magnus;
        }

        State.Ball.Position += State.Ball.Velocity;
        State.Ball.Velocity *= 1f - Tuning.BallDragPerTick;
        State.Ball.Velocity = Approach(State.Ball.Velocity, Vector2.Zero, Tuning.BallFrictionPerTick);
        State.Ball.Height += State.Ball.VerticalVelocity;
        State.Ball.VerticalVelocity -= Tuning.BallGravityPerTick;
        State.Ball.CurveSpinZ *= Tuning.SpinDecayPerTick;

        if (State.Ball.Height <= 0f)
        {
            State.Ball.Height = 0f;
            if (State.Ball.VerticalVelocity < -Tuning.BallMinBounceVelocityPerTick)
            {
                State.Ball.VerticalVelocity = -State.Ball.VerticalVelocity * Tuning.BallBounceEnergyRetention;
            }
            else
            {
                State.Ball.VerticalVelocity = 0f;
            }

            var groundSpinRetention = Math.Min(
                Tuning.SpinGroundDampingPerTick,
                Tuning.MaxGroundSpinRetentionPerTick);
            State.Ball.CurveSpinZ *= Math.Clamp(groundSpinRetention, 0f, 1f);
        }

        if (State.Ball.Velocity.LengthSquared() < Tuning.MinBallSpeedPerTick * Tuning.MinBallSpeedPerTick)
        {
            State.Ball.Velocity = Vector2.Zero;
        }
    }

    private const int SaveRechargeTicks = 240;
    public void RechargePowers(bool red)
    {
        var kit = red ? Red : Blue;
        kit.SaveChargeStart = State.Tick - SaveRechargeTicks;
        kit.Dribble = State.Tick - DribbleRechargeTicks;
        kit.Tackle = State.Tick - 300;
    }
    public float SaveMeter(Powers kit) => Math.Clamp((State.Tick - kit.SaveChargeStart) / (float)kit.SaveCooldown, 0f, 1f);
    public float SaveCharge => SaveMeter(Blue);
    public long SaveStarted => Blue.Save;
    public long SuperCatchTick => Blue.Catch;
    public bool SaveActive => Saving(Blue);
    public bool Saving(Powers kit) => !kit.Cancelled && State.Tick - kit.Save < kit.SaveDuration && kit.Catch < kit.Save && !State.IsBallOutOfPlay;
    public void ActivateSave(bool red = false)
    {
        var kit = red ? Red : Blue;
        if (SaveMeter(kit) >= 1 && !State.IsBallOutOfPlay && !State.IsMatchOver && State.Ball.ControlKind != BallControlKind.GoalkeeperHands)
        {
            kit.Cancelled = false;
            kit.Save = kit.SaveChargeStart = State.Tick;
        }
    }
    private bool Incoming(PlayerState keeper) => Saving(Kit(keeper)) && !State.Ball.IsPossessed
        && (keeper.Team == TeamSide.Home ? State.Ball.Velocity.X < 0 : State.Ball.Velocity.X > 0)
        && State.LastTouchTeam != keeper.Team;
    private bool TryGoalkeeperCatch(Vector2 previousBallPosition)
    {
        // A ball at an outfielder's feet can be smothered by the opposing goalkeeper;
        // otherwise a dribbler could walk it past a set goalkeeper into the goal.
        var carrier = State.Ball.IsPossessed
            ? State.Players.First(player => player.Id == State.Ball.PossessorId)
            : null;
        if (State.Ball.Height > Tuning.GoalkeeperCatchMaxHeight
            || (carrier is not null && State.Ball.ControlKind != BallControlKind.Feet))
        {
            return false;
        }

        foreach (var goalkeeper in State.Players
            .Where(player => player.IsGoalkeeper && player.Team != carrier?.Team)
            .OrderBy(player => Vector2.DistanceSquared(player.Position, State.Ball.Position)))
        {
            if (goalkeeper.Id == _releasedByPlayerId && _releasedByCollectionBlockTicks > 0)
            {
                continue;
            }

            var catchPoint = ClosestPointOnSegment(
                goalkeeper.Position,
                previousBallPosition,
                State.Ball.Position);
            if (!IsInsideOwnPenaltyArea(goalkeeper.Team, catchPoint))
            {
                continue;
            }

            var attributes = goalkeeper.GoalkeeperAttributes ?? GoalkeeperAttributes.Default;
            var catchDistance = Tuning.GoalkeeperCatchReach
                * Lerp(0.75f, 1.1f, (attributes.Handling01 + attributes.Reflexes01) * 0.5f);
            if (carrier is not null)
            {
                // A dribbled ball is taken once it runs into the goalkeeper's body.
                catchDistance = MathF.Max(catchDistance, goalkeeper.Radius);
            }

            if (Incoming(goalkeeper)) catchDistance += Kit(goalkeeper).CatchBonus;
            if (Vector2.DistanceSquared(goalkeeper.Position, catchPoint) > catchDistance * catchDistance)
            {
                continue;
            }

            if (_goalkeeperBarredTeam == goalkeeper.Team)
            {
                // He leaves the ball to his team-mates, unless it is on its way into his own goal:
                // an indirect free kick costs less than a goal.
                if (!IsHeadingIntoGoalOf(goalkeeper.Team, State.Ball.Position, State.Ball.Velocity))
                {
                    continue;
                }

                AwardIndirectFreeKickAgainst(goalkeeper, MatchEventType.GoalkeeperBackPass, "Back-pass.");
                return true;
            }

            if (Incoming(goalkeeper)) Kit(goalkeeper).Catch = State.Tick;
            BeginGoalkeeperHandsPossession(goalkeeper);
            return true;
        }

        return false;
    }

    // ponytail: ignores that the ball slows down, so one that would stop short still counts as heading in.
    private bool IsHeadingIntoGoalOf(TeamSide team, Vector2 from, Vector2 direction)
    {
        var goalX = team == TeamSide.Home ? State.Field.Left : State.Field.Right;
        if (direction.X * goalX <= 0f)
        {
            return false;
        }

        // A fast ball may have crossed the line in the very tick it reached him, so it counts from either side of it.
        var crossing = from.Y + direction.Y * (goalX - from.X) / direction.X;
        return crossing >= State.Field.GoalTop && crossing <= State.Field.GoalBottom;
    }

    /// <summary>
    /// A goalkeeper's offence inside the area: the other team's indirect free kick from the nearest point of
    /// the penalty-area line.
    /// </summary>
    private void AwardIndirectFreeKickAgainst(PlayerState goalkeeper, MatchEventType offence, string reason)
    {
        var field = State.Field;
        var team = Opponent(goalkeeper.Team);
        var nearestInGoal = new Vector2(
            goalkeeper.Team == TeamSide.Home ? field.Left : field.Right,
            Math.Clamp(goalkeeper.Position.Y, field.GoalTop, field.GoalBottom));
        var outward = SafeNormalize(goalkeeper.Position - nearestInGoal, FacingForTeam(goalkeeper.Team).ToUnitVector());
        var spot = nearestInGoal + outward * field.PenaltyAreaRadius;
        StopForRestart(new MatchEvent(
            offence,
            RestartKind.IndirectFreeKick,
            team,
            spot,
            Description: $"{reason} Indirect free kick to {team}."));
        PlaceRestartTaker(team, spot, FacingForTeam(team).ToUnitVector());
    }

    private void BeginGoalkeeperHandsPossession(PlayerState goalkeeper)
    {
        var previousPossessorId = State.Ball.PossessorId;
        var possessionTeamChanged = _lastPossessionTeam != goalkeeper.Team;
        foreach (var player in State.Players)
        {
            player.HasPossession = player.Id == goalkeeper.Id;
            player.ActionCharge01 = 0f;
        }

        goalkeeper.Velocity = Vector2.Zero;
        goalkeeper.DribbleStepDistance = 0f;
        if (FacesOwnGoalLine(goalkeeper))
        {
            // He faces the ball, so one that had got behind him leaves him aiming at his own goal.
            goalkeeper.Facing = FacingForTeam(goalkeeper.Team);
        }

        State.Ball.PossessorId = goalkeeper.Id;
        State.Ball.ControlKind = BallControlKind.GoalkeeperHands;
        HoldBallInGoalkeeperHands(goalkeeper);
        _goalkeeperPossessionTicks = 0;
        _aftertouchTicksRemaining = 0;
        _aftertouchPlayerId = null;
        _dribbleSecureTicksRemaining = 0;
        _dribbleRisk = 0f;
        _dribbleSustain01 = 0f;
        _lastPossessionTeam = goalkeeper.Team;
        State.LastTouchTeam = goalkeeper.Team;

        if (previousPossessorId != goalkeeper.Id)
        {
            State.AddFeedback(
                GameplayFeedbackType.GoalkeeperCatch,
                goalkeeper,
                goalkeeper.Position,
                goalkeeper.Facing.ToUnitVector(),
                0.82f);
        }

        if (goalkeeper.Team == UserControlledTeam)
        {
            GiveControl(goalkeeper, NextUser);
            _playerActionStates.Remove(goalkeeper.Id);
            _shotTeamWhileActionHeld = null;
            _shotActionPlayerId = null;
        }
        else
        {
            SelectUserDefenderForOpponentPossession(
                goalkeeper.Position,
                forceSwitch: possessionTeamChanged);
        }
    }

    private void TryCollectBall()
    {
        if (State.Ball.IsPossessed)
        {
            return;
        }

        if (_ballCollectionCooldownTicks > 0)
        {
            return;
        }

        var collector = State.Players
            .Where(player => player.Role == PlayerRole.Outfield)
            .Where(player => !player.IsSliding && !player.IsRecoveringFromSlide)
            .Where(player => _shotTeamWhileActionHeld is null || player.Team != _shotTeamWhileActionHeld)
            .Where(player => player.Id != _releasedByPlayerId || _releasedByCollectionBlockTicks <= 0)
            .Select(player => new
            {
                Player = player,
                Distance = Vector2.Distance(player.Position, State.Ball.Position)
            })
            .Where(candidate => candidate.Distance <= Reach(candidate.Player) + Tuning.PossessionDistance)
            .Where(candidate => CanReachFastBall(candidate.Player))
            .OrderBy(candidate => candidate.Distance)
            .FirstOrDefault()
            ?.Player;

        if (collector is null)
        {
            return;
        }

        collector.HasPossession = true;
        BeginControlledPossession(collector);
    }

    /// <summary>
    /// A ball that is slow as the player sees it is taken anywhere within possession distance. A fast one,
    /// a pass or a shot, is taken only by a player near its line whom it has not yet gone past.
    /// The teammate a pass was played to is spared this: it takes the pass as it always did.
    /// </summary>
    private bool CanReachFastBall(PlayerState player)
    {
        var approach = State.Ball.Velocity - player.Velocity;
        var speed = approach.Length();
        if (speed <= Tuning.FastBallSpeedPerTick || player.Id == _passReceiverId)
        {
            return true;
        }

        var direction = approach / speed;
        var toPlayer = player.Position - State.Ball.Position;
        var distanceFromLine = MathF.Abs(toPlayer.X * direction.Y - toPlayer.Y * direction.X);
        return Vector2.Dot(toPlayer, direction) >= 0f
            && distanceFromLine <= Reach(player) + Tuning.FastBallCollectionReach;
    }

    private void ApplyAftertouchInput(Vector2 move)
    {
        if (_aftertouchTicksRemaining <= 0 || _aftertouchPlayerId is null || State.Ball.IsPossessed)
        {
            return;
        }

        var moveLocalRight = Vector2.Dot(move, _aftertouchBasisRight);
        var moveLocalForward = Vector2.Dot(move, _aftertouchBasisForward);
        var lateralInput = NormalizeAftertouchInput(moveLocalRight, Tuning.AftertouchInputDeadzone);
        var heightInput = NormalizeAftertouchInput(moveLocalForward, Tuning.AftertouchInputDeadzone);

        if (State.Ball.Velocity.LengthSquared() > 0.0001f)
        {
            var timing01 = Math.Clamp(
                (float)_aftertouchTicksRemaining / Math.Max(1, Tuning.AftertouchWindowTicks),
                0f,
                1f);
            var timingStrength = 0.45f + timing01 * 0.55f;
            if (!_aftertouchCurveApplied && lateralInput != 0f)
            {
                var spinImpulse = Tuning.BallCurveMode == BallCurveMode.SwosLikeLut
                    ? Tuning.SwosCurveSpinImpulse
                    : Tuning.AftertouchSpinImpulse;
                State.Ball.CurveSpinZ = Math.Clamp(
                    lateralInput * spinImpulse * timingStrength,
                    -Tuning.SpinMaxAbs,
                    Tuning.SpinMaxAbs);
                _aftertouchCurveApplied = true;
            }

            var heightInputWindowOpen = Tuning.AftertouchWindowTicks - _aftertouchTicksRemaining
                < Tuning.AftertouchHeightInputTicks;
            if (!_aftertouchHeightApplied && heightInputWindowOpen && heightInput > 0f)
            {
                State.Ball.VerticalVelocity = Math.Max(
                    0f,
                    State.Ball.VerticalVelocity
                    - heightInput * Tuning.AftertouchDriveVerticalImpulse * timingStrength);
                _aftertouchHeightApplied = true;
            }
            else if (!_aftertouchHeightApplied && heightInputWindowOpen && heightInput < 0f)
            {
                State.Ball.VerticalVelocity = Math.Min(
                    Tuning.AftertouchMaxVerticalVelocityPerTick,
                    State.Ball.VerticalVelocity
                    - heightInput * Tuning.AftertouchLoftVerticalImpulse * timingStrength);
                _aftertouchHeightApplied = true;
            }
        }

        _aftertouchTicksRemaining--;
    }

    private void StartSlidingTackle(PlayerState player)
    {
        player.SlideTicksRemaining = Tuning.SlideTravelTicks;
        player.SlideRecoveryTicksRemaining = 0;
        player.DribbleStepDistance = 0f;
        player.Velocity = player.Facing.ToUnitVector() * Tuning.SlideSpeedPerTick;
        State.AddFeedback(
            GameplayFeedbackType.TackleStarted,
            player,
            player.Position,
            player.Facing.ToUnitVector(),
            0.55f);
    }

    private void HandleSlidingBallInteraction(PlayerState slider)
    {
        var slideDirection = SafeNormalize(slider.Velocity, slider.Facing.ToUnitVector());
        var hitDistance = Reach(slider) + Tuning.SlideTackleHitDistance;

        var possessor = State.Players.FirstOrDefault(player => player.Id != slider.Id && player.HasPossession);
        if (possessor is not null)
        {
            if (IsHoldingBallInHands(possessor))
            {
                return;
            }

            var toPossessor = possessor.Position - slider.Position;
            if (toPossessor.Length() <= hitDistance && Vector2.Dot(SafeNormalize(toPossessor, slideDirection), slideDirection) > 0.1f)
            {
                if (Dodge(possessor, slider)) return;
                if (slider.Team != possessor.Team && State.SlideFoul.IsFoul(
                        slideDirection,
                        slider.Position,
                        slider.Radius,
                        possessor.Facing.ToUnitVector(),
                        State.Ball.Position,
                        State.Ball.Radius))
                {
                    AwardFreeKick(possessor, slider);
                }
                else
                {
                    KnockBallLoose(possessor, slider);
                }
            }

            return;
        }

        if (State.Ball.IsPossessed)
        {
            return;
        }

        var toBall = State.Ball.Position - slider.Position;
        if (toBall.Length() > hitDistance || Vector2.Dot(SafeNormalize(toBall, slideDirection), slideDirection) <= 0.1f)
        {
            return;
        }

        _passTurnRemaining = 0f;
        _restartNotToScoreUntouched = false;
        State.Ball.Velocity = slideDirection * Tuning.SlideLooseBallDeflectSpeedPerTick;
        State.LastTouchTeam = slider.Team;
        _ballCollectionCooldownTicks = Math.Max(_ballCollectionCooldownTicks, 2);
    }

    // A foul gives a direct free kick where it happened, a penalty inside the penalty area, and a 10 m kick
    // from a team's sixth of the half. A foul from behind is also booked (Cards.cs). There is no advantage, by decision.
    // ponytail: contact away from the ball is never a foul; add it if playtesting asks for it.
    private void AwardFreeKick(PlayerState fouled, PlayerState fouler)
    {
        fouler.SlideTicksRemaining = 0;
        fouler.Velocity = Vector2.Zero;
        Book(fouler);
        var fouls = fouler.Team == TeamSide.Home ? ++State.HomeFouls : ++State.AwayFouls;
        var field = State.Field;
        var towardsGoal = FacingForTeam(fouled.Team).ToUnitVector();
        var goalLineX = fouler.Team == TeamSide.Home ? field.Left : field.Right;
        if (field.ContainsInPenaltyArea(fouler.Team, fouled.Position))
        {
            AwardSpotKick(
                fouled.Team,
                RestartKind.Penalty,
                new Vector2(goalLineX - towardsGoal.X * field.PenaltyMarkDistance, 0f),
                $"Penalty to {fouled.Team}.");
            return;
        }

        if (fouls > Tuning.AccumulatedFoulLimit)
        {
            // From the second penalty mark, or from where the foul was if that is nearer the goal.
            var nearerThanTheMark = MathF.Abs(goalLineX - fouled.Position.X) < field.SecondPenaltyMarkDistance;
            AwardSpotKick(
                fouled.Team,
                RestartKind.TenMetreKick,
                nearerThanTheMark
                    ? fouled.Position
                    : new Vector2(goalLineX - towardsGoal.X * field.SecondPenaltyMarkDistance, 0f),
                $"Foul {fouls} by {fouler.Team} this half. 10 m kick to {fouled.Team}.");
            return;
        }

        StopForRestart(new MatchEvent(
            MatchEventType.Foul,
            RestartKind.FreeKick,
            fouled.Team,
            fouled.Position,
            Description: $"Free kick to {fouled.Team}."));
        PlaceRestartTaker(fouled.Team, fouled.Position, FacingForTeam(fouled.Team).ToUnitVector());
    }

    /// <summary>
    /// A penalty or 10 m kick: the ball on the spot, the taker behind it facing the goal, and every
    /// other outfielder behind the ball and 5 m from it until it is kicked. There is no wall.
    /// </summary>
    // ponytail: the goalkeeper is not held on its line, and at a 10 m kick may not come out to 5 m.
    private void AwardSpotKick(TeamSide team, RestartKind kind, Vector2 spot, string description)
    {
        var towardsGoal = FacingForTeam(team).ToUnitVector();
        StopForRestart(new MatchEvent(MatchEventType.Foul, kind, team, spot, description));
        PlaceRestartTaker(team, spot - towardsGoal * Tuning.DribbleLeadDistance, towardsGoal);
        _restartWallSpot = spot;
        // The taker cannot carry the ball, so the kick is played when the ball leaves its feet.
        _restartPlayedDistance = float.MaxValue;
        _spotKickTakerId = State.Ball.PossessorId;
        foreach (var other in State.Players.Where(player =>
                     player.Role == PlayerRole.Outfield && player.Id != _spotKickTakerId))
        {
            KeepAwayFromRestart(other);
            other.Position = ClampToField(other.Position);
            other.Velocity = Vector2.Zero;
        }
    }

    private void BeginControlledPossession(PlayerState player)
    {
        var previousPossessorId = State.Ball.PossessorId;
        var control01 = player.Attributes.BallControl01;
        var stepDistance = Lerp(Tuning.DribbleMinStepDistance, Tuning.DribbleMaxStepDistance, control01);
        var facing = player.Facing.ToUnitVector();

        foreach (var candidate in State.Players)
        {
            candidate.HasPossession = candidate.Id == player.Id;
        }

        player.DribbleStepDistance = -stepDistance * 0.5f;
        State.Ball.PossessorId = player.Id;
        State.Ball.ControlKind = BallControlKind.Feet;
        State.Ball.Position = player.Position + facing * Tuning.DribbleLeadDistance;
        State.Ball.Velocity = player.Velocity * 0.85f;
        State.Ball.Height = 0f;
        State.Ball.VerticalVelocity = 0f;
        State.Ball.CurveSpinZ = 0f;
        _aftertouchTicksRemaining = 0;
        _aftertouchPlayerId = null;
        _newPossessionProtectionTicks = Tuning.NewPossessionProtectionTicks;
        _dribbleSecureTicksRemaining = Tuning.DribbleSecureTicksAfterTouch;
        _dribbleRisk = 0f;
        _dribbleSustain01 = 0f;
        _previousDribbleMoveDirection = Vector2.Zero;
        _previousDribbleSideDistance = 0f;
        _lastDribbleTurn01 = 0f;
        State.LastTouchTeam = player.Team;

        UpdateUserControlForPossession(player);

        if (previousPossessorId != player.Id)
        {
            State.AddFeedback(
                GameplayFeedbackType.PossessionChanged,
                player,
                player.Position,
                player.Facing.ToUnitVector(),
                0.42f);
        }
    }

    private void TransferUserControlToOutfielder(PlayerState player)
    {
        if (player.Team != UserControlledTeam || player.Role != PlayerRole.Outfield)
        {
            return;
        }

        GiveControl(player, NextUser);
    }

    private void UpdateUserControlForPossession(PlayerState possessor)
    {
        var possessionTeamChanged = _lastPossessionTeam != possessor.Team;
        _lastPossessionTeam = possessor.Team;
        if (possessor.Team == UserControlledTeam)
        {
            TransferUserControlToOutfielder(possessor);
            return;
        }

        SelectUserDefenderForOpponentPossession(
            possessor.Position,
            forceSwitch: possessionTeamChanged);
    }

    /// <summary>
    /// While the other team has the ball, or it runs loose after they had it, the person's player follows it:
    /// control moves to the outfielder best placed to defend once that one is clearly better placed.
    /// </summary>
    private void FollowTheBallWhenDefending(PlayerState? possessor)
    {
        if (UserControlledTeam is null
            || State.IsBallOutOfPlay
            || _lastPossessionTeam == UserControlledTeam
            || possessor?.Team == UserControlledTeam)
        {
            return;
        }

        // Not while the button is down: a tackle being wound up stays with the player winding it.
        var movable = Enumerable.Range(0, State.UserPlayerIds.Count)
            .Where(user => !_userButtonDown[user])
            .Where(user => !(_playerActionStates.TryGetValue(State.UserPlayerIds[user], out var action) && action.PreviousActionDown))
            .ToArray();
        if (movable.Length > 0)
        {
            SelectUserDefenderForOpponentPossession(State.Ball.Position, forceSwitch: false, movable);
        }
    }

    /// <summary>
    /// Sees to it that a person has a player well placed to defend. When none has, the one whose player is worst
    /// placed gets the best; the other keeps his, so one change of the play never moves two people.
    /// </summary>
    private void SelectUserDefenderForOpponentPossession(
        Vector2 threatPosition,
        bool forceSwitch,
        IReadOnlyList<int>? movableUsers = null)
    {
        var allOutfielders = State.Players
            .Where(player => player.Team == UserControlledTeam && player.Role == PlayerRole.Outfield)
            .ToArray();
        var availableOutfielders = allOutfielders
            .Where(player => !player.IsSliding && !player.IsRecoveringFromSlide)
            .ToArray();
        var candidates = availableOutfielders.Length > 0 ? availableOutfielders : allOutfielders;
        var best = candidates
            .OrderBy(player => DefensiveControlScore(player, threatPosition))
            .ThenBy(player => player.Id)
            .FirstOrDefault();
        if (best is null)
        {
            return;
        }

        // A person on a slider or the goalkeeper has nobody to defend with.
        float ScoreOf(int user) => candidates.FirstOrDefault(player => player.Id == State.UserPlayerIds[user]) is PlayerState current
            ? DefensiveControlScore(current, threatPosition)
            : float.PositiveInfinity;

        var users = Enumerable.Range(0, State.UserPlayerIds.Count).ToArray();
        if (!forceSwitch)
        {
            // The lead comes first, so two people about as well placed do not keep swapping it.
            var wellPlaced = DefensiveControlScore(best, threatPosition) + DefensiveControlSwitchHysteresis;
            foreach (var user in users.OrderBy(user => user == State.LeadUser ? 0 : 1))
            {
                if (ScoreOf(user) <= wellPlaced)
                {
                    State.LeadUser = user;
                    return;
                }
            }
        }

        GiveControl(best, (movableUsers ?? users).OrderByDescending(ScoreOf).ThenBy(user => user).First());
    }

    private float DefensiveControlScore(PlayerState player, Vector2 threatPosition)
    {
        var wrongSideDistance = player.Team == TeamSide.Home
            ? MathF.Max(0f, player.Position.X - threatPosition.X)
            : MathF.Max(0f, threatPosition.X - player.Position.X);
        return Vector2.Distance(player.Position, threatPosition)
            + wrongSideDistance * DefensiveWrongSidePenalty;
    }

    /// <summary>The person whose turn it is; with one person, always that one.</summary>
    private int NextUser => (State.LeadUser + 1) % State.UserPlayerIds.Count;

    /// <summary>
    /// Gives a person this player. A player some person already has stays theirs, so two people never share one;
    /// otherwise the given person leaves their player for this one. Either way they now lead.
    /// </summary>
    private void GiveControl(PlayerState player, int user)
    {
        if (State.UserOf(player.Id) is int holder)
        {
            State.LeadUser = holder;
            return;
        }

        _playerActionStates.Remove(State.UserPlayerIds[user]);
        _playerActionStates.Remove(player.Id);
        MoveUser(user, player.Id);
        State.LeadUser = user;
    }

    /// <summary>
    /// Every change of control goes through here. A button the person is holding was pressed for the player they
    /// leave, so it does nothing for this one until it is let go: no slide and no kick they did not ask for.
    /// </summary>
    private void MoveUser(int user, int playerId)
    {
        State.SetUserPlayer(user, playerId);
        _userButtonIgnored[user] = _userButtonDown[user];
    }

    private void ResolveGoalkeeperZone(PlayerState goalkeeper)
    {
        var field = State.Field;
        var minX = goalkeeper.Team == TeamSide.Home
            ? field.Left + Tuning.GoalkeeperMinLineDistance
            : field.Right - Tuning.GoalkeeperMaxAdvanceDistance;
        var maxX = goalkeeper.Team == TeamSide.Home
            ? field.Left + Tuning.GoalkeeperMaxAdvanceDistance
            : field.Right - Tuning.GoalkeeperMinLineDistance;
        var minY = Math.Max(field.Top + goalkeeper.Radius, field.GoalTop - Tuning.GoalkeeperLateralPadding);
        var maxY = Math.Min(field.Bottom - goalkeeper.Radius, field.GoalBottom + Tuning.GoalkeeperLateralPadding);
        var clamped = new Vector2(
            Math.Clamp(goalkeeper.Position.X, minX, maxX),
            Math.Clamp(goalkeeper.Position.Y, minY, maxY));

        if (clamped.X != goalkeeper.Position.X)
        {
            goalkeeper.Velocity = new Vector2(0f, goalkeeper.Velocity.Y);
        }

        if (clamped.Y != goalkeeper.Position.Y)
        {
            goalkeeper.Velocity = new Vector2(goalkeeper.Velocity.X, 0f);
        }

        goalkeeper.Position = clamped;
    }

    private void ResolvePlayerBounds(PlayerState player)
    {
        var field = State.Field;
        var minX = field.Left + player.Radius;
        var maxX = field.Right - player.Radius;
        var minY = field.Top + player.Radius;
        var maxY = field.Bottom - player.Radius;
        var position = player.Position;
        var velocity = player.Velocity;

        if ((position.X < minX && velocity.X < 0f) || (position.X > maxX && velocity.X > 0f))
        {
            velocity.X = 0f;
        }

        if ((position.Y < minY && velocity.Y < 0f) || (position.Y > maxY && velocity.Y > 0f))
        {
            velocity.Y = 0f;
        }

        player.Position = new Vector2(
            Math.Clamp(position.X, minX, maxX),
            Math.Clamp(position.Y, minY, maxY));
        player.Velocity = velocity;
    }

    private void CheckBallRules()
    {
        var field = State.Field;
        var ball = State.Ball;
        if (ball.IsPossessed)
        {
            // A ball carried over a line at a player's feet is out like any other, against the carrier.
            // A goalkeeper holding the ball is left alone: carrying it over the own goal line is not modelled.
            var carrier = State.Players.First(player => player.Id == ball.PossessorId);
            var inside = ball.Position.X >= field.Left && ball.Position.X <= field.Right
                && ball.Position.Y >= field.Top && ball.Position.Y <= field.Bottom;
            if (ball.ControlKind != BallControlKind.Feet || inside)
            {
                return;
            }

            State.LastTouchTeam = carrier.Team;
        }


        if (ball.Position.Y < field.Top || ball.Position.Y > field.Bottom)
        {
            var kickInTeam = TeamAwardedAgainstLastTouch(ball.Position);
            var kickInSpot = ClampToField(ball.Position);
            StopForRestart(new MatchEvent(
                MatchEventType.TouchlineOut,
                RestartKind.KickIn,
                kickInTeam,
                kickInSpot,
                Description: $"Kick-in to {kickInTeam}."));
            PlaceRestartTaker(kickInTeam, kickInSpot, new Vector2(0f, -MathF.Sign(kickInSpot.Y)));
            return;
        }

        if (ball.Position.X < field.Left || ball.Position.X > field.Right)
        {
            // Straight in from a kick-in or an indirect free kick is no goal: the ball has gone out over the goal line.
            if (ball.Position.Y >= field.GoalTop && ball.Position.Y <= field.GoalBottom && !_restartNotToScoreUntouched)
            {
                var scoringTeam = ball.Position.X > field.Right ? TeamSide.Home : TeamSide.Away;
                if (scoringTeam == TeamSide.Home)
                {
                    State.HomeScore++;
                }
                else
                {
                    State.AwayScore++;
                }

                State.AddFeedback(
                    GameplayFeedbackType.GoalScored,
                    player: null,
                    ball.Position,
                    scoringTeam == TeamSide.Home ? Vector2.UnitX : -Vector2.UnitX,
                    1f);

                StopForRestart(new MatchEvent(
                    MatchEventType.GoalScored,
                    RestartKind.Kickoff,
                    scoringTeam,
                    Position: Vector2.Zero,
                    Description: $"{scoringTeam} scored."));
                ResetForKickoff(scoringTeam == TeamSide.Home ? TeamSide.Away : TeamSide.Home);
                return;
            }

            var defendingTeam = ball.Position.X < field.Left ? TeamSide.Home : TeamSide.Away;
            if (State.LastTouchTeam == defendingTeam)
            {
                var cornerTeam = Opponent(defendingTeam);
                var cornerSpot = new Vector2(
                    ball.Position.X < field.Left ? field.Left : field.Right,
                    ball.Position.Y < 0f ? field.Top : field.Bottom);
                StopForRestart(new MatchEvent(
                    MatchEventType.GoalLineOut,
                    RestartKind.Corner,
                    cornerTeam,
                    cornerSpot,
                    Description: $"Corner to {cornerTeam}."));
                PlaceRestartTaker(
                    cornerTeam,
                    cornerSpot,
                    new Vector2(-MathF.Sign(cornerSpot.X), -MathF.Sign(cornerSpot.Y)));
                return;
            }

            StopForRestart(new MatchEvent(
                MatchEventType.GoalLineOut,
                RestartKind.GoalClearance,
                defendingTeam,
                ClampToField(ball.Position),
                Description: $"Goal clearance to {defendingTeam}."));
            BeginGoalkeeperHandsPossession(State.Players.First(player =>
                player.Team == defendingTeam && player.IsGoalkeeper));
        }
    }

    private static TeamSide Opponent(TeamSide team)
    {
        return team == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
    }

    private TeamSide TeamAwardedAgainstLastTouch(Vector2 ballPosition)
    {
        // With no recorded touch (hand-built states), give the ball to the team defending that half.
        return State.LastTouchTeam is TeamSide lastTouch
            ? Opponent(lastTouch)
            : ballPosition.X < 0f ? TeamSide.Home : TeamSide.Away;
    }

    /// <summary>
    /// Sets up a kick-in or corner: the awarded team's nearest outfielder gets the ball at the spot,
    /// facing into the court, and opponents are moved back to the required distance.
    /// </summary>
    // ponytail: the taker is teleported and players stand still during the stoppage. Near a corner the court edge can leave a
    // moved opponent closer than the required distance. Walk-to-ball and repositioning runs are
    // the upgrade path once restarts have been playtested.
    private void PlaceRestartTaker(TeamSide team, Vector2 spot, Vector2 inward)
    {
        var taker = State.Players
            .Where(player => player.Team == team && player.Role == PlayerRole.Outfield)
            .OrderBy(player => Vector2.DistanceSquared(player.Position, spot))
            .ThenBy(player => player.Id)
            .First();
        taker.Position = spot;
        taker.Velocity = Vector2.Zero;
        taker.Facing = Azimuth.FromVector(inward).Quantized(8);
        // The nearest player may have been mid-tackle when the ball went out.
        taker.SlideTicksRemaining = 0;
        taker.SlideRecoveryTicksRemaining = 0;

        foreach (var opponent in State.Players.Where(player =>
                     player.Team != team && player.Role == PlayerRole.Outfield))
        {
            var offset = opponent.Position - spot;
            var nearest = Tuning.RestartOpponentDistance + opponent.Radius + Tuning.FootReach;
            if (offset.Length() >= nearest)
            {
                continue;
            }

            opponent.Position = ClampToField(spot + SafeNormalize(offset, inward) * nearest);
            opponent.Velocity = Vector2.Zero;
        }

        _restartWallTeam = team;
        _restartWallSpot = spot;
        _restartWallRadius = Tuning.RestartOpponentDistance;
        _restartWallKind = State.LastEvent.Restart;
        _restartWallInward = inward;
        _restartPlayedDistance = Tuning.RestartPlayedDistance;
        _restartWallTicks = Tuning.RestartProtectionTicks;

        taker.HasPossession = true;
        BeginControlledPossession(taker);
    }

    /// <summary>
    /// The four-second count: a kick-in or free kick not played in time goes to the other team at the
    /// same spot, and a corner becomes their goal clearance.
    /// </summary>
    private void GiveRestartToOtherTeam()
    {
        var team = Opponent(_restartWallTeam);
        var spot = _restartWallSpot;
        if (_restartWallKind == RestartKind.Kickoff)
        {
            StopForRestart(new MatchEvent(
                MatchEventType.FourSeconds,
                RestartKind.Kickoff,
                team,
                spot,
                Description: $"Four seconds. Kickoff to {team}."));
            ResetForKickoff(team);
            return;
        }

        if (_restartWallKind == RestartKind.Corner)
        {
            StopForRestart(new MatchEvent(
                MatchEventType.FourSeconds,
                RestartKind.GoalClearance,
                team,
                spot,
                Description: $"Four seconds. Goal clearance to {team}."));
            BeginGoalkeeperHandsPossession(State.Players.First(player => player.Team == team && player.IsGoalkeeper));
            return;
        }

        // A penalty or 10 m kick not taken in time is an ordinary free kick for the defending team.
        var kind = _restartWallKind is RestartKind.KickIn or RestartKind.IndirectFreeKick
            ? _restartWallKind
            : RestartKind.FreeKick;
        var inward = kind == RestartKind.KickIn ? _restartWallInward : FacingForTeam(team).ToUnitVector();
        StopForRestart(new MatchEvent(
            MatchEventType.FourSeconds,
            kind,
            team,
            spot,
            Description: $"Four seconds. The ball goes to {team}."));
        PlaceRestartTaker(team, spot, inward);
    }

    private void StopForRestart(MatchEvent matchEvent)
    {
        State.Ball.Position = matchEvent.Position;
        State.Ball.Velocity = Vector2.Zero;
        State.Ball.Height = 0f;
        State.Ball.VerticalVelocity = 0f;
        State.Ball.CurveSpinZ = 0f;
        State.Ball.PossessorId = null;
        State.Ball.ControlKind = BallControlKind.None;
        foreach (var player in State.Players)
        {
            player.HasPossession = false;
            player.ActionCharge01 = 0f;
        }

        _playerActionStates.Clear();
        _shotTeamWhileActionHeld = null;
        _shotActionPlayerId = null;

        _restartWallTicks = 0;
        _spotKickTakerId = null;
        Blue.Cancelled = Red.Cancelled = true;
        Red.Sprint = Red.Fire = 0;
        BoostShooter = Sprinter = 0;
        _restartNotToScoreUntouched = false;
        _goalkeeperBarredTeam = null;
        State.IsBallOutOfPlay = true;
        State.RestartTicksRemaining = Tuning.RestartDelayTicks;
        State.LastEvent = matchEvent;
        TakeUserOffGoalkeeper();
    }

    private void ResetForKickoff(TeamSide kickoffTeam)
    {
        _playerActionStates.Clear();
        _shotTeamWhileActionHeld = null;
        _shotActionPlayerId = null;
        // Half-time can interrupt any action, so nothing from the old passage of play may leak through.
        _ballCollectionCooldownTicks = 0;
        _releasedByPlayerId = null;
        _releasedByCollectionBlockTicks = 0;
        _goalkeeperPossessionTicks = 0;
        foreach (var candidate in State.Players)
        {
            candidate.Position = candidate.KickoffPosition;
            candidate.Velocity = Vector2.Zero;
            candidate.Facing = FacingForTeam(candidate.Team);
            candidate.HasPossession = false;
            candidate.DribbleStepDistance = 0f;
            candidate.SlideTicksRemaining = 0;
            candidate.SlideRecoveryTicksRemaining = 0;
        }

        // The forward-most outfielder takes it, so the players behind stay available for the first pass.
        var player = State.Players
            .Where(candidate => candidate.Team == kickoffTeam && candidate.Role == PlayerRole.Outfield)
            .OrderBy(candidate => candidate.KickoffPosition.LengthSquared())
            .ThenBy(candidate => candidate.Id)
            .First();
        if (player.Team == UserControlledTeam)
        {
            TransferUserControlToOutfielder(player);
        }
        else
        {
            var userOutfielder = State.Players
                .Where(candidate => candidate.Team == UserControlledTeam && candidate.Role == PlayerRole.Outfield)
                .OrderBy(candidate => Vector2.DistanceSquared(candidate.Position, State.Ball.Position))
                .ThenBy(candidate => candidate.Id)
                .FirstOrDefault();
            if (userOutfielder is not null)
            {
                TransferUserControlToOutfielder(userOutfielder);
            }
        }

        // Standing over the ball: any further back and it is outside the taker's control,
        // which turns the kickoff into a loose ball that both teams run at.
        // A person's taker stands behind the ball facing forward, as in open play, so the stick pushed forward
        // carries the ball at once; from the far side a half turn knocked it on to the other team.
        // A computer's taker faces its own half from the far side of the ball: it sees its team-mates and taps
        // back, where facing forward it carried the ball sideways and the team that scored got the shots.
        // Every team-mate is behind the centre line; PassBall sends the first tap to the nearest of them.
        // Whose taker he is was settled just above: on a team people play, one of them always has him.
        var forward = FacingForTeam(kickoffTeam);
        var facing = State.UserOf(player.Id) is not null || (Duel && kickoffTeam != UserControlledTeam)
            ? forward
            : FacingForTeam(kickoffTeam == TeamSide.Home ? TeamSide.Away : TeamSide.Home);
        player.Position = -facing.ToUnitVector() * Tuning.DribbleLeadDistance;
        player.Velocity = Vector2.Zero;
        player.Facing = facing;
        player.HasPossession = true;

        State.Ball.Position = Vector2.Zero;
        State.Ball.Velocity = Vector2.Zero;
        State.Ball.Height = 0f;
        State.Ball.VerticalVelocity = 0f;
        State.Ball.CurveSpinZ = 0f;
        State.Ball.PossessorId = player.Id;
        State.Ball.ControlKind = BallControlKind.Feet;
        _aftertouchTicksRemaining = 0;
        _aftertouchPlayerId = null;
        _newPossessionProtectionTicks = Tuning.NewPossessionProtectionTicks;
        _dribbleSecureTicksRemaining = Tuning.DribbleSecureTicksAfterTouch;
        _dribbleRisk = 0f;
        _dribbleSustain01 = 0f;
        _previousDribbleMoveDirection = Vector2.Zero;
        _previousDribbleSideDistance = 0f;
        _lastDribbleTurn01 = 0f;
        _lastPossessionTeam = kickoffTeam;
        State.LastTouchTeam = kickoffTeam;

        _restartWallTeam = kickoffTeam;
        _restartWallSpot = Vector2.Zero;
        _restartWallRadius = State.Field.CenterCircleRadius;
        _restartWallKind = RestartKind.Kickoff;
        _restartPlayedDistance = State.Field.CenterCircleRadius;
        _restartWallTicks = Tuning.KickoffProtectionTicks;
        if (_restartWallTicks > 0)
        {
            foreach (var opponent in State.Players.Where(candidate => candidate.Team != kickoffTeam))
            {
                KeepAwayFromRestart(opponent);
            }
        }
    }

    /// <summary>
    /// The other team waits at a distance (the centre circle at a kickoff, 5 m at a kick-in, corner or
    /// free kick) until the restart is played. It is a wall for whoever moves the player, so a person
    /// and a computer player are held alike.
    /// </summary>
    private void KeepAwayFromRestart(PlayerState player)
    {
        // Held so that not even a stretched leg is inside the distance.
        var nearest = _restartWallRadius + player.Radius + Tuning.FootReach;
        var offset = player.Position - _restartWallSpot;
        if (_spotKickTakerId is not null)
        {
            // Behind the ball: no nearer the goal than it is.
            var ahead = Vector2.Dot(offset, _restartWallInward);
            if (ahead > 0f)
            {
                offset -= _restartWallInward * ahead;
                player.Position = _restartWallSpot + offset;
            }
        }

        var distance = offset.Length();
        if (distance >= nearest)
        {
            return;
        }

        var fallback = _spotKickTakerId is not null ? -_restartWallInward : -FacingForTeam(player.Team).ToUnitVector();
        var outward = distance > 0.0001f ? offset / distance : fallback;
        player.Position = _restartWallSpot + outward * nearest;
        var outwardSpeed = Vector2.Dot(player.Velocity, outward);
        if (outwardSpeed < 0f)
        {
            player.Velocity -= outward * outwardSpeed;
        }
    }

    private Vector2 ClampToField(Vector2 position)
    {
        var field = State.Field;
        return new Vector2(
            Math.Clamp(position.X, field.Left, field.Right),
            Math.Clamp(position.Y, field.Top, field.Bottom));
    }

    private static Azimuth FacingForTeam(TeamSide team)
    {
        return team == TeamSide.Home ? Azimuth.East : Azimuth.West;
    }

    private static PlayerState CreatePlayer(
        int id,
        string name,
        byte shirtNumber,
        TeamSide team,
        FutsalOutfieldRole futsalRole,
        Vector2 position,
        PhysicsTuning tuning,
        Azimuth facing,
        PlayerAttributes attributes)
    {
        var speed01 = attributes.Speed01;
        return new PlayerState(id, name, team, position)
        {
            ShirtNumber = shirtNumber,
            Facing = facing,
            FutsalRole = futsalRole,
            Attributes = attributes,
            Radius = tuning.PlayerRadius,
            MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick * Lerp(0.82f, 1.1f, speed01),
            AccelerationPerTick = tuning.PlayerAccelerationPerTick,
            FrictionPerTick = tuning.PlayerFrictionPerTick
        };
    }

    private static PlayerState CreateGoalkeeper(
        int id,
        string name,
        byte shirtNumber,
        TeamSide team,
        Vector2 position,
        PhysicsTuning tuning)
    {
        var attributes = new PlayerAttributes(8, 4, 4, 4, 8, 8, 4);
        return new PlayerState(id, name, team, position)
        {
            ShirtNumber = shirtNumber,
            Role = PlayerRole.Goalkeeper,
            GoalkeeperAttributes = GoalkeeperAttributes.Default,
            Facing = FacingForTeam(team),
            Attributes = attributes,
            Radius = tuning.PlayerRadius,
            MaxSpeedPerTick = tuning.GoalkeeperMaxSpeedPerTick,
            AccelerationPerTick = tuning.GoalkeeperAccelerationPerTick,
            FrictionPerTick = tuning.PlayerFrictionPerTick
        };
    }

    private static bool FacesOwnGoalLine(PlayerState player)
    {
        return Vector2.Dot(player.Facing.ToUnitVector(), FacingForTeam(player.Team).ToUnitVector()) < -0.01f;
    }

    private bool IsHoldingBallInHands(PlayerState player)
    {
        return player.IsGoalkeeper
            && player.HasPossession
            && State.Ball.PossessorId == player.Id
            && State.Ball.ControlKind == BallControlKind.GoalkeeperHands;
    }

    private bool IsInsideOwnPenaltyArea(TeamSide team, Vector2 position)
    {
        return State.Field.ContainsInPenaltyArea(team, position);
    }

    private static Vector2 ClosestPointOnSegment(Vector2 point, Vector2 segmentStart, Vector2 segmentEnd)
    {
        var segment = segmentEnd - segmentStart;
        var lengthSquared = segment.LengthSquared();
        if (lengthSquared <= 0.0001f)
        {
            return segmentStart;
        }

        var amount = Math.Clamp(Vector2.Dot(point - segmentStart, segment) / lengthSquared, 0f, 1f);
        return segmentStart + segment * amount;
    }

    private static Vector2 Approach(Vector2 current, Vector2 target, float maxDelta)
    {
        var delta = target - current;
        var distance = delta.Length();
        if (distance <= maxDelta || distance <= 0.0001f)
        {
            return target;
        }

        return current + delta / distance * maxDelta;
    }

    private static Vector2 ClampLength(Vector2 vector, float maxLength)
    {
        var lengthSquared = vector.LengthSquared();
        if (lengthSquared <= maxLength * maxLength)
        {
            return vector;
        }

        return Vector2.Normalize(vector) * maxLength;
    }

    private static Vector2 SafeNormalize(Vector2 vector, Vector2 fallback)
    {
        return vector.LengthSquared() <= 0.0001f ? fallback : Vector2.Normalize(vector);
    }

    private static Vector2 CompensateForRunnerCarry(Vector2 desiredDirection, float kickSpeed, Vector2 runnerCarry)
    {
        var desired = SafeNormalize(desiredDirection, Vector2.UnitX);
        if (kickSpeed <= 0.0001f || runnerCarry.LengthSquared() <= 0.0001f)
        {
            return desired;
        }

        var parallelCarry = Vector2.Dot(runnerCarry, desired);
        var lateralCarrySquared = MathF.Max(
            0f,
            runnerCarry.LengthSquared() - parallelCarry * parallelCarry);
        var kickSpeedSquared = kickSpeed * kickSpeed;
        if (lateralCarrySquared >= kickSpeedSquared)
        {
            return desired;
        }

        var resultingSpeed = parallelCarry + MathF.Sqrt(kickSpeedSquared - lateralCarrySquared);
        if (resultingSpeed <= 0.0001f)
        {
            return desired;
        }

        return SafeNormalize(desired * resultingSpeed - runnerCarry, desired);
    }

    private static float Lerp(float from, float to, float amount)
    {
        return from + (to - from) * amount;
    }

    private static float ApproachScalar(float current, float target, float maxDelta)
    {
        if (current < target)
        {
            return Math.Min(current + maxDelta, target);
        }

        return Math.Max(current - maxDelta, target);
    }

    private void EvaluateDribbleControlRisk(PlayerState player)
    {
        _dribbleSecureTicksRemaining = Math.Max(0, _dribbleSecureTicksRemaining - 1);
        _dribbleRisk *= Tuning.DribbleRiskDecayPerTick;

        var speed01 = Math.Clamp(player.Velocity.Length() / MathF.Max(0.0001f, player.MaxSpeedPerTick), 0f, 1f);
        if (speed01 <= 0.06f)
        {
            _dribbleRisk *= 0.84f;
            _dribbleSustain01 = Math.Max(0f, _dribbleSustain01 - 0.05f);
            _previousDribbleMoveDirection = Vector2.Zero;
            _previousDribbleSideDistance = 0f;
            _lastDribbleTurn01 = 0f;
            return;
        }

        var control01 = player.Attributes.BallControl01;
        var velocityDirection = SafeNormalize(player.Velocity, player.Facing.ToUnitVector());
        var currentMoveDirection = player.Facing.ToUnitVector();
        var turn01 = 0f;
        if (_previousDribbleMoveDirection.LengthSquared() > 0.0001f)
        {
            turn01 = (1f - Math.Clamp(Vector2.Dot(_previousDribbleMoveDirection, currentMoveDirection), -1f, 1f)) * 0.5f;
        }

        _previousDribbleMoveDirection = currentMoveDirection;
        var turn01Adjusted = MathF.Pow(Math.Clamp(turn01, 0f, 1f), 0.65f);
        _lastDribbleTurn01 = turn01Adjusted;

        var offset = State.Ball.Position - player.Position;
        var distance = offset.Length();
        var excessDistance01 = Math.Clamp(
            (distance - Tuning.DribbleLeadDistance) / MathF.Max(0.0001f, Tuning.DribbleHighControlMaxDistance),
            0f,
            1f);
        var right = new Vector2(-velocityDirection.Y, velocityDirection.X);
        var sideDistance = MathF.Abs(Vector2.Dot(offset, right));
        var sideChange01 = Math.Clamp(
            MathF.Abs(sideDistance - _previousDribbleSideDistance) /
            MathF.Max(0.0001f, Reach(player) + Tuning.PossessionDistance),
            0f,
            1f);
        _previousDribbleSideDistance = sideDistance;
        var sideDistance01 = Math.Clamp(
            sideDistance / MathF.Max(0.0001f, Reach(player) + Tuning.PossessionDistance),
            0f,
            1f);
        var careless01 = Math.Clamp(MathF.Max(turn01Adjusted, sideChange01 * 1.2f), 0f, 1f);
        if (careless01 <= 0.008f)
        {
            _dribbleRisk *= 0.93f;
        }

        _dribbleSustain01 = Math.Clamp(_dribbleSustain01 + Tuning.DribbleSustainRampPerTick, 0f, 1f);
        var sustainMultiplier = 1f + _dribbleSustain01 * (Tuning.DribbleSustainMaxMultiplier - 1f);

        var secureMultiplier = _dribbleSecureTicksRemaining > 0 ? 0.42f : 1f;
        var turnRisk = turn01Adjusted
            * speed01
            * (1f - control01)
            * Tuning.DribbleRiskTurnGainPerTick
            * secureMultiplier
            * sustainMultiplier;
        var distanceRisk = excessDistance01
            * speed01
            * careless01
            * (1.1f - control01 * 0.7f)
            * Tuning.DribbleRiskDistanceGainPerTick
            * sustainMultiplier;
        var sideRisk = sideDistance01
            * speed01
            * careless01
            * (1.05f - control01 * 0.6f)
            * Tuning.DribbleRiskDistanceGainPerTick
            * 0.9f
            * sustainMultiplier;

        // Running pressure amplifies poor touches, but a clean straight run is never a reason by itself
        // to take control away from the player.
        _dribbleRisk += turnRisk + distanceRisk + sideRisk;

        if (_dribbleRisk > Tuning.DribbleRiskBreakThreshold)
        {
            LoseBall(player);
        }
    }

    private static float NormalizeAftertouchInput(float value, float deadzone)
    {
        var abs = MathF.Abs(value);
        if (abs <= deadzone)
        {
            return 0f;
        }

        var normalized = (abs - deadzone) / Math.Max(0.0001f, 1f - deadzone);
        return MathF.Sign(value) * Math.Clamp(normalized, 0f, 1f);
    }

    private sealed class PlayerActionInputState
    {
        public bool PreviousActionDown { get; set; }
        public bool ActionCommittedThisHold { get; set; }
        public int ActionHeldTicks { get; set; }
    }
}
