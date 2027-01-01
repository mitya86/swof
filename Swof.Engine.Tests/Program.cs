using Swof.Engine;
using Swof.Engine.AI;
using System.Numerics;

var tests = new (string Name, Action Test)[]
{
    ("default match starts with active player in possession", DefaultMatchStartsWithPossession),
    ("default match is five-a-side with all futsal roles", DefaultMatchIsFiveASideWithFutsalRoles),
    ("default court uses international futsal dimensions", DefaultCourtUsesFutsalDimensions),
    ("default tuning uses a readable futsal tempo", DefaultTuningUsesReadableFutsalTempo),
    ("legacy tuning profile falls back to current defaults", LegacyTuningProfileFallsBackToCurrentDefaults),
    ("futsal penalty area uses curved post-centered boundaries", FutsalPenaltyAreaUsesCurvedBoundaries),
    ("default match has one goalkeeper per team", DefaultMatchHasOneGoalkeeperPerTeam),
    ("officials stay outside player possession state", OfficialsStayOutsidePlayerPossessionState),
    ("goalkeeper cannot be selected as a normal pass target", GoalkeeperCannotBeNormalPassTarget),
    ("off ball goalkeeper ignores direct movement input", OffBallGoalkeeperIgnoresDirectMovementInput),
    ("goalkeeper AI remains inside its keeper zone", GoalkeeperAiRemainsInsideKeeperZone),
    ("goalkeeper does not stand on its own goal line", GoalkeeperKeepsOffItsLine),
    ("goalkeeper catches a low shot across a simulation tick", GoalkeeperCatchesSweptLowShot),
    ("goalkeeper does not catch a ball above reachable height", GoalkeeperDoesNotCatchHighBall),
    ("user aims but cannot move goalkeeper during distribution", UserAimsButCannotMoveGoalkeeperDuringDistribution),
    ("a goalkeeper does not aim behind him", GoalkeeperDoesNotAimBehindHim),
    ("a goalkeeper who collects a ball behind him turns forward", GoalkeeperCollectingBehindHimTurnsForward),
    ("a goalkeeper does not throw to a team-mate in front of his own goal", GoalkeeperDoesNotThrowToMateInOwnGoalmouth),
    ("computer goalkeeper selects a defender and distributes without stealing team control", ComputerGoalkeeperSelectsDefenderAndDistributes),
    ("match with no user team treats both goalkeepers alike", MatchWithNoUserTeamTreatsBothGoalkeepersAlike),
    ("goalkeeper holding the ball four seconds gives an indirect free kick", GoalkeeperHoldingFourSecondsGivesIndirectFreeKick),
    ("computer goalkeeper releases the ball inside the count", ComputerGoalkeeperReleasesInsideTheCount),
    ("goalkeeper may not play the ball again before an opponent touches it", GoalkeeperMayNotPlayBallAgainBeforeOpponentTouches),
    ("indirect free kick straight into the goal does not count", IndirectFreeKickStraightIntoGoalDoesNotCount),
    ("a goal cannot be scored straight from a kick-in", KickInStraightIntoGoalDoesNotCount),
    ("a computer taker passes an indirect free kick", ComputerTakerPassesIndirectFreeKick),
    ("pressed carrier in its own half does not carry toward its own goal", PressedCarrierInOwnHalfDoesNotCarryTowardOwnGoal),
    ("computer carrier turns a quarter at a time", ComputerCarrierTurnsAQuarterAtATime),
    ("wide players offer ahead of the ball", WidePlayersOfferAheadOfBall),
    ("carrier does not pass within an opponent's reach", CarrierDoesNotPassWithinOpponentsReach),
    ("pressed carrier in its own third passes at once", PressedCarrierInOwnThirdPassesAtOnce),
    ("pressed carrier can pass away from the presser but not through it", PressedCarrierCanPassAwayFromPresserButNotThroughIt),
    ("active player can dribble the ball", ActivePlayerCanDribble),
    ("holding beyond the tap window commits a shot before release", HeldActionCommitsShotBeforeRelease),
    ("goal is detected and scored", GoalIsDetectedAndScored),
    ("touchline out is detected", TouchlineOutIsDetected),
    ("accumulator matches direct fixed ticks", AccumulatorMatchesDirectTicks),
    ("movement updates facing azimuth", MovementUpdatesFacingAzimuth),
    ("neutral input keeps facing for dribble", NeutralInputKeepsFacingForDribble),
    ("player acceleration is quick but progressive", PlayerAccelerationIsQuickButProgressive),
    ("player stops promptly after input release", PlayerStopsPromptlyAfterInputRelease),
    ("a loose ball slows fast at first, then rolls on", LooseBallSlowsFastAtFirstThenRollsOn),
    ("player turns across momentum responsively", PlayerTurnsAcrossMomentumResponsively),
    ("player reversal takes effect promptly", PlayerReversalTakesEffectPromptly),
    ("diagonal movement preserves the speed cap", DiagonalMovementPreservesSpeedCap),
    ("boundary contact cancels only outward momentum", BoundaryContactCancelsOnlyOutwardMomentum),
    ("controlled ball is not glued to carry point", ControlledBallIsNotGluedToCarryPoint),
    ("dribble touches accelerate ball", DribbleTouchesAccelerateBall),
    ("dribble touch redirects ball along new facing", DribbleTouchRedirectsBallAlongNewFacing),
    ("turning keeps controlled ball in front", TurningKeepsControlledBallInFront),
    ("collecting loose ball settles into control", CollectingLooseBallSettlesIntoControl),
    ("straight dribble keeps ball under control", StraightDribbleKeepsBallUnderControl),
    ("stopped player keeps ball trapped in control radius", StoppedPlayerKeepsBallTrappedInControlRadius),
    ("stationary lead depends on ball control skill", StationaryLeadDependsOnBallControlSkill),
    ("low control player can lose ball on abrupt turn", LowControlPlayerCanLoseBallOnAbruptTurn),
    ("kick uses stored facing azimuth", KickUsesStoredFacingAzimuth),
    ("quick tap performs pass", QuickTapPerformsPass),
    ("a tap with nobody ahead goes to the team-mate nearest the facing", TapWithNobodyAheadFindsNearestToFacing),
    ("pass inside the intended direction targets teammate", PassInsideIntendedDirectionTargetsTeammate),
    ("a tap with every team-mate beyond pass range goes along the facing", PassBeyondAssistanceRangeStaysUntargeted),
    ("diagonal goal shot selects the intended side", DiagonalGoalShotSelectsIntendedSide),
    ("away diagonal goal shot mirrors home aiming", AwayDiagonalGoalShotMirrorsHomeAiming),
    ("shot aimed away from goal stays unassisted", ShotAimedAwayFromGoalStaysUnassisted),
    ("side input after contact curves the shot", SideInputAfterContactCurvesShot),
    ("forward and backward aftertouch drive and lift the shot", ForwardAndBackwardAftertouchChangeHeight),
    ("late height input cannot relaunch the ball", LateHeightInputCannotRelaunchBall),
    ("ground spin damps without curling the rolling ball", GroundSpinDampsWithoutCurlingRollingBall),
    ("held shot passes through friendly players", HeldShotPassesThroughFriendlyPlayers),
    ("pass stops passer immediately", PassStopsPasserImmediately),
    ("targeted pass switches active player", TargetedPassSwitchesActivePlayer),
    ("untargeted pass keeps active player", UntargetedPassKeepsActivePlayer),
    ("a held stick does not run the receiver off the pass", HeldStickDoesNotRunReceiverOffThePass),
    ("opponent can intercept loose pass", OpponentCanInterceptLoosePass),
    ("non active possessor controls ball", NonActivePossessorControlsBall),
    ("home AI collector becomes the human-controlled player", HomeAiCollectorBecomesHumanControlledPlayer),
    ("passive challenger can win controlled ball", PassiveChallengerCanWinControlledBall),
    ("high control player resists passive challenge", HighControlPlayerResistsPassiveChallenge),
    ("equal carrier keeps the ball from a challenger behind but not in front", EqualCarrierKeepsBallFromBehindButNotInFront),
    ("sliding tackle has travel and recovery phases", SlidingTackleHasTravelAndRecoveryPhases),
    ("sliding tackle can knock ball loose", SlidingTackleCanKnockBallLoose),
    ("holding after contact cannot accelerate the shot", HoldingAfterContactCannotAccelerateShot),
    ("shot lift is applied entirely at contact", ShotLiftIsAppliedEntirelyAtContact),
    ("long pass lifts ball", LongPassLiftsBall),
    ("gravity returns loose ball to ground", GravityReturnsLooseBallToGround),
    ("render snapshot interpolates between ticks", RenderSnapshotInterpolatesBetweenTicks),
    ("input buffer preserves a quick tap until fixed ticks consume it", InputBufferPreservesQuickTap),
    ("a frame of several ticks shows each tick to whoever watches", FrameShowsEachTickToWatcher),
    ("action feedback events are ordered and emitted exactly once", ActionFeedbackEventsAreExactlyOnce),
    ("feedback routes only to the local team", FeedbackRoutesOnlyToLocalTeam),
    ("feedback stereo pan follows event direction", FeedbackStereoPanFollowsEventDirection),
    ("render snapshot presents current action intent without interpolation delay", RenderSnapshotPresentsCurrentActionIntent),
    ("render snapshot presents contact pose on the authoritative tick", RenderSnapshotPresentsContactPose),
    ("computer player skips unavailable instructions and breaks ties deterministically", ComputerPlayerSkipsUnavailableInstructionsAndBreaksTies),
    ("tactical priorities change computer player instruction selection", TacticalPrioritiesChangeInstructionSelection),
    ("closest teammate recognizes and pursues a loose ball", ClosestTeammateRecognizesAndPursuesLooseBall),
    ("ball carrier selects safe space and a clear passing lane", BallCarrierSelectsSafeSpaceAndClearPassingLane),
    ("live away AI carries and circulates possession", LiveAwayAiCarriesAndCirculatesPossession),
    ("off-ball teammate chooses an open passing position", OffBallTeammateChoosesOpenPassingPosition),
    ("live home AI teammates move to passing options", LiveHomeAiTeammatesMoveToPassingOptions),
    ("defenders mark distinct opponents from compact goal-side positions", DefendersMarkDistinctOpponentsFromCompactGoalSidePositions),
    ("live two-team AI combines pass support and defensive marking", LiveTwoTeamAiCombinesPassSupportAndDefensiveMarking),
    ("opponent possession selects an active defender with AI cover", OpponentPossessionSelectsActiveDefenderWithAiCover),
    ("team shape follows the active teammate while preserving roles", TeamShapeFollowsActiveTeammate),
    ("control frame moves multiple outfielders in one tick", ControlFrameMovesMultipleOutfielders),
    ("control frame tracks action edges independently per player", ControlFrameTracksIndependentActionEdges),
    ("live computer controller preserves human input and moves eligible AI", LiveComputerControllerPreservesHumanInputAndMovesAi),
    ("team-scoped AI moves teammates while opponents remain still", TeamScopedAiMovesTeammatesWhileOpponentsRemainStill),
    ("scripted match with live AI replays to an identical state", ScriptedMatchWithLiveAiReplaysIdentically),
    ("kick-in is awarded against the team that last touched the ball", KickInIsAwardedAgainstLastTouch),
    ("goal-line exit is a corner or a goal clearance by last touch", GoalLineExitIsCornerOrGoalClearance),
    ("stopped play resumes on its own with the clock held", StoppedPlayResumesOnItsOwnWithClockHeld),
    ("opponents are moved back from a kick-in", OpponentsAreMovedBackFromKickIn),
    ("opponents stay five metres from a kick-in until it is played", OpponentsStayAwayFromKickInUntilPlayed),
    ("a kick-in is kicked, not run in", KickInTakerStandsUntilTheBallIsKicked),
    ("a computer's kick-in taker stands and passes to a team-mate", ComputerKickInTakerStandsAndPasses),
    ("a computer's kick-in taker kicks with nobody free and does not shoot", ComputerKickInTakerKicksWithNobodyFreeAndDoesNotShoot),
    ("a person's restart is not taken for them", PersonsRestartIsNotTakenForThem),
    ("control follows the ball while the other team carries it", ControlFollowsTheBallWhenDefending),
    ("a restart not played in four seconds goes to the other team", RestartNotPlayedInFourSecondsGoesToOtherTeam),
    ("button held through a stoppage does not kick on resume", ButtonHeldThroughStoppageDoesNotKickOnResume),
    ("unattended match keeps resuming after forced outs", UnattendedMatchKeepsResumingAfterForcedOuts),
    ("sliding player takes a restart on their feet", SlidingPlayerTakesRestartOnTheirFeet),
    ("goal resets every player to kickoff positions", GoalResetsEveryPlayerToKickoffPositions),
    ("match plays two halves and then stays finished", MatchPlaysTwoHalvesAndThenStaysFinished),
    ("half-time interrupts live play cleanly", HalfTimeInterruptsLivePlayCleanly),
    ("computer carrier shoots from range and leaves the shot alone", ComputerCarrierShootsFromRangeAndLeavesTheShotAlone),
    ("a computer curls a shot the goalkeeper can reach out towards the post", ComputerCurlsShotTowardsPost),
    ("a computer lifts a shot from distance only at the touch that lifts", ComputerLiftsShotFromDistance),
    ("computer carrier does not shoot from distance or through a defender", ComputerCarrierDoesNotShootFromDistanceOrThroughDefender),
    ("computer presser slides at a carrier within reach", ComputerPresserSlidesAtCarrierWithinReach),
    ("a slide through the carrier's back is a foul and a free kick", SlideThroughCarriersBackIsFoul),
    ("a foul in the area is a penalty with everyone else behind the ball", FoulInAreaIsPenalty),
    ("the sixth foul of a half is a 10 m kick and the count starts again at half-time", SixthFoulOfHalfIsTenMetreKick),
    ("a foul in the area is a penalty and a yellow card", FoulInAreaIsPenaltyAndBooking),
    ("in a duel Red's goalkeeper waits for the person and is held to the four-second count", DuelGoalkeeperIsHeldToFourSeconds),
    ("in a duel Red's person takes a kickoff facing forward and passes with a tap", DuelPersonTakesKickoff),
    ("a computer taker shoots a penalty and a 10 m kick in time", ComputerTakerShootsSpotKicksInTime),
    ("a computer taker shoots a free kick in range with an open line", ComputerTakerShootsFreeKickInRange),
    ("a computer taker passes a free kick out of range or blocked", ComputerTakerPassesFreeKickOutOfRangeOrBlocked),
    ("a computer's kick-in taker in shooting range does not shoot", ComputerKickInTakerNearGoalDoesNotShoot),
    ("the second half is seen from the other end", SecondHalfIsSeenFromTheOtherEnd),
    ("a coach decides on a look and the team follows after a delay", CoachDecidesOnLookAndTeamFollowsAfterDelay),
    ("the run of play counts shots and balls lost in the own half, and fades", RunOfPlayCountsShotsAndLossesAndFades),
    ("a coach pushes up a team that is outplayed before it concedes", CoachReadsTheRunOfPlay),
    ("the same seed with coaches replays the same match", SameSeedWithCoachesReplaysSameMatch),
    ("computer presser does not slide through a carrier's back", ComputerPresserDoesNotSlideThroughCarriersBack),
    ("releasing the button without the ball does not steal it", ReleasingButtonWithoutBallDoesNotStealIt),
    ("touches give a stick and one button", TouchesGiveStickAndOneButton),
    ("a touch on the pause button opens a menu and gives no stick or action", PauseMenuOwnsItsTouches),
    ("a touch that chooses a new match at full time gives no stick or action", TouchThatChoosesNewMatchGivesNoInput),
    ("the pause menu fits a wide window and a phone", PauseMenuFitsScreens),
    ("a team told to wait at halfway does not follow the carrier past it", HalfCourtTeamWaitsAtHalfway),
    ("a team told to push up marks further from its own goal", PushUpTeamMarksFurtherFromOwnGoal),
    ("a tactic reaches the team-mates of a person's player", TacticReachesTeammatesOfPersonsPlayer),
    ("a team told to follow the score pushes up when behind and waits when ahead late", TeamFollowsScore),
    ("a patient carrier keeps the ball longer before passing", PatientCarrierKeepsBallLonger),
    ("a carrier who takes risks carries further toward goal", RiskyCarrierCarriesTowardGoal),
    ("a carrier who takes risks still shoots when open", RiskyCarrierStillShoots),
    ("habits outside their bounds are refused", HabitsOutsideBoundsAreRefused),
    ("the spell ledger counts how each spell ended", SpellLedgerCountsHowSpellsEnded),
    ("patience leans toward what kept the ball for the player and settles", HabitsLearnFromOwnSpells),
    ("forward risk learns from the ground gained less the balls lost", ForwardRiskLearnsFromGroundGained),
    ("a player who fits his group develops and one who does not fades", PlayerDevelopsByFit),
    ("a nervous carrier passes sooner when a close match is in its second half", NervousCarrierRushesWhenItMatters),
    ("an undisciplined presser slides through the carrier's back", RecklessPresserSlidesThroughBack),
    ("a coach who reads his players puts them where their attributes suit", CoachPlacesPlayersByAttributes),
    ("a coach tries each tactic, then starts with the one that has worked", CoachLearnsTacticFromResults),
    ("a disciplined player who fits takes up his coach's style", DisciplinedPlayerTakesUpCoachStyle),
    ("a training session develops the squad and replays from its seed", TrainingSessionDevelopsSquad),
    ("a career develops after a match and is saved and loaded whole", CareerDevelopsAndIsSavedWhole),
    ("a career is opened from the start screen, shown between matches and left", CareerScreenBetweenMatches),
    ("a career's players keep their names in whatever slot the coach puts them", CareerNamesReachTheMatch),
    ("a file that is not a career is refused on screen and left as it is", CareerScreenRefusesForeignFile),
    ("a short touch passes and a held touch shoots", ShortTouchPassesAndHeldTouchShoots),
    ("goalkeeper guards from inside its own area", GoalkeeperGuardsFromInsideOwnArea),
    ("set goalkeeper is beaten from range but not from distance", SetGoalkeeperIsBeatenFromRangeButNotFromDistance),
    ("kickoff taker stands over the ball and keeps it", KickoffTakerStandsOverTheBallAndKeepsIt),
    ("a match asked to start with a kickoff opens on the centre spot", MatchOpensWithKickoff),
    ("the other team waits outside the centre circle until the kickoff is played", OtherTeamWaitsOutsideCentreCircleAtKickoff),
    ("a tap at the kickoff reaches a team-mate", TapAtKickoffReachesTeamMate),
    ("ball carried over the touchline is out against the carrier", BallCarriedOverTouchlineIsOutAgainstCarrier),
    ("computer corner taker weighs the court, not the space beyond the lines", ComputerCornerTakerCarriesBallIntoCourt),
    ("goalkeeper smothers a ball dribbled straight at it", GoalkeeperSmothersBallDribbledStraightAtIt),
    ("adjacent opponents do not swap the ball every tick", AdjacentOpponentsDoNotSwapBallEveryTick),
    ("a pass goes past an opponent standing beside its line", PassGoesPastOpponentBesideItsLine),
    ("unattended match repeats for a seed and differs between seeds", UnattendedMatchRepeatsForSeedAndDiffersBetweenSeeds),
    ("the start screen picks a difficulty and starts a match", StartScreenPicksDifficultyAndStartsMatch),
    ("a button pressed in a menu never reaches the match", MenuButtonNeverReachesMatch),
    ("the pause menu changes the tactic and leaves the match", PauseMenuChangesTacticAndLeavesMatch),
    ("full time shows the result and waits before a new match", FullTimeShowsResultAndWaits),
    ("a touch on Play starts the match and stays the menu's", TouchOnPlayStartsMatchAndStaysMenus),
    ("an easier opponent is slower and a harder one is better led", DifficultyChangesOpponentOnly),
    ("with two people a pass hands its receiver to the other one", PassHandsReceiverToTheOtherPerson),
    ("a person who already had the receiver keeps the stick", PersonWhoHadTheReceiverKeepsTheStick),
    ("a button held through a relay is not a slide by the receiver", ButtonHeldThroughRelayIsNotASlide),
    ("a button held when control moves by itself waits to be let go, with one person", () => HeldButtonWaitsWhenControlMoves(people: 1)),
    ("a button held when control moves by itself waits to be let go, with two people", () => HeldButtonWaitsWhenControlMoves(people: 2)),
    ("two people never share a player at a restart", TwoPeopleNeverShareAPlayerAtARestart),
    ("the goalkeeper's person gets an outfielder back", GoalkeepersPersonGetsAnOutfielderBack),
    ("half-time takes a person off the goalkeeper", HalfTimeTakesAPersonOffTheGoalkeeper),
    ("losing the ball moves only the worst placed of two people", LosingTheBallMovesOnlyTheWorstPlacedPerson),
    ("a two-person match replays from its control frames", TwoPersonMatchReplaysFromItsControlFrames),
    ("controls worked at random never break a match", RandomControlsNeverBreakAMatch),
    ("the match runner notices a broken rule", MatchRunnerNoticesABrokenRule)
};

// "matches [count] [firstSeed] [equal] [home=half|up] [away=half|up] [home-up=metres] [away-up=metres] [home-behind=up] [home-ahead=half] [home-coach] ..." plays unattended matches instead of the scenarios.

if (args.FirstOrDefault() == "matches" && args.Contains("learn"))
{
    // "matches 50 7 learn" keeps seed 7's squad together for 50 matches in which habits learn, then measures them;
    // "learn traits" also gives every player traits from the seed.
    Environment.ExitCode = MatchRunner.Learn(args.Length > 1 ? int.Parse(args[1]) : 50, args.Length > 2 ? int.Parse(args[2]) : 1, withTraits: args.Contains("traits")) == 0 ? 0 : 1;
}
else if (args.FirstOrDefault() == "matches" && args.Contains("train"))
{
    // "matches 40 1 train" trains seed 1's Home four for 40 sessions, then measures them against the same Away four.
    Environment.ExitCode = MatchRunner.Train(args.Length > 1 ? int.Parse(args[1]) : 40, args.Length > 2 ? int.Parse(args[2]) : 1) == 0 ? 0 : 1;
}
else if (args.FirstOrDefault() == "matches" && args.Contains("coach-learns"))
{
    // "matches 40 1 coach-learns" keeps seed 1's squad together under a coach who picks his tactic from his results.
    Environment.ExitCode = MatchRunner.CoachLearns(args.Length > 1 ? int.Parse(args[1]) : 40, args.Length > 2 ? int.Parse(args[2]) : 1) == 0 ? 0 : 1;
}
else if (args.FirstOrDefault() == "matches" && args.Contains("arrange"))
{
    // "matches 100 1 arrange" plays each seed with Home as rolled and as a coach who reads his players places them.
    Environment.ExitCode = MatchRunner.Arrange(args.Length > 1 ? int.Parse(args[1]) : 100, args.Length > 2 ? int.Parse(args[2]) : 1) == 0 ? 0 : 1;
}
else if (args.FirstOrDefault() == "matches")
{
    var count = args.Length > 1 ? int.Parse(args[1]) : 100;
    var firstSeed = args.Length > 2 ? int.Parse(args[2]) : 1;
    Environment.ExitCode = MatchRunner.Run(
        count,
        firstSeed,
        equalSquads: args.Contains("equal"),
        homeTactic: TacticFor("home"),
        awayTactic: TacticFor("away"),
        homeRule: RuleFor("home"),
        awayRule: RuleFor("away"),
        homeCoach: args.Contains("home-coach"),
        awayCoach: args.Contains("away-coach"),
        awaySpeed: Level("away-speed="),
        awayTechnique: Level("away-technique="),
        // "away-difficulty=easy" plays Away as the opponent of that level.
        awayDifficulty: Difficulty.All.FirstOrDefault(level => args.Contains($"away-difficulty={level.Name}")),
        homeHabits: HabitsFor("home"),
        awayHabits: HabitsFor("away"),
        // "outcomes" prints how each player's spells on the ball ended, grouped by his attributes.
        outcomes: args.Contains("outcomes"),
        homeTraits: TraitsFor("home"),
        awayTraits: TraitsFor("away")) == 0 ? 0 : 1;

    // "away-traits=reckless" gives every Away outfielder those traits (also nervous, neutral).
    PlayerTraits? TraitsFor(string side)
    {
        return PlayerTraits.ByName.FirstOrDefault(preset => args.Contains($"{side}-traits={preset.Key}")).Value;
    }

    // "away-habits=runner" gives every Away outfielder those habits (also passer, neutral).
    PlayerHabits? HabitsFor(string side)
    {
        return PlayerHabits.ByName.FirstOrDefault(preset => args.Contains($"{side}-habits={preset.Key}")).Value;
    }

    // "away-speed=6" gives every Away outfielder that speed; "away-technique=6" that ball control and tackling.
    byte Level(string option)
    {
        return byte.Parse(args.FirstOrDefault(argument => argument.StartsWith(option, StringComparison.Ordinal))?[option.Length..] ?? "0");
    }

    // "home-behind=up" and "home-ahead=half" swap Home's tactic while it is losing, or winning late.
    Func<float, TacticByScore>? RuleFor(string side)
    {
        var behind = args.Contains($"{side}-behind=up") ? TeamTactic.PushUp : null;
        var ahead = args.Contains($"{side}-ahead=half") ? TeamTactic.HalfCourt : null;
        return behind is null && ahead is null ? null : length => new TacticByScore(length, behind, ahead);
    }

    // "home=half" or "home=up" picks a preset; "home-up=12" sets how far up Home's markers stand, for measuring.
    // Null when neither is given, so a difficulty level's own tactic is not replaced.
    TeamTactic? TacticFor(string side)
    {
        var tactic = args.Contains($"{side}=half") ? TeamTactic.HalfCourt
            : args.Contains($"{side}=up") ? TeamTactic.PushUp
            : null;
        var up = args.FirstOrDefault(argument => argument.StartsWith($"{side}-up=", StringComparison.Ordinal));
        return up is null ? tactic : (tactic ?? TeamTactic.HighPress) with { MarkersUpMetres = float.Parse(up[(side.Length + 4)..]) };
    }
    return;
}

// Optional first argument: run only scenarios whose name contains it.
var filter = args.FirstOrDefault();
var selected = tests
    .Where(test => filter is null || test.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
    .ToArray();
if (selected.Length == 0)
{
    // A filter that matches nothing must not look like a green run.
    Console.WriteLine($"FAIL no scenario name contains '{filter}'");
    Environment.ExitCode = 1;
}

var failed = 0;
foreach (var (name, test) in selected)
{
    try
    {
        test();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL {name}");
        Console.WriteLine(ex.Message);
    }
}

if (failed > 0)
{
    Environment.ExitCode = 1;
}

static void DefaultMatchStartsWithPossession()
{
    var engine = MatchEngine.CreateDefault();

    Assert(engine.State.ActivePlayer.HasPossession, "Active player should start with possession.");
    Assert(engine.State.Ball.PossessorId == engine.State.ActivePlayerId, "Ball possessor should be the active player.");
}

static void DefaultMatchIsFiveASideWithFutsalRoles()
{
    var engine = MatchEngine.CreateDefault();
    var expectedRoles = new HashSet<FutsalOutfieldRole>
    {
        FutsalOutfieldRole.Fixo,
        FutsalOutfieldRole.LeftAla,
        FutsalOutfieldRole.RightAla,
        FutsalOutfieldRole.Pivo
    };

    foreach (var team in Enum.GetValues<TeamSide>())
    {
        var teamPlayers = engine.State.Players.Where(player => player.Team == team).ToArray();
        var outfieldRoles = teamPlayers
            .Where(player => player.Role == PlayerRole.Outfield)
            .Select(player => player.FutsalRole)
            .ToHashSet();

        Assert(teamPlayers.Length == 5, $"{team} should start with five players on the court.");
        Assert(outfieldRoles.SetEquals(expectedRoles), $"{team} should assign fixo, both alas, and pivo exactly once.");
        Assert(
            teamPlayers.Single(player => player.Role == PlayerRole.Goalkeeper).FutsalRole == FutsalOutfieldRole.None,
            $"{team} goalkeeper should not occupy an outfield role.");
    }
}

static void DefaultCourtUsesFutsalDimensions()
{
    var field = FieldDimensions.Default;

    Assert(Near(field.Length, 40f), "The default futsal court should be 40m long.");
    Assert(Near(field.Width, 20f), "The default futsal court should be 20m wide.");
    Assert(Near(field.GoalWidth, 3f), "Futsal goals should be 3m wide.");
    Assert(Near(field.CenterCircleRadius, 3f), "The futsal centre circle should have a 3m radius.");
    Assert(Near(field.PenaltyAreaRadius, 6f), "The futsal penalty area should use 6m arcs.");
}

static void DefaultTuningUsesReadableFutsalTempo()
{
    var tuning = PhysicsTuning.Default;
    var fullCourtRunSeconds = FieldDimensions.Default.Length
        / (tuning.PlayerMaxSpeedPerTick * tuning.TickRate);

    Assert(
        Near(tuning.PlayerMaxSpeedPerTick, 11f / 60f),
        "Default outfield pace should use the slower readable futsal baseline.");
    Assert(
        tuning.SlideSpeedPerTick / tuning.PlayerMaxSpeedPerTick is > 1.5f and < 1.7f,
        "A slide should outrun a carrier by the margin it was tuned with, whatever the pace.");
    Assert(
        Near(tuning.PassSpeedPerTick, 20f / 60f),
        "Default ground passes should remain quicker than players without flashing through combinations.");
    Assert(
        fullCourtRunSeconds >= 2.8f,
        "Even an unopposed maximum-speed court traversal should take long enough to read.");
}

static void LegacyTuningProfileFallsBackToCurrentDefaults()
{
    var path = Path.Combine(Path.GetTempPath(), $"swof-legacy-tuning-{Guid.NewGuid():N}.json");
    try
    {
        File.WriteAllText(
            path,
            """
            {
              "PlayerMaxSpeedPerTick": 0.3,
              "PassSpeedPerTick": 0.4,
              "SlideTravelTicks": 26,
              "TackleDistance": 2.2,
              "SlideRecoveryTicks": 60
            }
            """);

        var loaded = PhysicsTuningStore.LoadOrDefault(path);

        Assert(
            loaded.ProfileVersion == PhysicsTuning.CurrentProfileVersion,
            "An unversioned profile should be replaced by the current tuning contract.");
        Assert(
            Near(loaded.PlayerMaxSpeedPerTick, PhysicsTuning.Default.PlayerMaxSpeedPerTick),
            "Legacy player speed must not silently override the new readable default.");
        Assert(
            loaded.SlideTravelTicks == PhysicsTuning.Default.SlideTravelTicks
                && loaded.SlideRecoveryTicks == PhysicsTuning.Default.SlideRecoveryTicks,
            "Legacy tackle timings must not restore the obsolete long slide.");
    }
    finally
    {
        File.Delete(path);
    }
}

static void FutsalPenaltyAreaUsesCurvedBoundaries()
{
    var field = FieldDimensions.Default;

    Assert(
        field.ContainsInPenaltyArea(TeamSide.Home, new Vector2(field.Left + 5.9f, 0f)),
        "The central portion should extend almost 6m from the goal line.");
    Assert(
        field.ContainsInPenaltyArea(TeamSide.Home, new Vector2(field.Left + 3f, field.GoalBottom + 5f)),
        "A point inside the lower 6m post-centred arc should be in the area.");
    Assert(
        !field.ContainsInPenaltyArea(TeamSide.Home, new Vector2(field.Left + 5.9f, field.GoalBottom + 5f)),
        "The former rectangular corner must be excluded by the futsal arc.");
    Assert(
        field.ContainsInPenaltyArea(TeamSide.Away, new Vector2(field.Right - 3f, field.GoalTop - 5f)),
        "The away penalty area should mirror the home arc.");
}

static void DefaultMatchHasOneGoalkeeperPerTeam()
{
    var engine = MatchEngine.CreateDefault();

    foreach (var team in Enum.GetValues<TeamSide>())
    {
        var goalkeepers = engine.State.Players.Count(player =>
            player.Team == team && player.Role == PlayerRole.Goalkeeper);
        Assert(goalkeepers == 1, $"{team} should have exactly one goalkeeper.");
    }
}

static void OfficialsStayOutsidePlayerPossessionState()
{
    var player = new PlayerState(1, "Player", TeamSide.Home, Vector2.Zero);
    var official = new OfficialState(100, "Referee", MatchOfficialRole.Referee, new Vector2(2f, 3f));
    var state = new MatchState(
        FieldDimensions.Default,
        new[] { player },
        new BallState(),
        activePlayerId: player.Id,
        officials: new[] { official });
    var snapshot = MatchSnapshot.FromState(state);

    Assert(state.Players.Count == 1, "Officials must not be stored in the selectable player collection.");
    Assert(state.Officials.Count == 1, "Official state should have its own collection.");
    Assert(snapshot.Officials.Single().Role == MatchOfficialRole.Referee, "Official role should reach render snapshots.");
}

static void GoalkeeperCannotBeNormalPassTarget()
{
    var engine = MatchEngine.CreateDefault();
    var passer = engine.State.ActivePlayer;
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    var outfieldTarget = engine.State.Players.Single(player => player.Id == 2);
    goalkeeper.Position = passer.Position + new Vector2(4f, 0f);
    outfieldTarget.Position = passer.Position + new Vector2(14f, 0f);
    MoveOtherHomeOutfieldersBehindPasser(engine, outfieldTarget.Id);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.ActivePlayerId == outfieldTarget.Id, "A normal pass should select an outfield receiver, not the closer keeper.");
}

static void OffBallGoalkeeperIgnoresDirectMovementInput()
{
    var engine = MatchEngine.CreateDefault();
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    ClearPossession(engine);
    engine.State.ActivePlayerId = goalkeeper.Id;
    engine.State.Ball.Position = new Vector2(engine.State.Field.Right - 1f, 0f);
    goalkeeper.Position = new Vector2(
        engine.State.Field.Left + engine.Tuning.GoalkeeperGoalLineOffset,
        0f);
    var positionBefore = goalkeeper.Position;

    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));

    // The goalkeeper still repositions on its own (here straight out, the ball being on the centre line),
    // so only the sideways stick direction is checked.
    Assert(
        MathF.Abs(goalkeeper.Position.Y - positionBefore.Y) < 0.0001f,
        "Directional input must not move an off-ball goalkeeper.");
    Assert(goalkeeper.Facing != Azimuth.South, "Off-ball input must not aim the goalkeeper either.");
}

static void GoalkeeperAiRemainsInsideKeeperZone()
{
    var engine = MatchEngine.CreateDefault();
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    ClearPossession(engine);
    engine.State.Ball.Position = new Vector2(engine.State.Field.Left + 4f, engine.State.Field.Bottom - 1f);

    StepMany(engine, PlayerInput.Empty, 180);

    Assert(
        goalkeeper.Position.X <= engine.State.Field.Left + engine.Tuning.GoalkeeperMaxAdvanceDistance + 0.0001f,
        "Keeper AI must not advance beyond its keeper zone.");
    Assert(
        goalkeeper.Position.Y <= engine.State.Field.GoalBottom + engine.Tuning.GoalkeeperLateralPadding + 0.0001f,
        "Keeper AI must not chase laterally beyond its keeper zone.");
}

static void GoalkeeperKeepsOffItsLine()
{
    var engine = MatchEngine.CreateDefault();
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    ClearPossession(engine);
    engine.State.Ball.Position = Vector2.Zero;
    goalkeeper.Position = new Vector2(engine.State.Field.Left + goalkeeper.Radius, 0f);

    StepMany(engine, PlayerInput.Empty, 1);

    Assert(
        goalkeeper.Position.X > engine.State.Field.Left + goalkeeper.Radius + 0.25f,
        "A goalkeeper should be kept off its own line by more than its body.");
}

static void GoalkeeperCatchesSweptLowShot()
{
    var engine = MatchEngine.CreateDefault();
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    ClearPossession(engine);
    engine.State.Ball.Position = goalkeeper.Position + new Vector2(6f, 0f);
    engine.State.Ball.Velocity = new Vector2(-6f, 0f);
    engine.State.Ball.Height = 0.7f;

    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.Ball.PossessorId == goalkeeper.Id, "A fast low shot crossing the keeper should be caught.");
    Assert(engine.State.Ball.ControlKind == BallControlKind.GoalkeeperHands, "A save should create held-ball possession.");
    Assert(engine.State.ActivePlayerId == goalkeeper.Id, "The user's keeper should become active only for distribution.");
}

static void GoalkeeperDoesNotCatchHighBall()
{
    var engine = MatchEngine.CreateDefault();
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    ClearPossession(engine);
    engine.State.Ball.Position = goalkeeper.Position + new Vector2(6f, 0f);
    engine.State.Ball.Velocity = new Vector2(-6f, 0f);
    engine.State.Ball.Height = engine.Tuning.GoalkeeperCatchMaxHeight + 1f;

    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.Ball.PossessorId is null, "A ball above the keeper's reach must remain loose.");
    Assert(engine.State.Ball.ControlKind == BallControlKind.None, "An unreachable ball must not become held possession.");
}

static void UserAimsButCannotMoveGoalkeeperDuringDistribution()
{
    var engine = MatchEngine.CreateDefault();
    var goalkeeper = CatchBallWithHomeGoalkeeper(engine);
    var positionBefore = goalkeeper.Position;

    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: true));
    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));

    Assert(
        Vector2.Distance(goalkeeper.Position, positionBefore) < 0.0001f,
        "A keeper holding the ball should aim without walking under direct control.");
    Assert(engine.State.Ball.PossessorId is null, "A quick action tap should distribute the held ball.");
    Assert(engine.State.Ball.Velocity.Y > 0f, "Distribution should follow the direction selected while holding the ball.");
    Assert(engine.State.ActivePlayer.Role == PlayerRole.Outfield, "Control should return to an outfield player after distribution.");
}

static void GoalkeeperDoesNotAimBehindHim()
{
    foreach (var stick in new[] { new Vector2(-1f, 0f), new Vector2(-1f, 1f), new Vector2(-1f, -1f) })
    {
        var engine = MatchEngine.CreateDefault();
        var goalkeeper = CatchBallWithHomeGoalkeeper(engine);
        engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));
        Assert(goalkeeper.Facing == Azimuth.South, "Test setup: square of him is a throw he may aim.");

        // The stick goes behind him, and the button is held past a tap.
        for (var tick = 0; tick < engine.Tuning.TapPassMaxTicks + 10 && goalkeeper.HasPossession; tick++)
        {
            Assert(goalkeeper.Facing == Azimuth.South, $"Aimed at {stick}, he should keep his last aim, got {goalkeeper.Facing}.");
            engine.StepTick(new PlayerInput(stick, ActionDown: true));
        }

        Assert(!goalkeeper.HasPossession, "Test setup: he should have thrown the ball.");
        Assert(engine.State.Ball.Velocity.X > -0.001f, $"Aimed at {stick}, he threw at his own goal line: {engine.State.Ball.Velocity}.");
    }
}

static void GoalkeeperCollectingBehindHimTurnsForward()
{
    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        var engine = MatchEngine.CreateDefault();
        var goalkeeper = engine.State.Players.Single(player => player.Team == team && player.IsGoalkeeper);
        var forward = team == TeamSide.Home ? 1f : -1f;
        ClearPossession(engine);
        engine.State.Ball.Position = goalkeeper.Position - new Vector2(0.5f * forward, 0f);
        engine.State.Ball.Height = 0f;

        engine.StepTick(PlayerControlFrame.Empty);

        Assert(goalkeeper.HasPossession, "Test setup: he should have collected the ball.");
        Assert(
            goalkeeper.Facing == (team == TeamSide.Home ? Azimuth.East : Azimuth.West),
            $"{team}'s goalkeeper should turn up the court with the ball, got {goalkeeper.Facing}.");
    }
}

static void GoalkeeperDoesNotThrowToMateInOwnGoalmouth()
{
    // Only one team-mate is in range: between the goalkeeper and the net, or behind him but wide of it.
    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        foreach (var wide in new[] { false, true })
        {
            var engine = MatchEngine.CreateDefault();
            var state = engine.State;
            var goalkeeper = state.Players.Single(player => player.Team == team && player.IsGoalkeeper);
            var forward = team == TeamSide.Home ? 1f : -1f;
            ClearPossession(engine);
            goalkeeper.Position = new Vector2(-forward * 17.5f, 0f);
            state.Ball.Position = goalkeeper.Position + new Vector2(0.5f * forward, 0f);
            state.Ball.Height = 0f;
            engine.StepTick(PlayerControlFrame.Empty);
            Assert(goalkeeper.HasPossession, "Test setup: he should have the ball.");
            var mate = state.Players.First(player => player.Team == team && !player.IsGoalkeeper);
            foreach (var other in state.Players.Where(player => !player.IsGoalkeeper))
            {
                other.Position = new Vector2(forward * 17.5f, other.Id - 5f);
            }

            mate.Position = goalkeeper.Position + new Vector2(-forward * 1.5f, wide ? 6f : 0.5f);
            for (var tick = 0; tick < engine.Tuning.GoalkeeperAiDistributionDelayTicks + 1 && goalkeeper.HasPossession; tick++)
            {
                engine.StepTick(team == TeamSide.Home ? new PlayerInput(Vector2.Zero, ActionDown: tick == 0) : PlayerInput.Empty);
            }

            Assert(!goalkeeper.HasPossession, "Test setup: he should have released the ball.");
            Assert(
                state.Ball.Velocity.X * forward > 0f != wide,
                $"{team}, team-mate wide of the goal: {wide}. He threw {state.Ball.Velocity}.");
        }
    }
}

static void ComputerGoalkeeperSelectsDefenderAndDistributes()
{
    var engine = MatchEngine.CreateDefault();
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Away && player.Role == PlayerRole.Goalkeeper);
    ClearPossession(engine);
    engine.State.Ball.Position = goalkeeper.Position + new Vector2(-6f, 0f);
    engine.State.Ball.Velocity = new Vector2(6f, 0f);
    engine.State.Ball.Height = 0.5f;
    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.Ball.PossessorId == goalkeeper.Id, "The computer keeper should catch an eligible shot.");
    Assert(
        engine.State.ActivePlayer.Team == TeamSide.Home
            && engine.State.ActivePlayer.Role == PlayerRole.Outfield,
        "An opponent save should select an eligible user-team defender.");
    var selectedDefenderId = engine.State.ActivePlayerId;

    StepMany(engine, PlayerInput.Empty, engine.Tuning.GoalkeeperAiDistributionDelayTicks);

    Assert(engine.State.Ball.PossessorId is null, "The computer keeper should distribute after its deterministic delay.");
    Assert(
        engine.State.ActivePlayerId == selectedDefenderId,
        "Computer distribution should retain the selected user-team defender while the ball travels.");
}

static void PressedCarrierCanPassAwayFromPresserButNotThroughIt()
{
    Assert(PassTarget(teammateOffset: new Vector2(0f, 8f)) == 3, "A teammate square of a pressed carrier should be a pass.");
    Assert(PassTarget(teammateOffset: new Vector2(8f, 0f)) != 3, "A teammate behind the presser should not be the pass.");

    // The presser shadows the carrier from 1.9 m, straight ahead of it.
    static int? PassTarget(Vector2 teammateOffset)
    {
        var engine = MatchEngine.CreateDefault();
        var state = engine.State;
        var carrier = state.Players.Single(player => player.Id == 2);
        carrier.Position = new Vector2(0f, -4f);
        foreach (var other in state.Players.Where(player => player.Id != carrier.Id))
        {
            other.Position = new Vector2(other.Team == TeamSide.Home ? -17f : 17f, other.Id - 5f);
        }

        state.Players.Single(player => player.Id == 10).Position = carrier.Position + new Vector2(1.9f, 0f);
        state.Players.Single(player => player.Id == 3).Position = carrier.Position + teammateOffset;
        GivePossession(engine, carrier);
        Assert(
            new SafePossessionPattern().TryRecognize(
                new PlayerDecisionContext(MatchSnapshot.FromState(state), carrier.Id),
                out var opportunity),
            "The carrier should be weighing where to go.");
        return opportunity.PassTargetId;
    }
}

static void PressedCarrierInOwnHalfDoesNotCarryTowardOwnGoal()
{
    Assert(CarryX(carrierX: -6f) >= 0f, "In its own half a pressed carrier should go sideways or forward.");
    Assert(CarryX(carrierX: 6f) < 0f, "In the opposing half a pressed carrier may still turn back.");

    // Home attacks toward positive X; one presser stands straight ahead of the carrier.
    static float CarryX(float carrierX)
    {
        var engine = MatchEngine.CreateDefault();
        var state = engine.State;
        var carrier = state.Players.Single(player => player.Id == 2);
        carrier.Position = new Vector2(carrierX, 0f);
        // Side on, so that forward and back are both a quarter turn away.
        carrier.Facing = Azimuth.South;
        foreach (var other in state.Players.Where(player => player.Id != carrier.Id))
        {
            other.Position = new Vector2(other.Team == TeamSide.Home ? -17f : 17f, other.Id - 5f);
        }

        state.Players.Single(player => player.Id == 10).Position = carrier.Position + new Vector2(2.5f, 0f);
        GivePossession(engine, carrier);
        Assert(
            new SafePossessionPattern().TryRecognize(
                new PlayerDecisionContext(MatchSnapshot.FromState(state), carrier.Id),
                out var opportunity),
            "The carrier should be weighing where to go.");
        return opportunity.CarryDirection.X;
    }
}

static void WidePlayersOfferAheadOfBall()
{
    // The fixo has the ball in its own half and nobody is near. Level with it, the alas gave it
    // only square and backward passes: over 100 matches passes took the ball back as far as carries took it up.
    var engine = MatchEngine.CreateDefault(userControlledTeam: null);
    var state = engine.State;
    var home = state.Players.Where(player => player.Team == TeamSide.Home && !player.IsGoalkeeper).ToArray();
    var fixo = home.Single(player => player.FutsalRole == FutsalOutfieldRole.Fixo);
    foreach (var other in state.Players.Where(player => !player.IsGoalkeeper))
    {
        other.Position = new Vector2(other.Team == TeamSide.Home ? -12f : 17f, other.Id - 5f);
    }

    fixo.Position = new Vector2(-8f, 0f);
    GivePossession(engine, fixo);
    var snapshot = MatchSnapshot.FromState(state);
    foreach (var ala in home.Where(player => player.FutsalRole is FutsalOutfieldRole.LeftAla or FutsalOutfieldRole.RightAla))
    {
        Assert(
            new OpenPassingOptionPattern().TryRecognize(new PlayerDecisionContext(snapshot, ala.Id), out var offer),
            "An ala should look for somewhere to offer a pass.");
        Assert(
            offer.Target.X - fixo.Position.X >= 2f,
            $"An ala should offer ahead of the ball, not level with it (offered {offer.Target.X - fixo.Position.X:0.0} m ahead).");
    }
}

static void CarrierDoesNotPassWithinOpponentsReach()
{
    Assert(PassTarget(opponentOffLane: 2.2f) != 3, "An opponent 2.2 m off the lane, two metres from the passer, reaches the pass.");
    Assert(PassTarget(opponentOffLane: 3.4f) == 3, "With the opponent 3.4 m off the lane the pass is on; if not, the scenario proves nothing.");

    static int? PassTarget(float opponentOffLane)
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: null);
        var state = engine.State;
        var carrier = state.Players.Single(player => player.Id == 2);
        var teammate = state.Players.Single(player => player.Id == 3);
        foreach (var other in state.Players.Where(player => !player.IsGoalkeeper))
        {
            other.Position = new Vector2(other.Team == TeamSide.Home ? -17f : 17f, other.Id - 5f);
        }

        carrier.Position = new Vector2(-6f, 0f);
        teammate.Position = carrier.Position + new Vector2(8f, 0f);
        state.Players.Single(player => player.Id == 10).Position = carrier.Position + new Vector2(2f, opponentOffLane);
        GivePossession(engine, carrier);
        Assert(
            new SafePossessionPattern().TryRecognize(
                new PlayerDecisionContext(MatchSnapshot.FromState(state), carrier.Id),
                out var opportunity),
            "The carrier should be weighing where to go.");
        return opportunity.PassTargetId;
    }
}

static void PressedCarrierInOwnThirdPassesAtOnce()
{
    Assert(
        TicksUntilPass(carrierX: -10f) == RetainPossessionInstruction.OwnThirdPassDelayTicks,
        "Pressed in its own third, a carrier with a safe pass should play it after a sixth of a second.");
    Assert(
        TicksUntilPass(carrierX: 0f) == RetainPossessionInstruction.MinimumPassDelayTicks,
        "Pressed further up the court, a carrier still holds the ball for half a second first.");

    // Home attacks toward positive X. A presser stands beside the carrier; a teammate is free ahead.
    static int TicksUntilPass(float carrierX)
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: null);
        var state = engine.State;
        var carrier = state.Players.Single(player => player.Id == 2);
        foreach (var other in state.Players.Where(player => !player.IsGoalkeeper))
        {
            other.Position = new Vector2(other.Team == TeamSide.Home ? -17f : 17f, other.Id - 5f);
        }

        carrier.Position = new Vector2(carrierX, 0f);
        state.Players.Single(player => player.Id == 3).Position = carrier.Position + new Vector2(8f, 0f);
        state.Players.Single(player => player.Id == 10).Position = carrier.Position + new Vector2(0f, 3f);
        GivePossession(engine, carrier);
        var context = new PlayerDecisionContext(MatchSnapshot.FromState(state), carrier.Id);
        var instruction = new RetainPossessionInstruction(new SafePossessionPattern());
        for (var tick = 1; tick <= 60; tick++)
        {
            if (instruction.Evaluate(context)?.Input.ActionDown == true)
            {
                return tick;
            }
        }

        return int.MaxValue;
    }
}

static void ComputerCarrierTurnsAQuarterAtATime()
{
    // Away's left ala has just run back toward its own goal to collect the ball, with the whole
    // court behind it. Turning right round at speed swings the ball round the body, and over
    // 100 matches that cost computer carriers the ball 198 times a match.
    var engine = MatchEngine.CreateDefault(userControlledTeam: null);
    var state = engine.State;
    var carrier = state.Players.Single(player => player.Id == 5);
    foreach (var other in state.Players.Where(player => player.Id != carrier.Id && !player.IsGoalkeeper))
    {
        other.Position = new Vector2(other.Team == TeamSide.Home ? -17f : 17f, other.Id - 5f);
    }

    carrier.Position = new Vector2(3f, 5f);
    carrier.Facing = Azimuth.East;
    GivePossession(engine, carrier);
    Assert(
        new SafePossessionPattern().TryRecognize(
            new PlayerDecisionContext(MatchSnapshot.FromState(state), carrier.Id),
            out var opportunity),
        "The carrier should be weighing where to go.");
    Assert(
        Vector2.Dot(opportunity.CarryDirection, carrier.Facing.ToUnitVector()) >= -0.01f,
        $"The carrier should not turn right round in one go, but chose {opportunity.CarryDirection}.");
}

static void MatchWithNoUserTeamTreatsBothGoalkeepersAlike()
{
    // Home's keeper would otherwise wait four seconds for a person who is not there.
    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: null);
        var goalkeeper = engine.State.Players.Single(player =>
            player.Team == team && player.Role == PlayerRole.Goalkeeper);
        var towardGoal = team == TeamSide.Home ? -1f : 1f;
        ClearPossession(engine);
        engine.State.Ball.Position = goalkeeper.Position - new Vector2(6f * towardGoal, 0f);
        engine.State.Ball.Velocity = new Vector2(6f * towardGoal, 0f);
        engine.State.Ball.Height = 0.5f;
        engine.StepTick(PlayerControlFrame.Empty);
        Assert(engine.State.Ball.PossessorId == goalkeeper.Id, $"The {team} keeper should catch the shot.");

        for (var tick = 0; tick < engine.Tuning.GoalkeeperAiDistributionDelayTicks; tick++)
        {
            engine.StepTick(PlayerControlFrame.Empty);
        }

        Assert(engine.State.Ball.PossessorId is null, $"The {team} keeper should distribute after the computer delay.");
        Assert(engine.State.ActivePlayerId == 0, "Nobody should be the active player.");
    }
}

static void GoalkeeperHoldingFourSecondsGivesIndirectFreeKick()
{
    var engine = MatchEngine.CreateDefault();
    var state = engine.State;
    var goalkeeper = CatchBallWithHomeGoalkeeper(engine);
    StepMany(engine, PlayerInput.Empty, engine.Tuning.GoalkeeperUserDistributionTimeoutTicks - 1);
    Assert(goalkeeper.HasPossession && !state.IsBallOutOfPlay, "A person's goalkeeper may hold the ball for four seconds.");

    engine.StepTick(PlayerInput.Empty);
    var taker = state.Players.Single(player => player.HasPossession);
    Assert(
        state.LastEvent is { Type: MatchEventType.FourSeconds, Restart: RestartKind.IndirectFreeKick, Team: TeamSide.Away },
        $"Holding it longer should give Away an indirect free kick, got {state.LastEvent}.");
    Assert(taker.Team == TeamSide.Away && !taker.IsGoalkeeper, "An Away outfielder should take it.");
    var spot = state.LastEvent.Position;
    Assert(
        state.Field.ContainsInPenaltyArea(TeamSide.Home, spot - new Vector2(0.01f, 0f))
            && !state.Field.ContainsInPenaltyArea(TeamSide.Home, spot + new Vector2(0.01f, 0f)),
        $"It is taken from the line of the penalty area, not {spot}.");

    // The taker dawdles too: the kick changes sides but stays indirect.
    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + engine.Tuning.RestartProtectionTicks);
    Assert(
        state.LastEvent is { Type: MatchEventType.FourSeconds, Restart: RestartKind.IndirectFreeKick, Team: TeamSide.Home },
        $"An indirect free kick not taken in time should become the other team's, got {state.LastEvent}.");
}

static void ComputerGoalkeeperReleasesInsideTheCount()
{
    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: null);
        var goalkeeper = CatchOwnTeamsBall(engine, team);
        var held = 0;
        for (; goalkeeper.HasPossession && held <= engine.Tuning.GoalkeeperUserDistributionTimeoutTicks; held++)
        {
            engine.StepTick(PlayerControlFrame.Empty);
        }

        Assert(
            held < engine.Tuning.GoalkeeperUserDistributionTimeoutTicks && !engine.State.IsBallOutOfPlay,
            $"The {team} computer goalkeeper should release the ball inside four seconds, held {held} ticks.");
    }
}

static void GoalkeeperMayNotPlayBallAgainBeforeOpponentTouches()
{
    var acrossGoal = (From: new Vector2(0f, 3f), Velocity: new Vector2(0f, -6f));
    var atGoal = (From: new Vector2(6f, 0f), Velocity: new Vector2(-6f, 0f));
    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        // A ball past him is left to his team-mates.
        var (engine, goalkeeper) = ReleasedThenPlayedBack(team, acrossGoal.From, acrossGoal.Velocity, touchedBy: team);
        Assert(
            !goalkeeper.HasPossession && !engine.State.IsBallOutOfPlay,
            $"The {team} goalkeeper should leave a team-mate's ball he may not play.");

        // One on its way into his own goal he stops, and pays for it, also when a single tick takes it over the line.
        var other = team == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
        foreach (var speed in new[] { 1f, 3f })
        {
            (engine, goalkeeper) = ReleasedThenPlayedBack(team, atGoal.From, atGoal.Velocity * speed, touchedBy: team);
            var stopped = engine.State.LastEvent;
            Assert(
                stopped is { Type: MatchEventType.GoalkeeperBackPass, Restart: RestartKind.IndirectFreeKick } && stopped.Team == other,
                $"The {team} goalkeeper stopping a back-pass at {speed}x should give {other} an indirect free kick, got {stopped}.");
            Assert(engine.State.HomeScore == 0 && engine.State.AwayScore == 0, "The back-pass should not be a goal.");
        }

        // Once an opponent has touched the ball he may catch either.
        foreach (var (from, velocity) in new[] { acrossGoal, atGoal })
        {
            (engine, goalkeeper) = ReleasedThenPlayedBack(team, from, velocity, touchedBy: other);
            Assert(
                goalkeeper.HasPossession && !engine.State.IsBallOutOfPlay,
                $"The {team} goalkeeper may catch the ball after {other} touched it.");
        }
    }

    // The goalkeeper throws the ball out, and it comes back to him last touched by the given team.
    static (MatchEngine Engine, PlayerState Goalkeeper) ReleasedThenPlayedBack(
        TeamSide team, Vector2 from, Vector2 velocity, TeamSide touchedBy)
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: null);
        var state = engine.State;
        var goalkeeper = CatchOwnTeamsBall(engine, team);
        for (var tick = 0; tick < 100 && goalkeeper.HasPossession; tick++)
        {
            engine.StepTick(PlayerControlFrame.Empty);
        }

        foreach (var outfielder in state.Players.Where(player => !player.IsGoalkeeper))
        {
            outfielder.Position = new Vector2(0f, outfielder.Id - 5f);
        }

        // Keep the ball away from everyone until he may physically touch it again.
        for (var tick = 0; tick < 30; tick++)
        {
            ClearPossession(engine);
            state.Ball.Position = new Vector2(0f, -8f);
            engine.StepTick(PlayerControlFrame.Empty);
        }

        ClearPossession(engine);
        state.LastTouchTeam = touchedBy;
        // In the middle of his goal, so that a ball straight at him is also straight at the goal.
        goalkeeper.Position = goalkeeper.Position with { Y = 0f };
        var side = team == TeamSide.Home ? 1f : -1f;
        state.Ball.Position = goalkeeper.Position + from * side;
        state.Ball.Velocity = velocity * side;
        state.Ball.Height = 0f;
        engine.StepTick(PlayerControlFrame.Empty);
        return (engine, goalkeeper);
    }
}

static void IndirectFreeKickStraightIntoGoalDoesNotCount()
{
    foreach (var touched in new[] { false, true })
    {
        var engine = MatchEngine.CreateDefault();
        var state = engine.State;
        CatchBallWithHomeGoalkeeper(engine);
        var taker = GiveAwayIndirectFreeKick(engine);
        // Nobody in the way: this is about the rule, not the save.
        foreach (var other in state.Players.Where(player => player.Id != taker.Id))
        {
            other.Position = new Vector2(10f, other.Id - 5f);
        }

        StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
        for (var tick = 0; tick < 60 && taker.HasPossession; tick++)
        {
            engine.StepTick(new PlayerControlFrame(new Dictionary<int, PlayerInput>
            {
                [taker.Id] = new(new Vector2(-1f, 0f), ActionDown: true),
            }));
        }

        Assert(!taker.HasPossession, "The taker should have shot.");
        if (touched)
        {
            // A team-mate takes the ball, and it goes in off him.
            var mate = state.Players.First(player => player.Team == TeamSide.Away && !player.IsGoalkeeper && player.Id != taker.Id);
            var velocity = state.Ball.Velocity;
            GivePossession(engine, mate);
            engine.StepTick(PlayerInput.Empty);
            ClearPossession(engine);
            state.Ball.Position = new Vector2(state.Field.Left + 1f, 0f);
            state.Ball.Velocity = velocity;
        }

        for (var tick = 0; tick < 120 && !state.IsBallOutOfPlay; tick++)
        {
            foreach (var goalkeeper in state.Players.Where(player => player.IsGoalkeeper))
            {
                goalkeeper.Position = new Vector2(10f, 8f);
            }

            engine.StepTick(PlayerInput.Empty);
        }

        var expected = touched ? MatchEventType.GoalScored : MatchEventType.GoalLineOut;
        Assert(
            state.LastEvent.Type == expected && state.AwayScore == (touched ? 1 : 0),
            $"Touched by a team-mate first: {touched}. Expected {expected}, got {state.LastEvent}.");
        Assert(touched || state.LastEvent.Restart == RestartKind.GoalClearance, "Straight in is the defending team's clearance.");
    }
}

static void KickInStraightIntoGoalDoesNotCount()
{
    // Into each goal, untouched or off a team-mate, an opponent or the goalkeeper in that goal.
    foreach (var intoOwnGoal in new[] { false, true })
    {
        foreach (var touchedBy in new int?[] { null, 3, 5, intoOwnGoal ? 7 : 8 })
        {
            var field = FieldDimensions.Default;
            var goalX = intoOwnGoal ? field.Left : field.Right;
            var side = MathF.Sign(goalX);
            // From here a diagonal kick goes through the middle of the goal.
            var engine = PutBallOut(TeamSide.Away, new Vector2(goalX + side * field.Top, field.Top - 1f));
            var state = engine.State;
            var taker = state.Players.Single(player => player.HasPossession);
            Assert(
                state.LastEvent is { Restart: RestartKind.KickIn, Team: TeamSide.Home } && taker.Id is not 3,
                $"Test setup: expected a Home kick-in taken by anyone but 3, got {state.LastEvent} and {taker.Id}.");
            StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
            for (var tick = 0; tick < 60 && taker.HasPossession; tick++)
            {
                KeepOthersAway();
                engine.StepTick(new PlayerControlFrame(new Dictionary<int, PlayerInput>
                {
                    [taker.Id] = new(new Vector2(side, 1f), ActionDown: true),
                }));
            }

            Assert(!taker.HasPossession, "Test setup: the taker should have shot.");
            if (touchedBy is int id)
            {
                var velocity = state.Ball.Velocity;
                GivePossession(engine, state.Players.Single(player => player.Id == id));
                engine.StepTick(PlayerControlFrame.Empty);
                ClearPossession(engine);
                state.Ball.Position = new Vector2(goalX - side, 0f);
                state.Ball.Velocity = velocity;
            }

            for (var tick = 0; tick < 240 && !state.IsBallOutOfPlay; tick++)
            {
                KeepOthersAway();
                engine.StepTick(PlayerControlFrame.Empty);
            }

            var what = $"Into his own goal: {intoOwnGoal}, touched by: {touchedBy?.ToString() ?? "nobody"}";
            if (touchedBy is null)
            {
                Assert(state is { HomeScore: 0, AwayScore: 0 }, $"{what}. It should not count, got {state.LastEvent}.");
                var (restart, team) = intoOwnGoal ? (RestartKind.Corner, TeamSide.Away) : (RestartKind.GoalClearance, TeamSide.Away);
                Assert(state.LastEvent.Restart == restart && state.LastEvent.Team == team, $"{what}. Expected a {restart}, got {state.LastEvent}.");
            }
            else
            {
                Assert(
                    (state.HomeScore, state.AwayScore) == (intoOwnGoal ? (0, 1) : (1, 0)),
                    $"{what}. It should count, got {state.LastEvent}.");
            }

            // Nobody in the way: this is about the rule, not the save.
            void KeepOthersAway()
            {
                foreach (var other in state.Players.Where(player => player.Id != taker.Id))
                {
                    other.Position = new Vector2(-side * 10f, other.Id - 5f);
                }
            }
        }
    }
}

static void ComputerTakerPassesIndirectFreeKick()
{
    // In front of the goal with an open line, where a direct free kick would be shot.
    var engine = MatchEngine.CreateDefault();
    CatchBallWithHomeGoalkeeper(engine);
    GiveAwayIndirectFreeKick(engine);
    foreach (var other in engine.State.Players.Where(player => player.Team == TeamSide.Home && !player.IsGoalkeeper))
    {
        other.Position = new Vector2(5f, other.Id - 5f);
    }

    var (shots, passes) = PlayRestartToTheKick(engine);
    Assert(shots == 0 && passes == 1, $"An indirect free kick is passed, got {shots} shots and {passes} passes.");
}

// Home's goalkeeper has the ball and nobody releases it: the count runs out. Returns Away's taker.
static PlayerState GiveAwayIndirectFreeKick(MatchEngine engine)
{
    var state = engine.State;
    var goalkeeper = state.Players.Single(player => player.Team == TeamSide.Home && player.IsGoalkeeper);
    while (!state.IsBallOutOfPlay)
    {
        Assert(goalkeeper.HasPossession, "Test setup: the goalkeeper should still hold the ball.");
        engine.StepTick(PlayerInput.Empty);
    }

    Assert(state.LastEvent.Restart == RestartKind.IndirectFreeKick, $"Test setup: expected an indirect free kick, got {state.LastEvent}.");
    return state.Players.Single(player => player.HasPossession);
}

static PlayerState CatchOwnTeamsBall(MatchEngine engine, TeamSide team)
{
    var goalkeeper = engine.State.Players.Single(player => player.Team == team && player.IsGoalkeeper);
    ClearPossession(engine);
    engine.State.Ball.Position = goalkeeper.Position + new Vector2(team == TeamSide.Home ? 0.5f : -0.5f, 0f);
    engine.State.Ball.Height = 0f;
    engine.StepTick(PlayerControlFrame.Empty);
    Assert(goalkeeper.HasPossession, $"Test setup should result in a {team} goalkeeper catch.");
    return goalkeeper;
}

static PlayerState CatchBallWithHomeGoalkeeper(MatchEngine engine)
{
    var goalkeeper = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    ClearPossession(engine);
    engine.State.Ball.Position = goalkeeper.Position + new Vector2(0.5f, 0f);
    engine.State.Ball.Height = 0f;
    engine.StepTick(PlayerInput.Empty);
    Assert(engine.State.Ball.PossessorId == goalkeeper.Id, "Test setup should result in a home goalkeeper catch.");
    return goalkeeper;
}

static void ActivePlayerCanDribble()
{
    var engine = MatchEngine.CreateDefault();
    var startPlayerX = engine.State.ActivePlayer.Position.X;
    var startBallX = engine.State.Ball.Position.X;

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 30);

    Assert(engine.State.ActivePlayer.Position.X > startPlayerX, "Player should move right.");
    Assert(engine.State.Ball.Position.X > startBallX, "Possessed ball should move with the player.");
    Assert(engine.State.Ball.PossessorId == engine.State.ActivePlayerId, "Dribbling should keep possession.");
}

static void HeldActionCommitsShotBeforeRelease()
{
    var engine = MatchEngine.CreateDefault();

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    Assert(engine.State.ActivePlayer.HasPossession, "The tap window must remain available for a pass.");

    engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: true));

    Assert(!engine.State.ActivePlayer.HasPossession, "Crossing the tap window should commit a shot without waiting for release.");
    Assert(engine.State.Ball.PossessorId is null, "Kicked ball should be loose.");
    Assert(engine.State.Ball.Velocity.X > 0f, "Ball should travel in the input direction.");
    Assert(engine.State.ActivePlayer.KickAnimation01 > 0f, "Shot contact should start visible follow-through immediately.");
}

static void GoalIsDetectedAndScored()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);

    engine.State.Ball.Position = new Vector2(engine.State.Field.Right + 1f, 0f);
    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.HomeScore == 1, "Home should score when the ball crosses the right goal.");
    Assert(engine.State.IsBallOutOfPlay, "Goal should stop play until restart.");
    Assert(engine.State.LastEvent.Type == MatchEventType.GoalScored, "Last event should be a goal.");
}

static void TouchlineOutIsDetected()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);

    engine.State.Ball.Position = new Vector2(0f, engine.State.Field.Top - 1f);
    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.IsBallOutOfPlay, "Touchline out should stop play.");
    Assert(engine.State.LastEvent.Type == MatchEventType.TouchlineOut, "Last event should be touchline out.");
}

static void AccumulatorMatchesDirectTicks()
{
    var direct = MatchEngine.CreateDefault();
    var accumulated = MatchEngine.CreateDefault();
    var input = new PlayerInput(Vector2.UnitX, ActionDown: false);

    StepMany(direct, input, 60);

    var ticks = 0;
    for (var i = 0; i < 10; i++)
    {
        ticks += accumulated.Step(0.1f, input);
    }

    Assert(ticks == 60, $"Expected 60 accumulated ticks, got {ticks}.");
    Assert(direct.State.Tick == accumulated.State.Tick, "Tick counters should match.");
    Assert(
        Vector2.Distance(direct.State.ActivePlayer.Position, accumulated.State.ActivePlayer.Position) < 0.0001f,
        "Player position should match direct ticks.");
    Assert(
        Vector2.Distance(direct.State.Ball.Position, accumulated.State.Ball.Position) < 0.0001f,
        "Ball position should match direct ticks.");
}

static void MovementUpdatesFacingAzimuth()
{
    var engine = MatchEngine.CreateDefault();

    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));

    Assert(Near(engine.State.ActivePlayer.Facing.NormalizedDegrees, 180f), "Moving down should face south.");
}

static void NeutralInputKeepsFacingForDribble()
{
    var engine = MatchEngine.CreateDefault();

    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));
    engine.StepTick(PlayerInput.Empty);

    Assert(Near(engine.State.ActivePlayer.Facing.NormalizedDegrees, 180f), "Neutral input should retain facing.");
    Assert(engine.State.Ball.PossessorId == engine.State.ActivePlayerId, "Ball should remain under player control.");
}

static void PlayerAccelerationIsQuickButProgressive()
{
    var engine = CreateMovementEngine();
    var player = engine.State.ActivePlayer;

    engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));
    var firstTickSpeed = player.Velocity.Length();
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 7);

    Assert(firstTickSpeed > 0f, "Movement input should have an immediate effect.");
    Assert(
        firstTickSpeed < player.MaxSpeedPerTick * 0.35f,
        "The first movement tick should not jump straight to running speed.");
    // Plain running is slower than a player's top speed, which is kept for the dash, so compare with where it settles.
    var settled = CreateMovementEngine();
    StepMany(settled, new PlayerInput(Vector2.UnitX, ActionDown: false), 40);
    Assert(
        player.Velocity.Length() >= settled.State.ActivePlayer.Velocity.Length() * 0.9f,
        "A runner should reach responsive arcade pace within eight ticks.");
}

static void PlayerStopsPromptlyAfterInputRelease()
{
    var engine = CreateMovementEngine();
    var player = engine.State.ActivePlayer;
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 20);
    var runningSpeed = player.Velocity.Length();

    // The weight: a runner takes this many ticks to stop, no fewer and no more.
    var stopTicks = (int)MathF.Ceiling(runningSpeed / engine.Tuning.PlayerDecelerationPerTick);
    engine.StepTick(PlayerInput.Empty);
    var brakingSpeed = player.Velocity.Length();
    StepMany(engine, PlayerInput.Empty, 2);
    var stillMoving = player.Velocity.Length();
    StepMany(engine, PlayerInput.Empty, stopTicks - 3);

    Assert(brakingSpeed < runningSpeed, "Releasing input should brake on the next tick.");
    Assert(stillMoving > 0.0001f, "A runner should carry momentum for more than three ticks after release.");
    Assert(stopTicks <= 6, "A runner should stop within a tenth of a second.");
    Assert(player.Velocity.Length() < 0.0001f, "A player should stop after the ticks its braking allows.");
}

static void LooseBallSlowsFastAtFirstThenRollsOn()
{
    var engine = CreateMovementEngine();
    var tuning = engine.Tuning;
    engine.State.Ball.Position = new Vector2(-10f, 5f);
    engine.State.Ball.Velocity = new Vector2(tuning.PassSpeedPerTick, 0f);

    engine.StepTick(PlayerInput.Empty);
    var lostWhenFast = tuning.PassSpeedPerTick - engine.State.Ball.Velocity.Length();
    StepMany(engine, PlayerInput.Empty, 60);
    var slow = engine.State.Ball.Velocity.Length();
    engine.StepTick(PlayerInput.Empty);
    var lostWhenSlow = slow - engine.State.Ball.Velocity.Length();

    Assert(slow > 0f, "A pass should still be rolling a second after it is struck.");
    Assert(lostWhenFast > lostWhenSlow * 1.5f, "A ball should lose speed faster while it is moving fast.");
}

static void PlayerTurnsAcrossMomentumResponsively()
{
    var engine = CreateMovementEngine();
    var player = engine.State.ActivePlayer;
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 20);
    var runningSpeed = player.Velocity.Length();

    StepMany(engine, new PlayerInput(Vector2.UnitY, ActionDown: false), 6);

    var movementDirection = Vector2.Normalize(player.Velocity);
    Assert(
        Vector2.Dot(movementDirection, Vector2.UnitY) > 0.9f,
        "A 90-degree input should redirect most movement within six ticks.");
    Assert(
        player.Velocity.Length() > runningSpeed * 0.7f,
        "Turning should round the path without making the player feel stuck.");
}

static void PlayerReversalTakesEffectPromptly()
{
    var engine = CreateMovementEngine();
    var player = engine.State.ActivePlayer;
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 20);

    StepMany(engine, new PlayerInput(-Vector2.UnitX, ActionDown: false), 4);

    Assert(player.Velocity.X < 0f, "A full reversal should change travel direction within four ticks.");
    Assert(Near(player.Facing.NormalizedDegrees, Azimuth.West.NormalizedDegrees), "Facing should track reversal intent immediately.");
}

static void DiagonalMovementPreservesSpeedCap()
{
    var engine = CreateMovementEngine();
    var player = engine.State.ActivePlayer;
    var diagonal = Vector2.Normalize(Vector2.One);

    StepMany(engine, new PlayerInput(Vector2.One, ActionDown: false), 30);

    Assert(
        player.Velocity.Length() <= player.MaxSpeedPerTick + 0.0001f,
        "Diagonal input must not exceed the cardinal movement speed.");
    Assert(
        Vector2.Dot(Vector2.Normalize(player.Velocity), diagonal) > 0.999f,
        "Steady diagonal movement should follow the requested eight-way direction.");
}

static void BoundaryContactCancelsOnlyOutwardMomentum()
{
    var engine = CreateMovementEngine();
    var player = engine.State.ActivePlayer;
    var boundaryX = engine.State.Field.Right - player.Radius;
    player.Position = new Vector2(boundaryX - 0.01f, 0f);
    player.Velocity = Vector2.UnitX * player.MaxSpeedPerTick;

    engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));

    Assert(Near(player.Position.X, boundaryX), "Player position should clamp to the playable boundary.");
    Assert(Near(player.Velocity.X, 0f), "Outward velocity should be cancelled at the boundary.");

    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));

    Assert(Near(player.Position.X, boundaryX), "Moving along an edge should not push the player back into the field.");
    Assert(player.Position.Y > 0f, "Tangential movement should remain available at the boundary.");
}

static void ControlledBallIsNotGluedToCarryPoint()
{
    var engine = MatchEngine.CreateDefault();

    engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));

    var gluedCarryPoint = engine.State.ActivePlayer.Position
        + engine.State.ActivePlayer.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
    Assert(
        Vector2.Distance(engine.State.Ball.Position, gluedCarryPoint) > 0.001f,
        "Controlled ball should not be pinned to a fixed carry point.");
}

static void DribbleTouchesAccelerateBall()
{
    var engine = MatchEngine.CreateDefault();

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 12);

    Assert(engine.State.Ball.Velocity.Length() > 0.02f, "Stride touches should add visible ball velocity.");
    Assert(engine.State.Ball.PossessorId == engine.State.ActivePlayerId, "Stride touches should keep controlled possession.");
}

static void DribbleTouchRedirectsBallAlongNewFacing()
{
    var engine = MatchEngine.CreateDefault();

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 30);

    var redirected = false;
    for (var i = 0; i < 45; i++)
    {
        engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));
        var ballVelocity = engine.State.Ball.Velocity;
        if (ballVelocity.LengthSquared() <= 0.0001f)
        {
            continue;
        }

        var alignment = Vector2.Dot(Vector2.Normalize(ballVelocity), engine.State.ActivePlayer.Facing.ToUnitVector());
        if (alignment > 0.98f)
        {
            redirected = true;
            break;
        }
    }

    Assert(redirected, "A dribble touch after turning should redirect the ball along the new facing.");
    Assert(engine.State.Ball.PossessorId == engine.State.ActivePlayerId, "High-control player should keep the redirected dribble.");
}

static void TurningKeepsControlledBallInFront()
{
    var engine = MatchEngine.CreateDefault();
    var player = engine.State.ActivePlayer;

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 20);
    StepMany(engine, new PlayerInput(Vector2.UnitY, ActionDown: false), 25);

    var facing = player.Facing.ToUnitVector();
    var right = new Vector2(-facing.Y, facing.X);
    var offset = engine.State.Ball.Position - player.Position;
    var forward = Vector2.Dot(offset, facing);
    var side = MathF.Abs(Vector2.Dot(offset, right));

    Assert(player.HasPossession, "Turning run should keep possession in normal control conditions.");
    Assert(forward > 0.55f, "After turning, the ball should remain in front of the player.");
    Assert(side < forward, "After turning, lateral ball offset should be smaller than forward lead.");
}

static void CollectingLooseBallSettlesIntoControl()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);

    var player = engine.State.ActivePlayer;
    player.Position = Vector2.Zero;
    player.Velocity = Vector2.Zero;
    player.Facing = Azimuth.East;
    foreach (var otherPlayer in engine.State.Players.Where(candidate => candidate.Id != player.Id))
    {
        otherPlayer.Position = new Vector2(15f, 8f);
    }

    engine.State.Ball.Position = new Vector2(player.Radius + engine.State.Ball.Radius + 0.25f, 0f);
    engine.State.Ball.Velocity = Vector2.Zero;

    engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));

    Assert(player.HasPossession, "Approaching a loose ball should collect it.");
    Assert(engine.State.Ball.PossessorId == player.Id, "Collected ball should become controlled.");
    var expectedContactPoint = player.Position + player.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
    Assert(
        Vector2.Distance(engine.State.Ball.Position, expectedContactPoint) < 0.001f,
        "Collected ball should settle at the front-foot contact point.");

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 12);

    Assert(player.HasPossession, "Collected ball should not be knocked away immediately.");
    Assert(
        Vector2.Distance(player.Position, engine.State.Ball.Position) < player.Radius + engine.State.Ball.Radius + 2.5f,
        "Collected ball should remain inside the control envelope.");
}

static void StraightDribbleKeepsBallUnderControl()
{
    var engine = MatchEngine.CreateDefault();
    foreach (var opponent in engine.State.Players.Where(player => player.Team != engine.State.ActivePlayer.Team))
    {
        opponent.Position = new Vector2(opponent.Position.X, engine.State.Field.Top + opponent.Radius);
    }

    var maxDistance = 0f;

    // 120 ticks stops short of the far goal, where carrying the ball over the line ends the run.
    for (var i = 0; i < 120; i++)
    {
        engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));
        maxDistance = MathF.Max(
            maxDistance,
            Vector2.Distance(engine.State.ActivePlayer.Position, engine.State.Ball.Position));
        Assert(
            engine.State.ActivePlayer.HasPossession,
            $"Straight dribbling should not lose the ball at tick {i}; distance={Vector2.Distance(engine.State.ActivePlayer.Position, engine.State.Ball.Position):0.000}, offset={engine.State.Ball.Position - engine.State.ActivePlayer.Position}, ballVelocity={engine.State.Ball.Velocity}, playerVelocity={engine.State.ActivePlayer.Velocity}.");
    }

    Assert(engine.State.ActivePlayer.HasPossession, "Straight dribbling should not lose the ball.");
    Assert(engine.State.Ball.PossessorId == engine.State.ActivePlayerId, "Ball should remain controlled during a straight run.");
    Assert(
        engine.State.Ball.Position.X > engine.State.ActivePlayer.Position.X,
        "Ball should stay ahead of the player during a straight dribble.");
    Assert(
        maxDistance < 2.7f,
        "Straight dribbling should keep the ball close.");
}

static void StoppedPlayerKeepsBallTrappedInControlRadius()
{
    var engine = MatchEngine.CreateDefault();
    var player = engine.State.ActivePlayer;

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 25);
    StepMany(engine, PlayerInput.Empty, 30);

    var distance = Vector2.Distance(player.Position, engine.State.Ball.Position);
    var possessionRadius = player.Radius + engine.State.Ball.Radius + engine.Tuning.PossessionDistance;

    Assert(player.HasPossession, "Stopping should not automatically lose possession.");
    Assert(engine.State.Ball.PossessorId == player.Id, "Stopped player should still be the possessor.");
    Assert(distance <= possessionRadius, "Stopped player's ball should remain inside possession radius.");
    Assert(engine.State.Ball.Velocity.Length() < 0.04f, "Stopped player's ball should settle to near-zero velocity.");
}

static void StationaryLeadDependsOnBallControlSkill()
{
    var tuning = PhysicsTuning.Default;
    var highControl = new PlayerState(1, "High Control", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        HasPossession = true,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 15, 10, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var highBall = new BallState
    {
        Radius = tuning.BallRadius,
        Position = highControl.Position + highControl.Facing.ToUnitVector() * (tuning.DribbleLeadDistance + 0.2f),
        Velocity = new Vector2(0.08f, 0f),
        PossessorId = highControl.Id
    };
    var highEngine = new MatchEngine(new MatchState(FieldDimensions.Default, new[] { highControl }, highBall, highControl.Id), tuning);
    StepMany(highEngine, PlayerInput.Empty, 25);

    var lowControl = new PlayerState(2, "Low Control", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        HasPossession = true,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 8, 10, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var lowBall = new BallState
    {
        Radius = tuning.BallRadius,
        Position = lowControl.Position + lowControl.Facing.ToUnitVector() * (tuning.DribbleLeadDistance + 0.2f),
        Velocity = new Vector2(0.08f, 0f),
        PossessorId = lowControl.Id
    };
    var lowEngine = new MatchEngine(new MatchState(FieldDimensions.Default, new[] { lowControl }, lowBall, lowControl.Id), tuning);
    StepMany(lowEngine, PlayerInput.Empty, 25);

    var highLead = Vector2.Distance(highControl.Position, highEngine.State.Ball.Position);
    var lowLead = Vector2.Distance(lowControl.Position, lowEngine.State.Ball.Position);

    Assert(highControl.HasPossession && lowControl.HasPossession, "Both players should retain possession while stationary.");
    Assert(lowLead > highLead, "Lower ball-control player should leave slightly more resting ball lead.");
}

static void LowControlPlayerCanLoseBallOnAbruptTurn()
{
    var tuning = PhysicsTuning.Default;
    var player = new PlayerState(1, "Low Control Runner", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        HasPossession = true,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 8, 13, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var ball = new BallState
    {
        Radius = tuning.BallRadius,
        Position = player.Position + player.Facing.ToUnitVector() * tuning.DribbleLeadDistance,
        PossessorId = player.Id
    };
    var engine = new MatchEngine(new MatchState(FieldDimensions.Default, new[] { player }, ball, activePlayerId: player.Id), tuning);

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 60);
    var lost = false;
    var pattern = new[] { Vector2.UnitY, -Vector2.UnitX, -Vector2.UnitY, Vector2.UnitX };
    for (var i = 0; i < 120; i++)
    {
        var move = pattern[i % pattern.Length];
        engine.StepTick(new PlayerInput(move, ActionDown: false));
        if (!engine.State.ActivePlayer.HasPossession)
        {
            lost = true;
            break;
        }
    }

    Assert(lost, "Low-control player should be able to overrun the ball on a hard turn.");
    Assert(engine.State.Ball.PossessorId is null, "Lost dribble should leave the ball loose.");
}

static void KickUsesStoredFacingAzimuth()
{
    var engine = MatchEngine.CreateDefault();

    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));
    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 3);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: false));

    Assert(engine.State.Ball.Velocity.Y > 0f, "Kick should travel south from stored facing.");
    Assert(MathF.Abs(engine.State.Ball.Velocity.X) < 0.0001f, "Stored south-facing kick should not drift sideways.");
}

static void QuickTapPerformsPass()
{
    var engine = MatchEngine.CreateDefault();
    var teammate = engine.State.Players.Single(player => player.Id == 2);
    teammate.Position = engine.State.ActivePlayer.Position + new Vector2(20f, 0f);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: false));

    Assert(engine.State.Ball.PossessorId is null, "Pass should release the ball.");
    Assert(
        Near(engine.State.Ball.Velocity.Length(), engine.Tuning.PassSpeedPerTick),
        "Quick tap should use pass speed.");
    Assert(engine.State.Ball.Velocity.X > 0f, "Pass should travel toward teammate in the facing cone.");
}

static void PassGoesPastOpponentBesideItsLine()
{
    const int Teammate = 2;
    const int Nobody = 0;
    // Beside the ball as it is struck, as a presser stands: within possession distance, off the line.
    var beside = new Vector2(2f, 2.3f);
    Assert(
        FirstToTakePass(PhysicsTuning.Default, beside, out _) == Teammate,
        "A pass should go past an opponent standing 2.3 m to the side of its line.");
    // With a reach wide enough to cover that opponent, the ball has still gone past it when it may first be taken.
    Assert(
        FirstToTakePass(PhysicsTuning.Default with { FastBallCollectionReach = 2f }, beside, out _) == Teammate,
        "A pass that has gone past an opponent should not be taken by it.");
    var taker = FirstToTakePass(PhysicsTuning.Default, new Vector2(6f, 0.5f), out var opponentId);
    Assert(taker == opponentId, "An opponent standing on the line should still take the pass.");
    // Walked 2.5 m off the line, the teammate the pass was played to still takes it.
    Assert(
        FirstToTakePass(PhysicsTuning.Default, new Vector2(-10f, 5f), out _, receiverStep: new Vector2(0f, 2.5f)) == Teammate,
        "The teammate a pass was played to should take it from further off its line than anyone else.");
    Assert(
        // A person's pass bends up to 12 degrees toward its receiver, about 3 m over this distance.
        FirstToTakePass(PhysicsTuning.Default, new Vector2(-10f, 5f), out _, receiverStep: new Vector2(0f, 6.5f)) != Teammate,
        "A teammate further away than possession distance should not take the pass; if it does, the last check proves nothing.");

    static int FirstToTakePass(PhysicsTuning tuning, Vector2 opponentOffset, out int opponentId, Vector2 receiverStep = default)
    {
        var engine = MatchEngine.CreateDefault(tuning);
        var passer = engine.State.ActivePlayer;
        var teammate = engine.State.Players.Single(player => player.Id == Teammate);
        var opponent = engine.State.Players.First(player => player.Team == TeamSide.Away && player.Role == PlayerRole.Outfield);
        opponentId = opponent.Id;
        foreach (var other in engine.State.Players.Where(player => player.Role == PlayerRole.Outfield))
        {
            other.Position = new Vector2(-15f, -8f);
        }

        passer.Position = new Vector2(-8f, 0f);
        teammate.Position = passer.Position + new Vector2(14f, 0f);
        opponent.Position = passer.Position + opponentOffset;
        engine.State.Ball.Position = passer.Position + passer.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;

        StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
        engine.StepTick(PlayerInput.Empty);
        teammate.Position += receiverStep;
        var stands = teammate.Position;
        for (var tick = 0; tick < 120 && engine.State.Ball.PossessorId is null && !engine.State.IsBallOutOfPlay; tick++)
        {
            // The person's receiver comes to meet a pass; held here so this measures reach alone.
            teammate.Position = stands;
            teammate.Velocity = Vector2.Zero;
            engine.StepTick(PlayerInput.Empty);
        }

        return engine.State.Ball.PossessorId ?? Nobody;
    }
}

static void TapWithNobodyAheadFindsNearestToFacing()
{
    var engine = MatchEngine.CreateDefault();
    var passer = engine.State.ActivePlayer;
    var nearSoutheastTeammate = engine.State.Players.Single(player => player.Id == 2);
    var otherTeammate = engine.State.Players.Single(player => player.Id == 3);
    nearSoutheastTeammate.Position = passer.Position + new Vector2(18f, 10.5f);
    otherTeammate.Position = passer.Position - new Vector2(18f, 0f);
    MoveOtherHomeOutfieldersBehindPasser(engine, nearSoutheastTeammate.Id);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(PlayerInput.Empty);

    // Kicked straight east with nobody there, the ball ran off the court or to the other team.
    Assert(engine.State.ActivePlayerId == nearSoutheastTeammate.Id, "With nobody to the east, a tap should go to the team-mate nearest that way.");
    Assert(engine.State.Ball.Velocity.Y > 0.01f && engine.State.Ball.Velocity.X > 0.01f, "The pass should be played at that team-mate, not along the facing.");
}

static void PassInsideIntendedDirectionTargetsTeammate()
{
    var engine = MatchEngine.CreateDefault();
    var passer = engine.State.ActivePlayer;
    var intendedTeammate = engine.State.Players.Single(player => player.Id == 2);
    var otherTeammate = engine.State.Players.Single(player => player.Id == 3);
    intendedTeammate.Position = passer.Position + new Vector2(20f, 7f);
    otherTeammate.Position = passer.Position - new Vector2(18f, 0f);
    MoveOtherHomeOutfieldersBehindPasser(engine, intendedTeammate.Id);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.ActivePlayerId == intendedTeammate.Id, "A teammate inside the east intent sector should receive assistance.");
    Assert(engine.State.Ball.Velocity.Y > 0f, "The assisted pass should lead toward the intended teammate.");
}

static void PassBeyondAssistanceRangeStaysUntargeted()
{
    var engine = MatchEngine.CreateDefault();
    var passer = engine.State.ActivePlayer;
    var distantTeammate = engine.State.Players.Single(player => player.Id == 2);
    distantTeammate.Position = passer.Position + new Vector2(40f, 0f);
    foreach (var teammate in engine.State.Players.Where(player => player.Team == passer.Team && player.Id != passer.Id && player.Id != distantTeammate.Id))
    {
        teammate.Position = passer.Position - new Vector2(40f, teammate.Id);
    }

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.ActivePlayerId == passer.Id, "A teammate beyond the practical pass-assistance range should not capture the pass.");
}

static void DiagonalGoalShotSelectsIntendedSide()
{
    var tuning = PhysicsTuning.Default with { PlayerDecelerationPerTick = 0f };
    var engine = MatchEngine.CreateDefault(tuning);
    var shooter = engine.State.ActivePlayer;
    shooter.Position = new Vector2(12f, 0f);
    shooter.Facing = new Azimuth(135f);
    shooter.Velocity = Vector2.Zero;
    engine.State.Ball.Position = shooter.Position + shooter.Facing.ToUnitVector() * tuning.DribbleLeadDistance;

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), tuning.TapPassMaxTicks + 1);

    var goalLineY = ProjectedYAtX(engine.State.Ball, engine.State.Field.Right);
    Assert(goalLineY > engine.State.Field.GoalBottom * 0.55f, "Southeast should express a clear lower-side goal intent.");
    Assert(goalLineY < engine.State.Field.GoalBottom, "A southeast shot in range should be shaped inside the lower post.");
}

static void AwayDiagonalGoalShotMirrorsHomeAiming()
{
    var engine = MatchEngine.CreateDefault();
    var shooter = engine.State.Players.Single(player => player.Id == 4);
    ClearPossession(engine);
    engine.State.ActivePlayerId = shooter.Id;
    shooter.Position = new Vector2(-12f, 0f);
    shooter.Facing = new Azimuth(315f);
    shooter.HasPossession = true;
    engine.State.Ball.PossessorId = shooter.Id;
    engine.State.Ball.ControlKind = BallControlKind.Feet;
    engine.State.Ball.Position = shooter.Position + shooter.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 1);

    var goalLineY = ProjectedYAtX(engine.State.Ball, engine.State.Field.Left);
    Assert(goalLineY < engine.State.Field.GoalTop * 0.55f, "Northwest should express a clear upper-side goal intent.");
    Assert(goalLineY > engine.State.Field.GoalTop, "An away northwest shot in range should be shaped inside the upper post.");
}

static void ShotAimedAwayFromGoalStaysUnassisted()
{
    var engine = MatchEngine.CreateDefault();
    var shooter = engine.State.ActivePlayer;
    shooter.Position = new Vector2(12f, 4f);
    shooter.Facing = new Azimuth(135f);
    engine.State.Ball.Position = shooter.Position + shooter.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 1);

    var goalLineY = ProjectedYAtX(engine.State.Ball, engine.State.Field.Right);
    Assert(goalLineY > engine.State.Field.GoalBottom, "An outward-facing diagonal must not be rescued into the goal.");
}

static void SideInputAfterContactCurvesShot()
{
    var engine = MatchEngine.CreateDefault();

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 1);
    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));

    Assert(engine.State.Ball.Velocity.Y > 0.001f, "Side input immediately after contact should bend the shot.");
}

static void ForwardAndBackwardAftertouchChangeHeight()
{
    var neutral = MatchEngine.CreateDefault();
    var driven = MatchEngine.CreateDefault();
    var lofted = MatchEngine.CreateDefault();

    StepMany(neutral, new PlayerInput(Vector2.Zero, ActionDown: true), neutral.Tuning.TapPassMaxTicks + 1);
    StepMany(driven, new PlayerInput(Vector2.Zero, ActionDown: true), driven.Tuning.TapPassMaxTicks + 1);
    StepMany(lofted, new PlayerInput(Vector2.Zero, ActionDown: true), lofted.Tuning.TapPassMaxTicks + 1);

    neutral.StepTick(PlayerInput.Empty);
    driven.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));
    lofted.StepTick(new PlayerInput(-Vector2.UnitX, ActionDown: false));

    Assert(
        driven.State.Ball.VerticalVelocity < neutral.State.Ball.VerticalVelocity,
        "Forward aftertouch should drive the shot lower than neutral input.");
    Assert(
        lofted.State.Ball.VerticalVelocity > neutral.State.Ball.VerticalVelocity,
        "Backward aftertouch should lift the shot higher than neutral input.");
}

static void LateHeightInputCannotRelaunchBall()
{
    var engine = MatchEngine.CreateDefault();

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 1);
    StepMany(engine, PlayerInput.Empty, engine.Tuning.AftertouchHeightInputTicks);
    var verticalVelocityBeforeLateInput = engine.State.Ball.VerticalVelocity;

    engine.StepTick(new PlayerInput(-Vector2.UnitX, ActionDown: false));

    Assert(
        engine.State.Ball.VerticalVelocity <= verticalVelocityBeforeLateInput,
        "Height input outside the immediate contact window must not make the ball ascend again.");
}

static void GroundSpinDampsWithoutCurlingRollingBall()
{
    var tuning = PhysicsTuning.Default with
    {
        BallCurveMode = BallCurveMode.SwosLikeLut,
        SpinGroundDampingPerTick = 0.94f,
        MinKickSpeedPerTick = 18f / 60f,
        MaxKickSpeedPerTick = 18f / 60f
    };
    var engine = MatchEngine.CreateDefault(tuning);
    var shooter = engine.State.ActivePlayer;
    shooter.Position = Vector2.Zero;
    shooter.Facing = Azimuth.East;
    shooter.Velocity = Vector2.Zero;
    engine.State.Ball.Position = shooter.Position
        + shooter.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
    foreach (var player in engine.State.Players.Where(player => player.Id != shooter.Id))
    {
        player.Position = new Vector2(player.Team == TeamSide.Home ? -15f : 15f, player.Position.Y < 0f ? -8f : 8f);
    }

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 1);
    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false));

    var ticksToGround = 0;
    while (!engine.State.Ball.IsOnGround && ticksToGround < 120)
    {
        engine.StepTick(PlayerInput.Empty);
        ticksToGround++;
    }

    Assert(ticksToGround < 120, "Curved shot should return to the grass.");
    Assert(engine.State.Ball.Velocity.LengthSquared() > 0.0001f, "Ball should still be rolling when it lands.");

    var spinAtLanding = MathF.Abs(engine.State.Ball.CurveSpinZ);
    var directionAtLanding = Vector2.Normalize(engine.State.Ball.Velocity);
    StepMany(engine, PlayerInput.Empty, 8);
    var rollingSpeedSquared = engine.State.Ball.Velocity.LengthSquared();
    var directionAfterRolling = rollingSpeedSquared > 0.0001f
        ? Vector2.Normalize(engine.State.Ball.Velocity)
        : directionAtLanding;

    Assert(
        spinAtLanding < 0.0001f
        || MathF.Abs(engine.State.Ball.CurveSpinZ) < spinAtLanding * 0.15f,
        "Court contact should rapidly remove sidespin.");
    Assert(
        Vector2.Dot(directionAtLanding, directionAfterRolling) > 0.999f,
        "A rolling ball should retain its travel direction instead of curling across the court.");
}

static void HeldShotPassesThroughFriendlyPlayers()
{
    var tuning = PhysicsTuning.Default with
    {
        KickCollectionCooldownTicks = 0,
        MinKickSpeedPerTick = 0f,
        MaxKickSpeedPerTick = 0f
    };
    var kicker = new PlayerState(1, "Kicker", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        HasPossession = true,
        Radius = tuning.PlayerRadius
    };
    var teammate = new PlayerState(2, "Teammate", TeamSide.Home, new Vector2(2.67f, 0f))
    {
        Facing = Azimuth.East,
        Radius = tuning.PlayerRadius
    };
    var ball = new BallState
    {
        Radius = tuning.BallRadius,
        Position = kicker.Position + kicker.Facing.ToUnitVector() * tuning.DribbleLeadDistance,
        PossessorId = kicker.Id
    };
    var engine = new MatchEngine(
        new MatchState(FieldDimensions.Default, new[] { kicker, teammate }, ball, activePlayerId: kicker.Id),
        tuning);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), tuning.TapPassMaxTicks + 2);
    Assert(engine.State.Ball.PossessorId is null, "A teammate should not collect a shot while action remains held.");

    engine.StepTick(PlayerInput.Empty);
    Assert(engine.State.Ball.PossessorId == teammate.Id, "The teammate should be able to collect after action is released.");
}

static void PassStopsPasserImmediately()
{
    var engine = MatchEngine.CreateDefault();
    var passer = engine.State.ActivePlayer;
    var teammate = engine.State.Players.Single(player => player.Id == 2);
    teammate.Position = passer.Position + new Vector2(20f, 0f);

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 20);
    Assert(passer.Velocity.Length() > 0.05f, "Passer should be running before pass.");

    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));

    Assert(passer.Velocity.LengthSquared() < 0.00001f, "Pass release should stop the passer immediately.");
}

static void TargetedPassSwitchesActivePlayer()
{
    var engine = MatchEngine.CreateDefault();
    var passerId = engine.State.ActivePlayerId;
    var teammate = engine.State.Players.Single(player => player.Id == 2);
    teammate.Position = engine.State.ActivePlayer.Position + new Vector2(20f, 0f);
    MoveOtherHomeOutfieldersBehindPasser(engine, teammate.Id);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: false));

    Assert(engine.State.ActivePlayerId == teammate.Id, "Targeted pass should switch control to the receiver.");
    Assert(!engine.State.Players.Single(player => player.Id == passerId).HasPossession, "Passer should release possession.");
    Assert(engine.State.Ball.PossessorId is null, "Ball should travel loose after a pass.");
}

static void HeldStickDoesNotRunReceiverOffThePass()
{
    // Control moves to the receiver at the kick while the person still holds the stick where the passer was going.
    foreach (var stick in new[] { Vector2.UnitX, Vector2.UnitY, -Vector2.UnitY, -Vector2.UnitX })
    {
        var engine = MatchEngine.CreateDefault();
        var state = engine.State;
        var passer = state.ActivePlayer;
        var receiver = state.Players.Single(player => player.Id == 2);
        foreach (var other in state.Players.Where(player => player.Role == PlayerRole.Outfield))
        {
            // Out of pass range, so the receiver is the only team-mate a tap can find.
            other.Position = new Vector2(-60f, -8f);
        }

        passer.Position = new Vector2(-8f, 0f);
        receiver.Position = passer.Position + new Vector2(12f, 0f);
        state.Ball.Position = passer.Position + passer.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;

        StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), 3);
        engine.StepTick(new PlayerInput(stick, ActionDown: false));
        for (var tick = 0; tick < 180 && state.Ball.PossessorId is null && !state.IsBallOutOfPlay; tick++)
        {
            engine.StepTick(new PlayerInput(stick, ActionDown: false));
        }

        Assert(state.Ball.PossessorId == receiver.Id, $"The receiver should collect the pass with the stick held at {stick}.");
        var collectedAt = receiver.Position;
        StepMany(engine, new PlayerInput(stick, ActionDown: false), 20);
        Assert(Vector2.Dot(receiver.Position - collectedAt, stick) > 0.5f, $"From his first touch the stick at {stick} should move the receiver.");
    }
}

static void UntargetedPassKeepsActivePlayer()
{
    var engine = MatchEngine.CreateDefault();
    var passerId = engine.State.ActivePlayerId;

    foreach (var teammate in engine.State.Players.Where(player => player.Team == TeamSide.Home && player.Id != passerId))
    {
        // Beyond pass range: nearer than that, a tap always finds one of them.
        teammate.Position = engine.State.ActivePlayer.Position + new Vector2(-40f, 0f);
    }

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: false));

    Assert(engine.State.ActivePlayerId == passerId, "Untargeted pass should keep control on the passer.");
    Assert(engine.State.Ball.PossessorId is null, "Untargeted pass should still release the ball.");
}

static void OpponentCanInterceptLoosePass()
{
    var engine = MatchEngine.CreateDefault();
    var passerId = engine.State.ActivePlayerId;
    var receiver = engine.State.Players.Single(player => player.Id == 2);
    var opponent = engine.State.Players.Single(player => player.Id == 4);

    receiver.Position = engine.State.ActivePlayer.Position + new Vector2(26f, 0f);
    opponent.Position = engine.State.ActivePlayer.Position + new Vector2(8f, 0f);
    opponent.Facing = Azimuth.West;
    MoveOtherHomeOutfieldersBehindPasser(engine, receiver.Id);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: false));
    StepMany(engine, PlayerInput.Empty, 30);

    Assert(engine.State.Ball.PossessorId == opponent.Id, "Opponent near the passing lane should intercept the loose ball.");
    Assert(opponent.HasPossession, "Intercepting opponent should own possession.");
    Assert(
        engine.State.ActivePlayer.Team == TeamSide.Home
            && engine.State.ActivePlayer.Role == PlayerRole.Outfield,
        "An intercepted pass should hand control to a user-team defender.");
    Assert(
        Vector2.Distance(engine.State.ActivePlayer.Position, opponent.Position)
            < Vector2.Distance(receiver.Position, opponent.Position),
        "The defensive handoff should select a player closer to the interceptor than the stranded receiver.");
    Assert(!engine.State.Players.Single(player => player.Id == passerId).HasPossession, "Passer should not keep possession.");
}

static void NonActivePossessorControlsBall()
{
    var engine = MatchEngine.CreateDefault();
    var opponent = engine.State.Players.Single(player => player.Id == 4);

    ClearPossession(engine);
    engine.State.ActivePlayerId = 1;
    opponent.Position = new Vector2(5f, 0f);
    opponent.Facing = Azimuth.West;
    opponent.HasPossession = true;
    engine.State.Ball.PossessorId = opponent.Id;
    engine.State.Ball.Position = opponent.Position + opponent.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
    engine.State.Ball.Velocity = Vector2.Zero;

    StepMany(engine, PlayerInput.Empty, 10);

    Assert(engine.State.ActivePlayerId == 1, "Active player should not change just because opponent has possession.");
    Assert(engine.State.Ball.PossessorId == opponent.Id, "Non-active possessor should keep possession.");
    Assert(
        Vector2.Distance(opponent.Position, engine.State.Ball.Position) < opponent.Radius + engine.State.Ball.Radius + 1f,
        "Non-active possessor should keep the ball controlled nearby.");
}

static void HomeAiCollectorBecomesHumanControlledPlayer()
{
    var setupEngine = MatchEngine.CreateDefault(opponentMovementEnabled: false);
    ClearPossession(setupEngine);
    var previousActive = setupEngine.State.ActivePlayer;
    var collector = setupEngine.State.Players.Single(player => player.Id == 2);
    previousActive.Position = new Vector2(-15f, 0f);
    collector.Position = new Vector2(-4f, 0f);
    collector.Velocity = Vector2.Zero;
    foreach (var player in setupEngine.State.Players.Where(player =>
        player.Role == PlayerRole.Outfield
        && player.Id != previousActive.Id
        && player.Id != collector.Id))
    {
        player.Position = new Vector2(player.Team == TeamSide.Home ? -17f : 17f, player.Id % 2 == 0 ? -8f : 8f);
        player.Velocity = Vector2.Zero;
    }

    setupEngine.State.Ball.Position = collector.Position;
    var engine = new MatchEngine(
        setupEngine.State,
        setupEngine.Tuning,
        opponentMovementEnabled: false);
    var computerPlayers = ComputerPlayerController.CreateForTeam(
        engine.CurrentSnapshot,
        engine.UserControlledTeam!.Value);

    engine.StepTick(PlayerInput.Empty, computerPlayers);

    Assert(
        computerPlayers.LastDecisions.ContainsKey(collector.Id),
        "The collecting teammate should have been AI-controlled before gaining possession.");
    Assert(engine.State.Ball.PossessorId == collector.Id, "The home teammate should collect the loose ball.");
    Assert(engine.State.ActivePlayerId == collector.Id, "Human control should follow home-team possession.");

    var collectorPositionBeforeInput = collector.Position;
    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false), computerPlayers);

    Assert(
        collector.Position.Y > collectorPositionBeforeInput.Y,
        "The next human input should move the new ball carrier.");
    Assert(
        !computerPlayers.LastDecisions.ContainsKey(collector.Id),
        "The newly active player must no longer receive an AI decision.");
    Assert(
        computerPlayers.LastDecisions.ContainsKey(previousActive.Id),
        "The former active player should immediately return to AI control.");

    var awaySetup = MatchEngine.CreateDefault(opponentMovementEnabled: false);
    ClearPossession(awaySetup);
    var awayCollector = awaySetup.State.Players.Single(player => player.Id == 4);
    awayCollector.Position = Vector2.Zero;
    foreach (var player in awaySetup.State.Players.Where(player =>
        player.Role == PlayerRole.Outfield && player.Id != awayCollector.Id))
    {
        player.Position = new Vector2(player.Team == TeamSide.Home ? -17f : 17f, player.Id % 2 == 0 ? -8f : 8f);
        player.Velocity = Vector2.Zero;
    }

    awaySetup.State.Ball.Position = awayCollector.Position;
    var awayEngine = new MatchEngine(
        awaySetup.State,
        awaySetup.Tuning,
        opponentMovementEnabled: false);
    var homeComputerPlayers = ComputerPlayerController.CreateForTeam(
        awayEngine.CurrentSnapshot,
        awayEngine.UserControlledTeam!.Value);

    awayEngine.StepTick(PlayerInput.Empty, homeComputerPlayers);

    Assert(awayEngine.State.Ball.PossessorId == awayCollector.Id, "The stationary opponent should collect the nearby ball.");
    Assert(
        awayEngine.State.ActivePlayer.Team == TeamSide.Home
            && awayEngine.State.ActivePlayer.Role == PlayerRole.Outfield,
        "Away possession should select a defender while keeping control on the user's team.");
    var selectedDefender = awayEngine.State.ActivePlayer;
    var selectedPosition = selectedDefender.Position;
    awayEngine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false), homeComputerPlayers);
    Assert(
        !homeComputerPlayers.LastDecisions.ContainsKey(awayEngine.State.ActivePlayerId),
        "The selected defender must be removed from AI control on the next control frame.");
    Assert(
        selectedDefender.Position.Y > selectedPosition.Y,
        "The selected defender should respond to the user's next movement input.");
}

static void PassiveChallengerCanWinControlledBall()
{
    var tuning = PhysicsTuning.Default;
    var attacker = new PlayerState(1, "Attacker", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        HasPossession = true,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 8, 10, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var defender = new PlayerState(2, "Defender", TeamSide.Away, new Vector2(1.15f, 0f))
    {
        Facing = Azimuth.West,
        Attributes = new PlayerAttributes(8, 8, 8, 15, 8, 10, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var ball = new BallState
    {
        Radius = tuning.BallRadius,
        Position = attacker.Position + attacker.Facing.ToUnitVector() * tuning.DribbleLeadDistance,
        PossessorId = attacker.Id
    };
    var engine = new MatchEngine(new MatchState(FieldDimensions.Default, new[] { attacker, defender }, ball, activePlayerId: attacker.Id), tuning);

    engine.StepTick(PlayerInput.Empty);

    Assert(!attacker.HasPossession, "Low-control attacker should lose possession to a strong nearby tackler.");
    Assert(defender.HasPossession, "Strong nearby tackler should win passive possession.");
    Assert(engine.State.Ball.PossessorId == defender.Id, "Ball possessor should become the defender.");
}

static void EqualCarrierKeepsBallFromBehindButNotInFront()
{
    var behind = new Vector2(-0.7f, 0f);
    var inFront = new Vector2(2.9f, 0f);

    Assert(CarrierKeepsBall(behind, PhysicsTuning.Default), "A carrier should shield the ball from an equal challenger behind it.");
    Assert(!CarrierKeepsBall(inFront, PhysicsTuning.Default), "A carrier should lose the ball to an equal challenger it runs into.");
    Assert(
        !CarrierKeepsBall(behind, PhysicsTuning.Default with { PassiveContestPossessorAdvantage = 0f }),
        "Without the carrier's advantage standing near the ball is enough to take it.");

    static bool CarrierKeepsBall(Vector2 challengerPosition, PhysicsTuning tuning)
    {
        PlayerState Player(int id, TeamSide team, Vector2 position, Azimuth facing) => new(id, "Player", team, position)
        {
            Facing = facing,
            Attributes = PlayerAttributes.DefaultOutfield,
            Radius = tuning.PlayerRadius,
            MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
            AccelerationPerTick = tuning.PlayerAccelerationPerTick,
            FrictionPerTick = tuning.PlayerFrictionPerTick
        };
        var carrier = Player(1, TeamSide.Home, Vector2.Zero, Azimuth.East);
        carrier.HasPossession = true;
        var challenger = Player(2, TeamSide.Away, challengerPosition, Azimuth.West);
        var ball = new BallState
        {
            Radius = tuning.BallRadius,
            Position = carrier.Position + carrier.Facing.ToUnitVector() * tuning.DribbleLeadDistance,
            PossessorId = carrier.Id
        };
        var engine = new MatchEngine(
            new MatchState(FieldDimensions.Default, new[] { carrier, challenger }, ball, activePlayerId: carrier.Id),
            tuning);

        engine.StepTick(PlayerInput.Empty);
        return carrier.HasPossession;
    }
}

static void HighControlPlayerResistsPassiveChallenge()
{
    var tuning = PhysicsTuning.Default;
    var attacker = new PlayerState(1, "Attacker", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        HasPossession = true,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 15, 10, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var defender = new PlayerState(2, "Defender", TeamSide.Away, new Vector2(1.15f, 0f))
    {
        Facing = Azimuth.West,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 8, 10, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var ball = new BallState
    {
        Radius = tuning.BallRadius,
        Position = attacker.Position + attacker.Facing.ToUnitVector() * tuning.DribbleLeadDistance,
        PossessorId = attacker.Id
    };
    var engine = new MatchEngine(new MatchState(FieldDimensions.Default, new[] { attacker, defender }, ball, activePlayerId: attacker.Id), tuning);

    engine.StepTick(PlayerInput.Empty);

    Assert(attacker.HasPossession, "High-control attacker should resist weak passive contact.");
    Assert(!defender.HasPossession, "Weak passive challenger should not win possession.");
    Assert(engine.State.Ball.PossessorId == attacker.Id, "Ball possessor should remain the high-control attacker.");
}

static void SlidingTackleHasTravelAndRecoveryPhases()
{
    var engine = MatchEngine.CreateDefault();
    var active = engine.State.ActivePlayer;
    ClearPossession(engine);
    active.HasPossession = false;
    engine.State.Ball.Position = new Vector2(15f, 8f);

    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    Assert(active.IsSliding, "Pressing action without possession should start a slide.");

    var travelTicks = 0;
    while (active.IsSliding && travelTicks < 120)
    {
        engine.StepTick(PlayerInput.Empty);
        travelTicks++;
    }

    Assert(travelTicks == engine.Tuning.SlideTravelTicks, "Slide travel duration should match tuning.");
    Assert(
        travelTicks <= engine.Tuning.TickRate * 0.15f,
        "A default futsal tackle should finish its travel in about 150 ms instead of producing a long slide.");
    Assert(
        engine.Tuning.SlideSpeedPerTick * travelTicks <= 3.5f,
        "A default futsal tackle should cover only a compact challenge distance.");
    Assert(active.IsRecoveringFromSlide, "Slide should enter recovery after travel.");

    var recoveryTicks = 0;
    while (active.IsRecoveringFromSlide && recoveryTicks < 240)
    {
        engine.StepTick(PlayerInput.Empty);
        recoveryTicks++;
    }

    Assert(recoveryTicks == engine.Tuning.SlideRecoveryTicks, "Slide recovery duration should match tuning.");
    Assert(
        recoveryTicks <= engine.Tuning.TickRate * 0.25f,
        "A default futsal tackler should recover in about 250 ms and rejoin play promptly.");
}

static void SlidingTackleCanKnockBallLoose()
{
    var tuning = PhysicsTuning.Default;
    var slider = new PlayerState(1, "Slider", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var carrier = new PlayerState(2, "Carrier", TeamSide.Away, new Vector2(2f, 0f))
    {
        Facing = Azimuth.West,
        HasPossession = true,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 8, 8, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var ball = new BallState
    {
        Radius = tuning.BallRadius,
        Position = carrier.Position + carrier.Facing.ToUnitVector() * tuning.DribbleLeadDistance,
        PossessorId = carrier.Id
    };
    var engine = new MatchEngine(new MatchState(FieldDimensions.Default, new[] { slider, carrier }, ball, activePlayerId: slider.Id), tuning);

    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    StepMany(engine, PlayerInput.Empty, 8);

    Assert(!carrier.HasPossession, "Sliding contact should dispossess the ball carrier.");
    Assert(engine.State.Ball.PossessorId is null, "Sliding tackle should knock the ball loose.");

    StepMany(engine, PlayerInput.Empty, 6);
    Assert(!carrier.HasPossession, "A tackled player should not pick the ball straight back up.");
}

static void HoldingAfterContactCannotAccelerateShot()
{
    var engine = MatchEngine.CreateDefault();
    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 1);

    var previousSpeed = engine.State.Ball.Velocity.Length();
    var previousVerticalVelocity = engine.State.Ball.VerticalVelocity;
    for (var i = 0; i < 10; i++)
    {
        engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));

        Assert(
            engine.State.Ball.Velocity.Length() <= previousSpeed + 0.0001f,
            "Holding after contact must not add forward speed to the ball.");
        Assert(
            engine.State.Ball.VerticalVelocity <= previousVerticalVelocity + 0.0001f,
            "Holding after contact must not inject additional lift.");
        previousSpeed = engine.State.Ball.Velocity.Length();
        previousVerticalVelocity = engine.State.Ball.VerticalVelocity;
    }
}

static void ShotLiftIsAppliedEntirelyAtContact()
{
    var engine = MatchEngine.CreateDefault();

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks + 1);
    var launchVerticalVelocity = engine.State.Ball.VerticalVelocity;

    Assert(launchVerticalVelocity > 0f, "Shot contact should establish upward velocity immediately.");
    Assert(Near(engine.State.Ball.Height, 0f), "Ball should still be at foot height on the contact tick.");

    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.Ball.Height > 0f, "Shot should rise on the first post-contact tick.");
    Assert(
        engine.State.Ball.VerticalVelocity < launchVerticalVelocity,
        "Gravity should reduce vertical velocity immediately after contact.");
}

static void LongPassLiftsBall()
{
    var engine = MatchEngine.CreateDefault();
    var teammate = engine.State.Players.Single(player => player.Id == 2);
    teammate.Position = engine.State.ActivePlayer.Position + new Vector2(engine.Tuning.LongPassDistance + 2f, 0f);
    MoveOtherHomeOutfieldersBehindPasser(engine, teammate.Id);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: false));
    engine.StepTick(PlayerInput.Empty);

    Assert(engine.State.Ball.Height > 0f, "Long pass should lift the ball.");
}

static void GravityReturnsLooseBallToGround()
{
    var engine = MatchEngine.CreateDefault();

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.MaxKickHoldTicks);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: false));
    StepMany(engine, PlayerInput.Empty, 240);

    Assert(engine.State.Ball.Height >= 0f, "Ball height should never go below ground.");
    Assert(engine.State.Ball.Height < 0.05f, "Gravity and bounce decay should return the ball near ground.");
}

static void RenderSnapshotInterpolatesBetweenTicks()
{
    var engine = MatchEngine.CreateDefault();

    var initialX = engine.State.ActivePlayer.Position.X;
    engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));
    var tickOneX = engine.State.ActivePlayer.Position.X;

    var ticks = engine.Step(engine.Tuning.TickSeconds / 2f, new PlayerInput(Vector2.UnitX, ActionDown: false));
    var renderX = engine.GetRenderSnapshot().ActivePlayer.Position.X;

    Assert(ticks == 0, "Half a tick should not advance simulation.");
    Assert(engine.State.Tick == 1, "Half a tick should not mutate authoritative tick.");
    Assert(renderX > initialX, "Interpolated render player should move past previous tick position.");
    Assert(renderX < tickOneX, "Interpolated render player should remain before current tick position.");
}

static void InputBufferPreservesQuickTap()
{
    var engine = MatchEngine.CreateDefault();
    var inputBuffer = new PlayerInputBuffer();

    inputBuffer.Capture(new PlayerInput(Vector2.Zero, ActionDown: true));
    var ticks = engine.Step(engine.Tuning.TickSeconds * 0.5f, inputBuffer);
    Assert(ticks == 0, "The press should remain queued when no fixed tick runs.");

    inputBuffer.Capture(PlayerInput.Empty);
    ticks = engine.Step(engine.Tuning.TickSeconds * 1.5f, inputBuffer);

    Assert(ticks == 2, "The accumulated time should consume the buffered press and release on separate ticks.");
    Assert(engine.State.Ball.PossessorId is null, "The preserved quick tap should execute a pass.");
    Assert(inputBuffer.PendingActionTransitions == 0, "Both buffered transitions should be consumed.");
}

static void FrameShowsEachTickToWatcher()
{
    var engine = MatchEngine.CreateDefault();
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var seen = new List<long>();
    var first = engine.State.Tick;
    var ticks = engine.Step(engine.Tuning.TickSeconds * 3.5f, new PlayerInputBuffer(), computers, match => seen.Add(match.Tick));
    Assert(
        ticks == 3 && seen.SequenceEqual([first + 1, first + 2, first + 3]),
        $"Each tick of the frame should be shown once, in order (saw {string.Join(", ", seen)} for {ticks} ticks).");
}

static void ActionFeedbackEventsAreExactlyOnce()
{
    var engine = MatchEngine.CreateDefault();

    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), engine.Tuning.TapPassMaxTicks - 1);
    engine.StepTick(PlayerInput.Empty);
    StepMany(engine, PlayerInput.Empty, 4);

    var actionEvents = engine.State.FeedbackEvents
        .Where(feedbackEvent => feedbackEvent.Type == GameplayFeedbackType.ActionAccepted)
        .ToArray();
    var contactEvents = engine.State.FeedbackEvents
        .Where(feedbackEvent => feedbackEvent.Type == GameplayFeedbackType.PassContact)
        .ToArray();

    Assert(actionEvents.Length == 1, "One physical press should emit one accepted-intent event.");
    Assert(contactEvents.Length == 1, "One pass should emit one authoritative contact event.");
    Assert(actionEvents[0].Sequence < contactEvents[0].Sequence, "Intent acknowledgement should precede contact.");
    Assert(contactEvents[0].Tick > actionEvents[0].Tick, "A tap-pass contact should occur on the later release tick.");
}

static void FeedbackRoutesOnlyToLocalTeam()
{
    var localTeamEvent = new GameplayFeedbackEvent(
        Sequence: 1,
        Tick: 1,
        Type: GameplayFeedbackType.PassContact,
        PlayerId: 1,
        Team: TeamSide.Home,
        Position: Vector2.Zero,
        Direction: Vector2.UnitX,
        Intensity: 1f);
    var opponentEvent = localTeamEvent with { Sequence = 2, Team = TeamSide.Away };
    var globalEvent = localTeamEvent with { Sequence = 3, Team = null };

    Assert(
        GameplayFeedbackRouting.IsRelevantToTeam(localTeamEvent, TeamSide.Home),
        "A local-team event should reach local feedback.");
    Assert(
        !GameplayFeedbackRouting.IsRelevantToTeam(opponentEvent, TeamSide.Home),
        "An opponent event should not reach local feedback.");
    Assert(
        GameplayFeedbackRouting.IsRelevantToTeam(globalEvent, TeamSide.Home),
        "A teamless match event should reach local feedback.");
}

static void FeedbackStereoPanFollowsEventDirection()
{
    var rightEvent = new GameplayFeedbackEvent(
        Sequence: 1,
        Tick: 1,
        Type: GameplayFeedbackType.PassContact,
        PlayerId: 1,
        Team: TeamSide.Home,
        Position: Vector2.Zero,
        Direction: Vector2.UnitX,
        Intensity: 1f);
    var leftEvent = rightEvent with { Sequence = 2, Direction = -Vector2.UnitX };
    var centeredEvent = rightEvent with { Sequence = 3, Direction = Vector2.Zero };

    Assert(Near(GameplayFeedbackRouting.GetStereoPan(rightEvent), 1f), "Rightward feedback should pan right.");
    Assert(Near(GameplayFeedbackRouting.GetStereoPan(leftEvent), -1f), "Leftward feedback should pan left.");
    Assert(Near(GameplayFeedbackRouting.GetStereoPan(centeredEvent), 0f), "Directionless feedback should stay centered.");
}

static void RenderSnapshotPresentsCurrentActionIntent()
{
    var engine = MatchEngine.CreateDefault();

    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    var renderPlayer = engine.GetRenderSnapshot().ActivePlayer;

    Assert(engine.RenderAlpha == 0f, "A direct fixed tick should leave render alpha at zero.");
    Assert(renderPlayer.ActionCharge01 > 0f, "Current action intent should be visible without waiting for interpolation alpha.");
}

static void RenderSnapshotPresentsContactPose()
{
    var engine = MatchEngine.CreateDefault();

    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    engine.StepTick(PlayerInput.Empty);
    var renderPlayer = engine.GetRenderSnapshot().Players.Single(player => player.Id == 1);

    Assert(engine.RenderAlpha == 0f, "A direct fixed tick should leave render alpha at zero.");
    Assert(renderPlayer.KickAnimation01 == 1f, "The contact pose should appear on the same tick as ball launch.");
    Assert(
        engine.CurrentSnapshot.FeedbackEvents.Any(feedbackEvent => feedbackEvent.Type == GameplayFeedbackType.PassContact),
        "The contact snapshot should carry the matching pass feedback event.");
}

static void ComputerPlayerSkipsUnavailableInstructionsAndBreaksTies()
{
    var context = CreatePlayerDecisionContext();
    var firstTiedCandidate = new PlayerInstructionCandidate(
        PlayerInstructionKind.MaintainPosition,
        PlayerInstructionPriorityBand.TacticalOpportunity,
        0.6f,
        PlayerInput.Empty);
    var secondTiedCandidate = new PlayerInstructionCandidate(
        PlayerInstructionKind.RecoverLooseBall,
        PlayerInstructionPriorityBand.TacticalOpportunity,
        0.6f,
        new PlayerInput(Vector2.UnitX, ActionDown: false));
    var lowerBandCandidate = new PlayerInstructionCandidate(
        PlayerInstructionKind.RecoverLooseBall,
        PlayerInstructionPriorityBand.Shape,
        100f,
        new PlayerInput(Vector2.UnitY, ActionDown: false));
    var brain = new ComputerPlayerBrain(new IPlayerInstruction[]
    {
        new StubPlayerInstruction(candidate: null),
        new StubPlayerInstruction(firstTiedCandidate),
        new StubPlayerInstruction(secondTiedCandidate),
        new StubPlayerInstruction(lowerBandCandidate)
    });

    var decision = brain.Decide(context);

    Assert(
        decision.Kind == PlayerInstructionKind.MaintainPosition,
        "Unavailable instructions should be skipped, priority bands should outrank scores, and exact ties should keep registration order.");
    Assert(decision.Input == PlayerInput.Empty, "The selected instruction should emit its normal PlayerInput.");
}

static void TacticalPrioritiesChangeInstructionSelection()
{
    var context = CreatePlayerDecisionContext();
    var maintain = new PlayerInstructionCandidate(
        PlayerInstructionKind.MaintainPosition,
        PlayerInstructionPriorityBand.TacticalOpportunity,
        0.7f,
        PlayerInput.Empty);
    var recover = new PlayerInstructionCandidate(
        PlayerInstructionKind.RecoverLooseBall,
        PlayerInstructionPriorityBand.TacticalOpportunity,
        0.5f,
        new PlayerInput(Vector2.UnitX, ActionDown: false));
    var brain = new ComputerPlayerBrain(new IPlayerInstruction[]
    {
        new StubPlayerInstruction(maintain),
        new StubPlayerInstruction(recover)
    });

    var neutralDecision = brain.Decide(context);
    var aggressivePriorities = new TacticalPriorities(
        new Dictionary<PlayerInstructionKind, float>
        {
            [PlayerInstructionKind.RecoverLooseBall] = 0.4f
        });
    var aggressiveDecision = brain.Decide(context, aggressivePriorities);

    Assert(
        neutralDecision.Kind == PlayerInstructionKind.MaintainPosition,
        "Neutral tactics should retain the instruction with the strongest situational score.");
    Assert(
        aggressiveDecision.Kind == PlayerInstructionKind.RecoverLooseBall,
        "A tactical modifier should change selection between instructions in the same priority band.");
    Assert(
        aggressiveDecision.Input.Move == Vector2.UnitX,
        "Changing tactical priorities must select a different normal input without changing player physics.");
}

static void ClosestTeammateRecognizesAndPursuesLooseBall()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    var outfielders = engine.State.Players
        .Where(player => player.Team == TeamSide.Home && player.Role == PlayerRole.Outfield)
        .OrderBy(player => player.Id)
        .ToArray();
    outfielders[0].Position = Vector2.Zero;
    outfielders[1].Position = new Vector2(12f, 4f);
    outfielders[2].Position = new Vector2(14f, -4f);
    engine.State.Ball.Position = new Vector2(3f, 0f);
    var snapshot = MatchSnapshot.FromState(engine.State);
    var brain = ComputerPlayerBrain.CreateDefault();

    var closestDecision = brain.Decide(new PlayerDecisionContext(snapshot, outfielders[0].Id));
    var fartherDecision = brain.Decide(new PlayerDecisionContext(snapshot, outfielders[1].Id));

    Assert(
        closestDecision.Kind == PlayerInstructionKind.RecoverLooseBall,
        "The closest eligible teammate should recognize the loose-ball recovery pattern.");
    Assert(
        Vector2.Distance(closestDecision.Input.Move, Vector2.UnitX) < 0.0001f,
        "The recovery instruction should emit normalized movement toward the ball.");
    Assert(!closestDecision.Input.ActionDown, "Recovering a loose ball should not press the action button.");
    Assert(
        fartherDecision.Kind != PlayerInstructionKind.RecoverLooseBall,
        "A farther teammate should fall back to shape instead of duplicating loose-ball recovery.");
}

static void BallCarrierSelectsSafeSpaceAndClearPassingLane()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    var possessor = engine.State.Players.Single(player => player.Id == 4);
    var blockedReceiver = engine.State.Players.Single(player => player.Id == 6);
    possessor.Position = new Vector2(8f, 0f);
    possessor.Facing = Azimuth.West;
    blockedReceiver.Position = Vector2.Zero;
    engine.State.Players.Single(player => player.Id == 5).Position = new Vector2(1f, -6f);
    engine.State.Players.Single(player => player.Id == 10).Position = new Vector2(3f, 7f);
    var blocker = engine.State.Players.Single(player => player.Id == 1);
    blocker.Position = new Vector2(4f, 0f);
    foreach (var opponent in engine.State.Players.Where(player =>
        player.Team == TeamSide.Home && player.Id != blocker.Id))
    {
        opponent.Position = new Vector2(-18f, opponent.Id % 2 == 0 ? -8f : 8f);
    }

    GivePossession(engine, possessor);
    var snapshot = MatchSnapshot.FromState(engine.State);
    var context = new PlayerDecisionContext(snapshot, possessor.Id);
    var pattern = new SafePossessionPattern();

    Assert(
        pattern.TryRecognize(context, out var opportunity),
        "An outfield ball carrier should recognize its possession options.");
    Assert(
        opportunity.CarryDirection.LengthSquared() > 0.99f,
        "The carrier should select a normalized direction into safer nearby space.");
    Assert(opportunity.PassTargetId is not null, "A clear teammate should be recognized as a passing outlet.");
    Assert(
        opportunity.PassTargetId != blockedReceiver.Id,
        "A teammate behind an opponent on the passing lane must not be selected.");

    var instruction = new RetainPossessionInstruction(pattern);
    PlayerInstructionCandidate? press = null;
    for (var tick = 0; tick < 60 && press?.Input.ActionDown != true; tick++)
    {
        press = instruction.Evaluate(context);
    }

    var pressedCandidate = press
        ?? throw new InvalidOperationException("The possession instruction did not select a safe pass in time.");
    Assert(pressedCandidate.Kind == PlayerInstructionKind.RetainPossession, "The possessor should use its dedicated possession instruction.");
    Assert(pressedCandidate.Input.ActionDown, "A safe pass should begin with a normal action-button press.");
    var releaseCandidate = instruction.Evaluate(context)
        ?? throw new InvalidOperationException("The possession instruction did not finish its pass input.");
    Assert(!releaseCandidate.Input.ActionDown, "The following tick should release the button and commit a tap pass.");
    Assert(
        Vector2.Distance(pressedCandidate.Input.Move, releaseCandidate.Input.Move) < 0.0001f,
        "The press and release should keep the same intended passing direction.");

    var markers = engine.State.Players
        .Where(player => player.Team == TeamSide.Home)
        .OrderBy(player => player.Id)
        .ToArray();
    var receivers = engine.State.Players
        .Where(player => player.Team == TeamSide.Away && player.Role == PlayerRole.Outfield && player.Id != possessor.Id)
        .OrderBy(player => player.Id)
        .ToArray();
    for (var index = 0; index < receivers.Length; index++)
    {
        markers[index].Position = receivers[index].Position;
    }

    Assert(
        pattern.TryRecognize(
            new PlayerDecisionContext(MatchSnapshot.FromState(engine.State), possessor.Id),
            out var closedOpportunity),
        "The carrier should still recognize carry space when passing outlets close.");
    Assert(closedOpportunity.PassTargetId is null, "The carrier should keep the ball rather than force a marked pass.");
}

static void LiveAwayAiCarriesAndCirculatesPossession()
{
    var setup = MatchEngine.CreateDefault();
    ClearPossession(setup);
    var carrier = setup.State.Players.Single(player => player.Id == 4);
    carrier.Position = new Vector2(8f, 0f);
    carrier.Facing = Azimuth.West;
    setup.State.Players.Single(player => player.Id == 5).Position = new Vector2(1f, -5f);
    setup.State.Players.Single(player => player.Id == 6).Position = new Vector2(1f, 5f);
    setup.State.Players.Single(player => player.Id == 10).Position = new Vector2(0f, 0f);
    foreach (var opponent in setup.State.Players.Where(player => player.Team == TeamSide.Home))
    {
        opponent.Position = new Vector2(-18f, Math.Clamp(opponent.Position.Y, -8f, 8f));
    }

    GivePossession(setup, carrier);
    var engine = new MatchEngine(setup.State, setup.Tuning);
    var computerPlayers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var carrierStart = carrier.Position;
    var passOccurred = false;
    var teammateReceived = false;

    for (var tick = 0; tick < 120 && !teammateReceived; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computerPlayers);
        if (tick == 0)
        {
            Assert(
                computerPlayers.LastDecisions[carrier.Id].Kind == PlayerInstructionKind.RetainPossession,
                "The live opposing ball carrier should select possession play instead of standing still.");
        }

        passOccurred |= engine.State.FeedbackEvents.Any(feedbackEvent =>
            feedbackEvent.Type == GameplayFeedbackType.PassContact
            && feedbackEvent.Team == TeamSide.Away);
        teammateReceived |= passOccurred && engine.State.Players.Any(player =>
            player.Team == TeamSide.Away
            && player.Id != carrier.Id
            && player.HasPossession);
    }

    Assert(
        Vector2.Distance(carrier.Position, carrierStart) > 1f,
        "The AI carrier should advance into safer space before releasing the ball.");
    Assert(passOccurred, "The AI carrier should execute a real pass through the match action system.");
    Assert(teammateReceived, "A teammate should collect the pass so Away retains possession.");
    engine.StepTick(PlayerInput.Empty, computerPlayers);
    Assert(
        engine.State.ActivePlayer.Team == TeamSide.Home
            && engine.State.ActivePlayer.Role == PlayerRole.Outfield,
        "Opponent circulation should keep control on a selected user-team defender.");
    Assert(
        !computerPlayers.LastDecisions.ContainsKey(engine.State.ActivePlayerId),
        "The currently selected defender must remain reserved for human input.");
}

static void TeamShapeFollowsActiveTeammate()
{
    var engine = MatchEngine.CreateDefault();
    var activePlayer = engine.State.ActivePlayer;
    var leftAla = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.FutsalRole == FutsalOutfieldRole.LeftAla);
    var rightAla = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.FutsalRole == FutsalOutfieldRole.RightAla);
    activePlayer.Position += new Vector2(4f, 4f);
    var snapshot = MatchSnapshot.FromState(engine.State);
    var pattern = new FutsalTeamShapePattern();

    Assert(
        pattern.TryRecognize(new PlayerDecisionContext(snapshot, leftAla.Id), out var leftTarget),
        "The left ala should recognize its shifted shape target.");
    Assert(
        pattern.TryRecognize(new PlayerDecisionContext(snapshot, rightAla.Id), out var rightTarget),
        "The right ala should recognize its shifted shape target.");
    Assert(leftTarget.Target.X > leftAla.Position.X, "The left ala should advance when the fixo advances.");
    Assert(leftTarget.Target.Y > leftAla.Position.Y, "The left ala should slide laterally with the active teammate.");
    Assert(rightTarget.Target.Y > leftTarget.Target.Y, "The two alas should preserve distinct sides of the shape.");

    var shapeDecision = new MaintainTeamShapeInstruction(new FutsalTeamShapePattern()).Evaluate(
        new PlayerDecisionContext(snapshot, leftAla.Id));
    Assert(
        shapeDecision?.Kind == PlayerInstructionKind.MaintainTeamShape,
        "Shape should provide normal fallback movement while the ball is possessed.");

    ClearPossession(engine);
    engine.State.Ball.Position = leftAla.Position + Vector2.UnitX;
    var looseBallDecision = ComputerPlayerBrain.CreateDefault().Decide(
        new PlayerDecisionContext(MatchSnapshot.FromState(engine.State), leftAla.Id));
    Assert(
        looseBallDecision.Kind == PlayerInstructionKind.RecoverLooseBall,
        "Urgent loose-ball recovery should override the lower shape band.");
}

static void OffBallTeammateChoosesOpenPassingPosition()
{
    var engine = MatchEngine.CreateDefault();
    var possessor = engine.State.ActivePlayer;
    var leftAla = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.FutsalRole == FutsalOutfieldRole.LeftAla);
    var rightAla = engine.State.Players.Single(player =>
        player.Team == TeamSide.Home && player.FutsalRole == FutsalOutfieldRole.RightAla);
    possessor.Position = Vector2.Zero;
    leftAla.Position = new Vector2(-8f, -8f);
    rightAla.Position = new Vector2(-8f, 8f);
    var blockedTarget = new Vector2(1f, -5f);
    var blocker = engine.State.Players.Single(player => player.Id == 4);
    blocker.Position = blockedTarget;
    foreach (var opponent in engine.State.Players.Where(player =>
        player.Team == TeamSide.Away && player.Id != blocker.Id))
    {
        opponent.Position = new Vector2(16f, opponent.Id % 2 == 0 ? -8f : 8f);
    }

    var snapshot = MatchSnapshot.FromState(engine.State);
    var pattern = new OpenPassingOptionPattern();

    Assert(
        pattern.TryRecognize(new PlayerDecisionContext(snapshot, leftAla.Id), out var leftOpportunity),
        "A non-possessing teammate should recognize a passing-support opportunity.");
    Assert(
        Vector2.Distance(leftOpportunity.Target, blockedTarget) > 0.5f,
        "A marked role target should lose to a clearer nearby support point.");
    Assert(
        leftOpportunity.OpponentClearance > 0.5f,
        "The selected support point should provide meaningful separation from the marker.");
    Assert(
        pattern.TryRecognize(new PlayerDecisionContext(snapshot, rightAla.Id), out var rightOpportunity),
        "The second ala should independently recognize its own support point.");
    Assert(
        leftOpportunity.Target.Y < rightOpportunity.Target.Y,
        "Role-relative support targets should keep the two alas on distinct sides.");
    Assert(
        !pattern.TryRecognize(new PlayerDecisionContext(snapshot, possessor.Id), out _),
        "The player in possession must not execute an off-ball support instruction.");

    var decision = ComputerPlayerBrain.CreateDefault().Decide(
        new PlayerDecisionContext(snapshot, leftAla.Id));
    Assert(decision.Kind == PlayerInstructionKind.OfferSafePass, "Pass support should outrank passive shape maintenance.");
    Assert(decision.Input.Move.LengthSquared() > 0.9f, "The instruction should emit normal movement toward the open point.");

    ClearPossession(engine);
    engine.State.Ball.Position = leftAla.Position + Vector2.UnitX;
    var recoveryDecision = ComputerPlayerBrain.CreateDefault().Decide(
        new PlayerDecisionContext(MatchSnapshot.FromState(engine.State), leftAla.Id));
    Assert(
        recoveryDecision.Kind == PlayerInstructionKind.RecoverLooseBall,
        "Urgent loose-ball recovery should continue to outrank pass support.");
}

static void LiveHomeAiTeammatesMoveToPassingOptions()
{
    var engine = MatchEngine.CreateDefault(opponentMovementEnabled: false);
    var computerPlayers = ComputerPlayerController.CreateForTeam(
        engine.CurrentSnapshot,
        engine.UserControlledTeam!.Value);
    var teammates = engine.State.Players
        .Where(player => player.Team == TeamSide.Home
            && player.Role == PlayerRole.Outfield
            && player.Id != engine.State.ActivePlayerId)
        .OrderBy(player => player.Id)
        .ToArray();
    var positionsBefore = teammates.ToDictionary(player => player.Id, player => player.Position);

    engine.StepTick(PlayerInput.Empty, computerPlayers);

    Assert(
        teammates.All(player => computerPlayers.LastDecisions[player.Id].Kind == PlayerInstructionKind.OfferSafePass),
        "Every available home outfielder should independently select pass-support movement.");
    Assert(
        teammates.All(player => Vector2.Distance(player.Position, positionsBefore[player.Id]) > 0f),
        "The live control frame should move every off-ball teammate toward its selected support point.");
}

static void DefendersMarkDistinctOpponentsFromCompactGoalSidePositions()
{
    var engine = MatchEngine.CreateDefault();
    var snapshot = MatchSnapshot.FromState(engine.State);
    var defenders = snapshot.Players
        .Where(player => player.Team == TeamSide.Away && player.Role == PlayerRole.Outfield)
        .OrderBy(player => player.Id)
        .ToArray();
    var decisions = defenders.ToDictionary(
        defender => defender.Id,
        defender => ComputerPlayerBrain.CreateDefault().Decide(
            new PlayerDecisionContext(snapshot, defender.Id)));
    Assert(
        decisions.Values.Count(decision => decision.Kind == PlayerInstructionKind.PressureBallCarrier) == 1,
        "One away defender should apply direct pressure to the home carrier.");
    Assert(
        decisions.Values.Count(decision => decision.Kind == PlayerInstructionKind.CoverBallCarrier) == 1,
        "One away defender should protect the space behind the presser.");
    Assert(
        decisions.Values.Count(decision => decision.Kind == PlayerInstructionKind.MarkOpponent) == 2,
        "The two remaining away defenders should retain distinct marks.");

    var pattern = new StructuredMarkingPattern();
    var opportunities = defenders
        .Where(defender => decisions[defender.Id].Kind == PlayerInstructionKind.MarkOpponent)
        .Select(defender =>
        {
            Assert(
                pattern.TryRecognize(new PlayerDecisionContext(snapshot, defender.Id), out var opportunity),
                $"Away defender {defender.Id} should recognize a marking assignment.");
            return (Defender: defender, Opportunity: opportunity);
        })
        .ToArray();

    Assert(
        opportunities.Select(item => item.Opportunity.MarkedOpponentId).Distinct().Count() == opportunities.Length,
        "Every dedicated marker should receive a distinct opposing outfielder.");
    foreach (var (defender, opportunity) in opportunities)
    {
        var markedOpponent = snapshot.Players.Single(player => player.Id == opportunity.MarkedOpponentId);
        Assert(
            opportunity.Target.X > markedOpponent.Position.X,
            $"Away defender {defender.Id} should remain goal-side of marked opponent {markedOpponent.Id}.");
        Assert(
            Vector2.Distance(opportunity.Target, opportunity.StructuralAnchor)
                < Vector2.Distance(opportunity.GoalSidePoint, opportunity.StructuralAnchor),
            "The final marking target should retain measurable influence from the compact role anchor.");
        Assert(
            Vector2.Distance(opportunity.Target, markedOpponent.Position) > 0.5f,
            "Structured marking should not collapse directly onto the opponent's position.");
    }

    var homeDefender = snapshot.Players.Single(player =>
        player.Team == TeamSide.Home && player.FutsalRole == FutsalOutfieldRole.LeftAla);
    Assert(
        !pattern.TryRecognize(new PlayerDecisionContext(snapshot, homeDefender.Id), out _),
        "A team in possession should offer passing options rather than run its defensive marking instruction.");

    ClearPossession(engine);
    var awayPossessor = engine.State.Players.Single(player => player.Id == 4);
    GivePossession(engine, awayPossessor);
    var reverseSnapshot = MatchSnapshot.FromState(engine.State);
    var homeDefenders = reverseSnapshot.Players
        .Where(player => player.Team == TeamSide.Home && player.Role == PlayerRole.Outfield)
        .OrderBy(player => player.Id)
        .ToArray();
    var homeDecisions = homeDefenders.ToDictionary(
        defender => defender.Id,
        defender => ComputerPlayerBrain.CreateDefault().Decide(
            new PlayerDecisionContext(reverseSnapshot, defender.Id)));
    Assert(
        homeDecisions[reverseSnapshot.ActivePlayerId].Kind == PlayerInstructionKind.PressureBallCarrier,
        "The selected home defender should recognize that the user is responsible for pressure.");
    Assert(
        homeDecisions.Values.Count(decision => decision.Kind == PlayerInstructionKind.CoverBallCarrier) == 1,
        "A home teammate should cover behind the user-controlled presser.");
    var homeMarker = homeDefenders.First(defender =>
        homeDecisions[defender.Id].Kind == PlayerInstructionKind.MarkOpponent);
    Assert(
        pattern.TryRecognize(new PlayerDecisionContext(reverseSnapshot, homeMarker.Id), out var homeOpportunity),
        "Home markers should use the same goal-side structure when Away possesses the ball.");
    var homeMarkedOpponent = reverseSnapshot.Players.Single(player =>
        player.Id == homeOpportunity.MarkedOpponentId);
    Assert(
        homeOpportunity.Target.X < homeMarkedOpponent.Position.X,
        "A home defender should remain goal-side toward the left goal.");
}

static void LiveTwoTeamAiCombinesPassSupportAndDefensiveMarking()
{
    var engine = MatchEngine.CreateDefault();
    var computerPlayers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var homeAiPlayers = engine.State.Players
        .Where(player => player.Team == TeamSide.Home
            && player.Role == PlayerRole.Outfield
            && player.Id != engine.State.ActivePlayerId)
        .OrderBy(player => player.Id)
        .ToArray();
    var awayPlayers = engine.State.Players
        .Where(player => player.Team == TeamSide.Away && player.Role == PlayerRole.Outfield)
        .OrderBy(player => player.Id)
        .ToArray();
    var awayPositionsBefore = awayPlayers.ToDictionary(player => player.Id, player => player.Position);

    engine.StepTick(PlayerInput.Empty, computerPlayers);

    Assert(
        !computerPlayers.LastDecisions.ContainsKey(engine.State.ActivePlayerId),
        "The active human player must remain excluded from AI evaluation.");
    Assert(
        homeAiPlayers.All(player => computerPlayers.LastDecisions[player.Id].Kind == PlayerInstructionKind.OfferSafePass),
        "Home off-ball teammates should continue to make themselves available for a pass.");
    Assert(
        awayPlayers.Count(player =>
            computerPlayers.LastDecisions[player.Id].Kind == PlayerInstructionKind.PressureBallCarrier) == 1,
        "One away outfielder should pressure the home ball carrier.");
    Assert(
        awayPlayers.Count(player =>
            computerPlayers.LastDecisions[player.Id].Kind == PlayerInstructionKind.CoverBallCarrier) == 1,
        "One away outfielder should cover the direct presser.");
    Assert(
        awayPlayers.Count(player =>
            computerPlayers.LastDecisions[player.Id].Kind == PlayerInstructionKind.MarkOpponent) == 2,
        "The remaining away outfielders should preserve distinct structured marks.");
    Assert(
        awayPlayers.All(player => Vector2.Distance(player.Position, awayPositionsBefore[player.Id]) > 0f),
        "Reactivated away players should move toward their individual marking targets.");
}

static void OpponentPossessionSelectsActiveDefenderWithAiCover()
{
    var setup = MatchEngine.CreateDefault();
    ClearPossession(setup);
    var previousActive = setup.State.ActivePlayer;
    var expectedDefender = setup.State.Players.Single(player => player.Id == 9);
    var carrier = setup.State.Players.Single(player => player.Id == 4);
    previousActive.Position = new Vector2(-16f, 0f);
    setup.State.Players.Single(player => player.Id == 2).Position = new Vector2(4f, -5f);
    setup.State.Players.Single(player => player.Id == 3).Position = new Vector2(0f, 6f);
    expectedDefender.Position = new Vector2(5f, 0f);
    carrier.Position = new Vector2(10f, 0f);
    carrier.Facing = Azimuth.West;
    GivePossession(setup, carrier);

    var engine = new MatchEngine(setup.State, setup.Tuning);
    Assert(
        engine.State.ActivePlayerId == expectedDefender.Id,
        "Loading an opponent-possession state should select the best goal-side home defender.");

    var computerPlayers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var homeAiPlayers = engine.State.Players
        .Where(player => player.Team == TeamSide.Home
            && player.Role == PlayerRole.Outfield
            && player.Id != engine.State.ActivePlayerId)
        .OrderBy(player => player.Id)
        .ToArray();
    var positionsBefore = homeAiPlayers.ToDictionary(player => player.Id, player => player.Position);

    engine.StepTick(PlayerInput.Empty, computerPlayers);

    Assert(
        !computerPlayers.LastDecisions.ContainsKey(expectedDefender.Id),
        "The selected defender should remain reserved for the human controller.");
    Assert(
        homeAiPlayers.Count(player =>
            computerPlayers.LastDecisions[player.Id].Kind == PlayerInstructionKind.CoverBallCarrier) == 1,
        "Exactly one home AI teammate should cover behind the selected presser.");
    Assert(
        homeAiPlayers.Count(player =>
            computerPlayers.LastDecisions[player.Id].Kind == PlayerInstructionKind.MarkOpponent) == 2,
        "The other two home AI teammates should retain distinct marks.");
    Assert(
        homeAiPlayers.All(player => Vector2.Distance(player.Position, positionsBefore[player.Id]) > 0f),
        "Every non-active home outfielder should visibly move in its defensive duty.");

    var selectedPosition = expectedDefender.Position;
    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false), computerPlayers);
    Assert(
        expectedDefender.Position.Y > selectedPosition.Y,
        "The automatically selected defender should respond to human movement immediately.");
}

static void ControlFrameMovesMultipleOutfielders()
{
    var engine = MatchEngine.CreateDefault();
    var homePlayer = engine.State.Players.Single(player => player.Id == 1);
    var awayPlayer = engine.State.Players.Single(player => player.Id == 4);
    var stationaryPlayer = engine.State.Players.Single(player => player.Id == 2);
    var homePositionBefore = homePlayer.Position;
    var awayPositionBefore = awayPlayer.Position;
    var stationaryPositionBefore = stationaryPlayer.Position;
    var frame = new PlayerControlFrame(new Dictionary<int, PlayerInput>
    {
        [homePlayer.Id] = new PlayerInput(Vector2.UnitX, ActionDown: false),
        [awayPlayer.Id] = new PlayerInput(-Vector2.UnitX, ActionDown: false)
    });

    engine.StepTick(frame);

    Assert(homePlayer.Position.X > homePositionBefore.X, "The home player should consume its frame input.");
    Assert(awayPlayer.Position.X < awayPositionBefore.X, "The away player should move during the same tick.");
    Assert(
        Vector2.Distance(stationaryPlayer.Position, stationaryPositionBefore) < 0.0001f,
        "A player omitted from the frame should not be moved by the compatibility layer.");
}

static void ControlFrameTracksIndependentActionEdges()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    var firstPlayer = engine.State.Players.Single(player => player.Id == 1);
    var secondPlayer = engine.State.Players.Single(player => player.Id == 4);

    engine.StepTick(new PlayerControlFrame(new Dictionary<int, PlayerInput>
    {
        [firstPlayer.Id] = new PlayerInput(Vector2.UnitX, ActionDown: true),
        [secondPlayer.Id] = PlayerInput.Empty
    }));

    Assert(firstPlayer.IsSliding, "The first player's independent press edge should start a slide.");
    Assert(!secondPlayer.IsSliding, "Neutral input must not start the second player's slide.");

    engine.StepTick(new PlayerControlFrame(new Dictionary<int, PlayerInput>
    {
        [firstPlayer.Id] = new PlayerInput(Vector2.UnitX, ActionDown: true),
        [secondPlayer.Id] = new PlayerInput(-Vector2.UnitX, ActionDown: true)
    }));

    Assert(
        secondPlayer.IsSliding,
        "The second player's later press must remain an edge even while the first player holds action.");
}

static void LiveComputerControllerPreservesHumanInputAndMovesAi()
{
    var setupEngine = MatchEngine.CreateDefault();
    ClearPossession(setupEngine);
    var humanPlayer = setupEngine.State.Players.Single(player => player.Id == 1);
    var homeAiPlayer = setupEngine.State.Players.Single(player => player.Id == 2);
    var otherHomePlayer = setupEngine.State.Players.Single(player => player.Id == 3);
    var awayAiPlayer = setupEngine.State.Players.Single(player => player.Id == 4);
    var otherAwayPlayers = setupEngine.State.Players
        .Where(player => player.Team == TeamSide.Away && player.Id != awayAiPlayer.Id && player.Role == PlayerRole.Outfield)
        .ToArray();
    humanPlayer.Position = new Vector2(-15f, 0f);
    homeAiPlayer.Position = new Vector2(-8f, 0f);
    otherHomePlayer.Position = new Vector2(-16f, 0f);
    setupEngine.State.Players.Single(player => player.Id == 9).Position = new Vector2(-17f, 0f);
    awayAiPlayer.Position = new Vector2(8f, 0f);
    foreach (var player in otherAwayPlayers)
    {
        player.Position = new Vector2(16f + player.Id * 0.1f, player.Position.Y);
    }

    setupEngine.State.Ball.Position = Vector2.Zero;
    var engine = new MatchEngine(setupEngine.State, setupEngine.Tuning);
    var computerPlayers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var humanPositionBefore = humanPlayer.Position;
    var homeAiPositionBefore = homeAiPlayer.Position;
    var awayAiPositionBefore = awayAiPlayer.Position;

    engine.StepTick(new PlayerInput(Vector2.UnitY, ActionDown: false), computerPlayers);

    Assert(humanPlayer.Position.Y > humanPositionBefore.Y, "The assigned human input should be preserved.");
    Assert(
        MathF.Abs(humanPlayer.Position.X - humanPositionBefore.X) < 0.0001f,
        "AI must not overwrite the assigned human player's direction.");
    Assert(homeAiPlayer.Position.X > homeAiPositionBefore.X, "The closest home AI should pursue the loose ball.");
    Assert(awayAiPlayer.Position.X < awayAiPositionBefore.X, "The closest away AI should decide independently.");
    Assert(
        !computerPlayers.LastDecisions.ContainsKey(humanPlayer.Id),
        "An assigned human slot must not be evaluated as a computer player.");
    Assert(
        computerPlayers.LastDecisions[homeAiPlayer.Id].Kind == PlayerInstructionKind.RecoverLooseBall,
        "The live controller should expose the AI instruction selected for inspection.");
}

static void TeamScopedAiMovesTeammatesWhileOpponentsRemainStill()
{
    var setupEngine = MatchEngine.CreateDefault(opponentMovementEnabled: false);
    ClearPossession(setupEngine);
    var humanPlayer = setupEngine.State.Players.Single(player => player.Id == 1);
    var homeAiPlayer = setupEngine.State.Players.Single(player => player.Id == 2);
    var awayOutfielder = setupEngine.State.Players.Single(player => player.Id == 4);
    var awayGoalkeeper = setupEngine.State.Players.Single(player =>
        player.Team == TeamSide.Away && player.Role == PlayerRole.Goalkeeper);
    humanPlayer.Position = new Vector2(-15f, 0f);
    homeAiPlayer.Position = new Vector2(-8f, 0f);
    setupEngine.State.Players.Single(player => player.Id == 3).Position = new Vector2(-16f, 4f);
    setupEngine.State.Players.Single(player => player.Id == 9).Position = new Vector2(-16f, -4f);
    setupEngine.State.Ball.Position = Vector2.Zero;
    var engine = new MatchEngine(
        setupEngine.State,
        setupEngine.Tuning,
        opponentMovementEnabled: false);
    var computerPlayers = ComputerPlayerController.CreateForTeam(
        engine.CurrentSnapshot,
        engine.UserControlledTeam!.Value);
    var homeAiPositionBefore = homeAiPlayer.Position;
    var awayOutfielderPositionBefore = awayOutfielder.Position;
    var awayGoalkeeperPositionBefore = awayGoalkeeper.Position;

    var frame = computerPlayers.CreateControlFrame(
        engine.CurrentSnapshot,
        new Dictionary<int, PlayerInput>
        {
            [humanPlayer.Id] = new PlayerInput(Vector2.UnitY, ActionDown: false),
            [awayOutfielder.Id] = new PlayerInput(-Vector2.UnitX, ActionDown: false)
        });
    engine.StepTick(frame);

    Assert(homeAiPlayer.Position.X > homeAiPositionBefore.X, "The closest home AI should pursue the loose ball.");
    Assert(
        awayOutfielder.Position == awayOutfielderPositionBefore,
        "Disabled opponent movement must ignore even an accidentally assigned away input.");
    Assert(
        awayGoalkeeper.Position == awayGoalkeeperPositionBefore,
        "Disabling opponent movement must also freeze the away goalkeeper.");
    Assert(
        computerPlayers.LastDecisions.Keys.All(playerId =>
            engine.State.Players.Single(player => player.Id == playerId).Team == TeamSide.Home),
        "Only home-team brains should be evaluated in the temporary teammate test mode.");
}

static PlayerDecisionContext CreatePlayerDecisionContext()
{
    var engine = MatchEngine.CreateDefault();
    return new PlayerDecisionContext(engine.CurrentSnapshot, engine.State.ActivePlayerId);
}

static MatchEngine CreateMovementEngine()
{
    var tuning = PhysicsTuning.Default;
    var player = new PlayerState(1, "Movement Test Runner", TeamSide.Home, Vector2.Zero)
    {
        Facing = Azimuth.East,
        Attributes = PlayerAttributes.DefaultOutfield,
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };
    var ball = new BallState
    {
        Position = new Vector2(15f, 8f),
        Radius = tuning.BallRadius
    };

    return new MatchEngine(
        new MatchState(FieldDimensions.Default, new[] { player }, ball, activePlayerId: player.Id),
        tuning);
}

static void MoveOtherHomeOutfieldersBehindPasser(MatchEngine engine, int intendedTargetId)
{
    var passer = engine.State.ActivePlayer;
    var index = 0;
    foreach (var teammate in engine.State.Players
                 .Where(player => player.Team == passer.Team
                     && player.Role == PlayerRole.Outfield
                     && player.Id != passer.Id
                     && player.Id != intendedTargetId)
                 .OrderBy(player => player.Id))
    {
        teammate.Position = passer.Position + new Vector2(-8f - index * 2f, index - 1f);
        index++;
    }
}

static void ScriptedMatchWithLiveAiReplaysIdentically()
{
    var first = RunScriptedMatch(ticks: 1200);
    var second = RunScriptedMatch(ticks: 1200);

    Assert(first == second, $"Same inputs should replay to the same state.\nfirst:  {first}\nsecond: {second}");
}

// ponytail: compares two runs in one process, so it catches hidden state and
// randomness but not cross-CPU float drift. Pin a golden fingerprint once CI
// logs show Linux, Windows and macOS agree.
// Two people on Home and nobody else moving. The first has Home's fixo (1), who has the ball; the second the left ala (2).
static (MatchEngine Engine, Action<PlayerInput, PlayerInput> Step) TwoPeopleOnHome()
{
    var engine = MatchEngine.CreateDefault(opponentMovementEnabled: false, userCount: 2);
    var nobodyElse = new ComputerPlayerController([]);
    return (engine, (first, second) => engine.StepTick(engine.CreateControlFrame([first, second], nobodyElse)));
}

static string Users(MatchEngine engine) => string.Join(",", engine.State.UserPlayerIds);

static void PassHandsReceiverToTheOtherPerson()
{
    var (engine, step) = TwoPeopleOnHome();
    var state = engine.State;
    var pass = new PlayerInput(Vector2.Zero, ActionDown: true);
    Assert(Users(engine) == "1,2", $"Test setup: the people should start on 1 and 2, not {Users(engine)}.");

    // Straight ahead is the pivo (9), whom nobody has.
    state.Players.Single(player => player.Id == 2).Position = new Vector2(-12f, -8f);
    state.Players.Single(player => player.Id == 3).Position = new Vector2(-12f, 8f);
    step(pass, PlayerInput.Empty);
    step(PlayerInput.Empty, PlayerInput.Empty);
    Assert(Users(engine) == "1,9", $"The receiver should be the second person's and the passer stay the first's, got {Users(engine)}.");
    Assert(state.ActivePlayerId == 9, "The receiver should lead.");
    for (var tick = 0; tick < 120 && state.Ball.PossessorId != 9; tick++)
    {
        // The second person still steers the way the left ala was going.
        step(PlayerInput.Empty, new PlayerInput(new Vector2(0f, -1f), ActionDown: false));
    }

    Assert(state.Ball.PossessorId == 9 && Users(engine) == "1,9", "The pass should arrive with the second person on the receiver.");

    // And back: the first person gets whoever the second one finds.
    var pivo = state.Players.Single(player => player.Id == 9);
    state.Players.Single(player => player.Id == 1).Position = new Vector2(-18f, 0f);
    state.Players.Single(player => player.Id == 3).Position = pivo.Position + new Vector2(-5f, 0f);
    pivo.Facing = Azimuth.West;
    step(PlayerInput.Empty, pass);
    step(PlayerInput.Empty, PlayerInput.Empty);
    Assert(Users(engine) == "3,9", $"The return pass should hand its receiver to the first person, got {Users(engine)}.");
}

static void PersonWhoHadTheReceiverKeepsTheStick()
{
    // The same pass to the same spot, to a receiver his person already had and to one just handed over.
    foreach (var alreadyHad in new[] { true, false })
    {
        var (engine, step) = TwoPeopleOnHome();
        var state = engine.State;
        var receiver = state.Players.Single(player => player.Id == (alreadyHad ? 2 : 9));
        foreach (var other in state.Players.Where(player => player.Team == TeamSide.Home && player.Id is 2 or 3 or 9))
        {
            other.Position = new Vector2(-14f, other.Id - 5f);
        }

        receiver.Position = new Vector2(-4f, 0f);
        step(new PlayerInput(Vector2.Zero, ActionDown: true), PlayerInput.Empty);
        step(PlayerInput.Empty, PlayerInput.Empty);
        Assert(Users(engine) == $"1,{receiver.Id}", $"Test setup: the pass should be to {receiver.Id}, got {Users(engine)}.");
        for (var tick = 0; tick < 10; tick++)
        {
            step(PlayerInput.Empty, new PlayerInput(new Vector2(0f, 1f), ActionDown: false));
        }

        Assert(
            receiver.Position.Y > 0.1f == alreadyHad,
            $"Already had the receiver: {alreadyHad}. He moved to {receiver.Position}.");
    }
}

static void ButtonHeldThroughRelayIsNotASlide()
{
    // To a receiver with a higher and with a lower id than the passer: they act in that order within a tick.
    foreach (var (passerId, receiverId) in new[] { (1, 9), (9, 1) })
    {
        var engine = MatchEngine.CreateDefault(opponentMovementEnabled: false, userCount: 2);
        var state = engine.State;
        var nobodyElse = new ComputerPlayerController([]);
        var passer = state.Players.Single(player => player.Id == passerId);
        var receiver = state.Players.Single(player => player.Id == receiverId);
        foreach (var bystander in state.Players.Where(player => player.Id is 2 or 3))
        {
            bystander.Position = new Vector2(-16f, bystander.Id * 3f - 8f);
        }

        passer.Position = new Vector2(-10f, 0f);
        receiver.Position = new Vector2(-2f, 0f);
        passer.Facing = Azimuth.East;
        if (passerId != 1)
        {
            GivePossession(engine, passer);
            state.ActivePlayerId = passerId;
        }

        // The second person presses for the player they have and keeps the button down while the pass is played.
        var held = new PlayerInput(Vector2.Zero, ActionDown: true);
        void Step(bool passing, bool holding) => engine.StepTick(engine.CreateControlFrame(
            [passing ? held : PlayerInput.Empty, holding ? held : PlayerInput.Empty], nobodyElse));
        Step(passing: false, holding: true);
        Step(passing: true, holding: true);
        Step(passing: false, holding: true);
        Assert(Users(engine) == $"{passerId},{receiverId}", $"Test setup: expected a relay to {receiverId}, got {Users(engine)}.");
        for (var tick = 0; tick < 5; tick++)
        {
            Step(passing: false, holding: true);
            Assert(!receiver.IsSliding, $"The receiver {receiverId} should not slide for a button pressed for another player.");
        }

        // Let go and pressed again, the button is the receiver's.
        Step(passing: false, holding: false);
        Step(passing: false, holding: true);
        Assert(receiver.IsSliding, $"A fresh press should reach the receiver {receiverId}.");
    }
}

static void HeldButtonWaitsWhenControlMoves(int people)
{
    foreach (var way in new[] { "ball lost", "loose ball won", "goalkeeper catches", "goalkeeper throws" })
    {
        var engine = MatchEngine.CreateDefault(opponentMovementEnabled: false, userCount: people);
        var state = engine.State;
        var nobodyElse = new ComputerPlayerController([]);
        PlayerState Player(int id) => state.Players.Single(player => player.Id == id);
        void Step(bool held) => engine.StepTick(engine.CreateControlFrame(
            [.. Enumerable.Repeat(new PlayerInput(Vector2.Zero, ActionDown: held), people)], nobodyElse));

        // Everyone out of the way but 9 in the middle, with nobody playing him.
        foreach (var other in state.Players.Where(player => !player.IsGoalkeeper && player.Id != 9))
        {
            other.Position = new Vector2(other.Team == TeamSide.Home ? -6f : 15f, other.Id * 2f - 12f + (other.Id > 3 ? 4f : 0f));
        }

        Player(9).Position = new Vector2(-1f, 0f);
        GivePossession(engine, Player(1));
        if (way == "goalkeeper throws")
        {
            ClearPossession(engine);
            state.Ball.Position = Player(7).Position + new Vector2(0.5f, 0f);
            Step(held: false);
            Assert(state.UserOf(7) is not null, "Test setup: a person should have the goalkeeper.");
        }

        var before = state.UserPlayerIds.ToArray();
        // Short of a kick, except for the goalkeeper, whose throw is what moves control.
        for (var tick = 0; tick < (way == "goalkeeper throws" ? engine.Tuning.TapPassMaxTicks + 1 : 2); tick++)
        {
            Step(held: true);
        }

        if (way != "goalkeeper throws")
        {
            ClearPossession(engine);
            state.Ball.Position = way switch
            {
                "ball lost" => Player(10).Position = new Vector2(2f, 0f),
                "loose ball won" => Player(9).Position,
                _ => Player(7).Position + new Vector2(0.5f, 0f)
            };
            state.Ball.Height = 0f;
            Step(held: true);
        }

        var what = $"{way}, {people} playing";
        var moved = Player(state.UserPlayerIds.Single(id => !before.Contains(id)));
        Assert(
            way switch
            {
                "ball lost" => moved.Id == 9 && Player(10).HasPossession,
                "loose ball won" => moved.Id == 9 && moved.HasPossession,
                "goalkeeper catches" => moved.Id == 7 && moved.HasPossession,
                _ => !moved.IsGoalkeeper && !state.Ball.IsPossessed
            },
            $"Test setup, {what}: control went to {moved.Id} and the ball to {state.Ball.PossessorId}.");
        var hadBall = moved.HasPossession;
        for (var tick = 0; tick < engine.Tuning.TapPassMaxTicks + 5; tick++)
        {
            Step(held: true);
            Assert(!moved.IsSliding, $"{what}: {moved.Id} slid for a button pressed for another player.");
            Assert(moved.HasPossession == hadBall, $"{what}: {moved.Id} kicked for a button pressed for another player.");
        }

        if (way == "ball lost")
        {
            // Someone else is now better placed, but control does not move while the button is down.
            var (carrier, spot) = (Player(10), Player(10).Position);
            carrier.Position = Player(3).Position + new Vector2(2f, 0f);
            state.Ball.Position = carrier.Position + carrier.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
            Step(held: true);
            Assert(state.UserOf(3) is null, $"{what}: control moved while the button was held.");
            carrier.Position = spot;
            state.Ball.Position = carrier.Position + carrier.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
        }

        // Letting go of it is not a tap either, and the next press is his.
        Step(held: false);
        Assert(moved.HasPossession == hadBall, $"{what}: {moved.Id} passed when the button was let go.");
        Assert(state.UserOf(moved.Id) is not null, $"{what}: {moved.Id} should still be a person's.");
        for (var tick = 0; tick < (hadBall ? engine.Tuning.TapPassMaxTicks + 1 : 1); tick++)
        {
            Step(held: true);
        }

        Assert(hadBall ? !moved.HasPossession : moved.IsSliding, $"{what}: a fresh press should reach {moved.Id}.");
    }
}

static void TwoPeopleNeverShareAPlayerAtARestart()
{
    foreach (var taking in new[] { TeamSide.Home, TeamSide.Away })
    {
        foreach (var restart in new[] { RestartKind.Kickoff, RestartKind.KickIn, RestartKind.Corner })
        {
            // Whoever of the two leads when play stops.
            foreach (var lead in new[] { 1, 2 })
            {
                var (engine, step) = TwoPeopleOnHome();
                var state = engine.State;
                if (lead == 2)
                {
                    GivePossession(engine, state.Players.Single(player => player.Id == 2));
                    step(PlayerInput.Empty, PlayerInput.Empty);
                }

                var towardTakersGoal = taking == TeamSide.Home ? 1f : -1f;
                var field = state.Field;
                ClearPossession(engine);
                state.LastTouchTeam = taking == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
                state.Ball.Velocity = Vector2.Zero;
                state.Ball.Height = 0f;
                state.Ball.Position = restart switch
                {
                    RestartKind.KickIn => new Vector2(3f, field.Top - 1f),
                    RestartKind.Corner => new Vector2((field.Right + 0.5f) * towardTakersGoal, 6f),
                    // Into the goal of the team that then takes the kickoff.
                    _ => new Vector2((field.Right + 0.5f) * -towardTakersGoal, 0f)
                };
                step(PlayerInput.Empty, PlayerInput.Empty);
                Assert(
                    state.LastEvent.Restart == restart,
                    $"Test setup: expected a {restart} for {taking}, got {state.LastEvent}.");
                StepUntilPlayResumes(engine, step);

                var taker = state.Players.Single(player => player.HasPossession);
                var what = $"{restart} for {taking} with {lead} leading";
                Assert(taker.Team == taking && !taker.IsGoalkeeper, $"{what}: the taker should be an outfielder of {taking}, not {taker.Id}.");
                Assert(state.UserPlayerIds.Distinct().Count() == 2, $"{what}: two people share a player, {Users(engine)}.");
                Assert(
                    state.UserPlayerIds.All(id => state.Players.Single(player => player.Id == id) is { Team: TeamSide.Home, IsGoalkeeper: false }),
                    $"{what}: each person should have a Home outfielder, got {Users(engine)}.");
                Assert((state.UserOf(taker.Id) is not null) == (taking == TeamSide.Home), $"{what}: the taker {taker.Id} and {Users(engine)}.");
                if (taking == TeamSide.Home)
                {
                    Assert(state.ActivePlayerId == taker.Id, $"{what}: the taker should lead.");
                    if (restart == RestartKind.Kickoff)
                    {
                        Assert(taker.Facing.ToUnitVector().X > 0.9f, "A person's kickoff taker should face forward.");
                    }
                }
            }
        }
    }

    static void StepUntilPlayResumes(MatchEngine engine, Action<PlayerInput, PlayerInput> step)
    {
        for (var tick = 0; tick <= engine.Tuning.RestartDelayTicks && engine.State.IsBallOutOfPlay; tick++)
        {
            step(PlayerInput.Empty, PlayerInput.Empty);
        }
    }
}

static void GoalkeepersPersonGetsAnOutfielderBack()
{
    // He passes, he shoots it long, or he holds it until the count gives it away.
    foreach (var held in new[] { 2, 30, 0 })
    {
        var (engine, step) = TwoPeopleOnHome();
        var state = engine.State;
        CatchOwnTeamsBall(engine, TeamSide.Home);
        Assert(Users(engine) == "1,7", $"The goalkeeper should be the next person's, got {Users(engine)}.");
        for (var tick = 0; tick < held; tick++)
        {
            step(PlayerInput.Empty, new PlayerInput(Vector2.Zero, ActionDown: true));
        }

        for (var tick = 0; tick <= engine.Tuning.GoalkeeperUserDistributionTimeoutTicks && state.UserOf(7) is not null; tick++)
        {
            step(PlayerInput.Empty, PlayerInput.Empty);
        }

        var users = state.UserPlayerIds;
        Assert(
            users.Distinct().Count() == 2 && users.All(id => id is 1 or 2 or 3 or 9),
            $"Held {held} ticks: both people should have an outfielder, got {Users(engine)}.");
        if (held == 2)
        {
            Assert(state.LeadUser == 0, "His pass is a relay like any other: its receiver is the other person's.");
        }
    }
}

static void HalfTimeTakesAPersonOffTheGoalkeeper()
{
    var engine = MatchEngine.CreateDefault(
        PhysicsTuning.Default with { HalfLengthSeconds = 1f }, opponentMovementEnabled: false, userCount: 2);
    var state = engine.State;
    var nobodyElse = new ComputerPlayerController([]);
    CatchOwnTeamsBall(engine, TeamSide.Home);
    Assert(Users(engine) == "1,7", $"Test setup: the second person should have the goalkeeper, got {Users(engine)}.");
    for (var tick = 0; tick < 120 && state.Period == 1; tick++)
    {
        engine.StepTick(engine.CreateControlFrame([PlayerInput.Empty, PlayerInput.Empty], nobodyElse));
    }

    Assert(state.Period == 2, "Test setup: the half should end while the goalkeeper holds the ball.");
    Assert(
        state.UserPlayerIds.Distinct().Count() == 2 && state.UserPlayerIds.All(id => id is 1 or 2 or 3 or 9),
        $"Both people should start the second half on an outfielder, got {Users(engine)}.");
}

static void LosingTheBallMovesOnlyTheWorstPlacedPerson()
{
    var (engine, step) = TwoPeopleOnHome();
    var state = engine.State;
    PlayerState Player(int id) => state.Players.Single(player => player.Id == id);

    // Away's pivo wins it near Home's goal. The right ala (3) is best placed; the first person is nearer than the second.
    Player(1).Position = new Vector2(-6f, 0f);
    Player(2).Position = new Vector2(12f, -6f);
    Player(9).Position = new Vector2(10f, 6f);
    Player(3).Position = new Vector2(-14f, 0f);
    Player(10).Position = new Vector2(-10f, 0f);
    GivePossession(engine, Player(10));
    ClearPossession(engine);
    state.Ball.Position = Player(10).Position;
    for (var tick = 0; tick < 30 && state.Ball.PossessorId != 10; tick++)
    {
        step(PlayerInput.Empty, PlayerInput.Empty);
    }

    Assert(state.Ball.PossessorId == 10, "Test setup: Away's pivo should have the ball.");
    Assert(Users(engine) == "1,3", $"Only the second person, far up the court, should move; got {Users(engine)}.");
    Assert(state.ActivePlayerId == 3, "The best placed defender should lead, as the computer's pressing reads it.");

    // A person winding up a tackle is not moved, and the other is.
    Player(1).Position = new Vector2(14f, 0f);
    Player(3).Position = new Vector2(8f, 0f);
    Player(2).Position = new Vector2(-12f, 0f);
    step(new PlayerInput(Vector2.Zero, ActionDown: true), PlayerInput.Empty);
    Assert(Users(engine) == "1,2", $"The first person holds the button, so the second should move; got {Users(engine)}.");
}

static void TwoPersonMatchReplaysFromItsControlFrames()
{
    const int ticks = 3000;
    var engine = MatchEngine.CreateDefault(seed: 5, startWithKickoff: true, userCount: 2);
    Assert(engine.State.LeadUser == 0, "The first kickoff should be the first person's.");
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var frames = new List<PlayerControlFrame>();
    var users = new List<string>();
    for (var tick = 0; tick < ticks; tick++)
    {
        PlayerInput Input(float turn, int every) => new(
            new Vector2(MathF.Cos(tick * turn), MathF.Sin(tick * turn)),
            tick % every < (tick % (2 * every) < every ? 3 : 20));
        var frame = engine.CreateControlFrame([Input(0.05f, 90), Input(-0.03f, 70)], computers);
        frames.Add(frame);
        engine.StepTick(frame);
        users.Add(Users(engine));
    }

    Assert(users.Distinct().Count() > 5, $"Test setup: the match should relay control, got {users.Distinct().Count()} pairs.");
    var replay = MatchEngine.CreateDefault(seed: 5, startWithKickoff: true, userCount: 2);
    for (var tick = 0; tick < ticks; tick++)
    {
        replay.StepTick(frames[tick]);
        Assert(Users(replay) == users[tick], $"Tick {tick}: the replay gave the people {Users(replay)}, the match {users[tick]}.");
    }

    Assert(DescribeMatch(replay) == DescribeMatch(engine), "The replay should end where the match did.");
}

static void RandomControlsNeverBreakAMatch()
{
    // Short halves keep the fast gate fast; "matches" replays ten full ones the same way.
    foreach (var seed in Enumerable.Range(1, 4))
    {
        foreach (var people in new[] { 1, 2 })
        {
            var result = MatchRunner.Play(seed, halfLengthSeconds: 30f, userControlledTeam: TeamSide.Home, randomPersonSeed: seed, userCount: people);
            Assert(result.Fault is null, $"Seed {seed} with {people} at random controls broke: {result.Fault}");
        }
    }
}

static void MatchRunnerNoticesABrokenRule()
{
    var engine = MatchEngine.CreateDefault();
    engine.StepTick(PlayerInput.Empty);
    var state = engine.State;
    var before = (state.Tick - 1, state.HomeScore, state.AwayScore, state.Period);
    Assert(MatchRunner.BrokenRule(state, before) is null, "One ordinary tick should keep every rule.");
    Assert(MatchRunner.BrokenRule(state, before with { Item1 = state.Tick - 2 }) is not null, "A skipped tick should be noticed.");
    Assert(MatchRunner.BrokenRule(state, before with { Item2 = state.HomeScore + 1 }) is not null, "A score going down should be noticed.");

    state.Players[0].HasPossession = true;
    state.Players[1].HasPossession = true;
    Assert(MatchRunner.BrokenRule(state, before) is not null, "Two players on the ball should be noticed.");
    state.Players[1].HasPossession = false;

    state.Ball.Velocity = new Vector2(float.NaN, 0f);
    Assert(MatchRunner.BrokenRule(state, before) is not null, "A speed that is not a number should be noticed.");
}

static string RunScriptedMatch(int ticks)
{
    var engine = MatchEngine.CreateDefault();
    var computerPlayers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    for (var tick = 0; tick < ticks; tick++)
    {
        // Circle the stick and alternate taps with long holds. With default
        // tuning this changes possession about 70 times in 1200 ticks; the ball
        // does not leave play, so restarts and goals are not covered yet.
        var angle = tick * 0.05f;
        var move = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        var actionDown = tick % 90 < (tick % 180 < 90 ? 3 : 20);
        engine.StepTick(new PlayerInput(move, actionDown), computerPlayers);
    }

    return DescribeMatch(engine);
}

static string DescribeMatch(MatchEngine engine)
{
    var state = engine.State;
    var players = string.Join(
        ";",
        state.Players.Select(player => $"{player.Id}:{player.Position:R}/{player.Velocity:R}"));
    return $"t{state.Tick} {state.HomeScore}-{state.AwayScore} "
        + $"ball {state.Ball.Position:R}/{state.Ball.Velocity:R}/{state.Ball.Height:R} {players}";
}

static MatchEngine PutBallOut(TeamSide lastTouch, Vector2 ballPosition)
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    engine.State.LastTouchTeam = lastTouch;
    engine.State.Ball.Position = ballPosition;
    engine.StepTick(PlayerInput.Empty);
    return engine;
}

static void KickInIsAwardedAgainstLastTouch()
{
    foreach (var lastTouch in new[] { TeamSide.Home, TeamSide.Away })
    {
        var awarded = lastTouch == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
        var engine = PutBallOut(lastTouch, new Vector2(3f, FieldDimensions.Default.Top - 1f));
        var state = engine.State;
        var taker = state.Players.Single(player => player.HasPossession);

        Assert(state.IsBallOutOfPlay, "Touchline exit should stop play.");
        Assert(state.LastEvent.Restart == RestartKind.KickIn, $"Expected a kick-in, got {state.LastEvent.Restart}.");
        Assert(state.LastEvent.Team == awarded, $"Kick-in after a {lastTouch} touch should go to {awarded}.");
        Assert(taker.Team == awarded && taker.Role == PlayerRole.Outfield, "An awarded outfielder should take it.");
        Assert(state.Ball.PossessorId == taker.Id, "Ball possession should match the taker.");
        Assert(Near(taker.Position.Y, state.Field.Top) && Near(taker.Position.X, 3f), "Taker should stand where the ball left.");
        Assert(state.Ball.Position.Y > state.Field.Top, "The ball should be placed inside the court.");
        if (awarded == TeamSide.Home)
        {
            Assert(state.ActivePlayerId == taker.Id, "The user should control their own team's taker.");
        }
    }
}

static void GoalLineExitIsCornerOrGoalClearance()
{
    var field = FieldDimensions.Default;
    foreach (var defending in new[] { TeamSide.Home, TeamSide.Away })
    {
        var attacking = defending == TeamSide.Home ? TeamSide.Away : TeamSide.Home;
        var lineX = defending == TeamSide.Home ? field.Left : field.Right;
        var beyond = new Vector2(lineX + MathF.Sign(lineX), 6f);

        var corner = PutBallOut(lastTouch: defending, beyond).State;
        var cornerTaker = corner.Players.Single(player => player.HasPossession);
        Assert(corner.LastEvent.Restart == RestartKind.Corner, $"Defender's touch should give a corner, got {corner.LastEvent.Restart}.");
        Assert(corner.LastEvent.Team == attacking && cornerTaker.Team == attacking, "The corner should go to the attackers.");
        Assert(
            Near(cornerTaker.Position.X, lineX) && Near(cornerTaker.Position.Y, field.Bottom),
            "The corner should be taken from the nearer corner.");

        var clearance = PutBallOut(lastTouch: attacking, beyond).State;
        var keeper = clearance.Players.Single(player => player.HasPossession);
        Assert(clearance.LastEvent.Restart == RestartKind.GoalClearance, $"Attacker's touch should give a goal clearance, got {clearance.LastEvent.Restart}.");
        Assert(clearance.LastEvent.Team == defending, "The goal clearance should go to the defending team.");
        Assert(keeper.IsGoalkeeper && keeper.Team == defending, "The defending goalkeeper should hold the ball.");
        Assert(clearance.Ball.ControlKind == BallControlKind.GoalkeeperHands, "The goalkeeper should hold it in hands.");
    }
}

static void StoppedPlayResumesOnItsOwnWithClockHeld()
{
    var engine = PutBallOut(TeamSide.Away, new Vector2(0f, FieldDimensions.Default.Bottom + 1f));
    var state = engine.State;
    var taker = state.Players.Single(player => player.HasPossession);
    var clockAtStop = state.ClockSeconds;

    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks - 1);
    Assert(state.IsBallOutOfPlay, "Play should stay stopped for the whole restart delay.");
    Assert(state.ClockSeconds == clockAtStop, "The match clock should not run while play is stopped.");

    engine.StepTick(PlayerInput.Empty);
    Assert(!state.IsBallOutOfPlay, "Play should resume without a host call.");

    engine.StepTick(PlayerInput.Empty);
    Assert(!state.IsBallOutOfPlay, "A taker standing on the line should not put the ball out again.");
    Assert(taker.HasPossession, "The taker should still have the ball after the restart.");
    Assert(state.ClockSeconds > clockAtStop, "The clock should run again once play is live.");
}

static void OpponentsAreMovedBackFromKickIn()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    var spot = new Vector2(3f, engine.State.Field.Top);
    var crowding = engine.State.Players.Single(player => player.Id == 4);
    crowding.Position = spot + new Vector2(0.5f, 0.8f);
    engine.State.LastTouchTeam = TeamSide.Away;
    // Far enough out that the crowding opponent cannot collect it before the rules check.
    engine.State.Ball.Position = spot + new Vector2(0f, -3f);
    engine.StepTick(PlayerInput.Empty);

    var taker = engine.State.Players.Single(player => player.HasPossession);
    Assert(taker.Team == TeamSide.Home, "Home should be awarded the kick-in.");
    foreach (var opponent in engine.State.Players.Where(player => player.Team == TeamSide.Away && !player.IsGoalkeeper))
    {
        Assert(
            Vector2.Distance(opponent.Position, spot) >= engine.Tuning.RestartOpponentDistance - 0.001f,
            $"Opponent {opponent.Id} should be at least the restart distance away.");
    }

    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
    Assert(taker.HasPossession, "A crowding opponent should not win the ball as play resumes.");
}

static void ComputerKickInTakerStandsAndPasses()
{
    var engine = PutBallOut(TeamSide.Home, new Vector2(3f, FieldDimensions.Default.Top - 1f));
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var state = engine.State;
    while (state.IsBallOutOfPlay)
    {
        engine.StepTick(PlayerInput.Empty, computers);
    }

    var taker = state.Players.Single(player => player.HasPossession);
    Assert(taker.Team == TeamSide.Away, "The computer's team should have the kick-in.");
    // One tick of play first: it stands the taker's body inside the line.
    engine.StepTick(PlayerInput.Empty, computers);
    var spot = taker.Position;
    for (var tick = 0; tick < 120 && taker.HasPossession; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(!taker.HasPossession || taker.Position == spot, $"The computer's kick-in taker should stand until it kicks (tick {tick}).");
    }

    Assert(!taker.HasPossession, "The computer's kick-in taker should kick within two seconds.");
    for (var tick = 0; tick < 240 && state.Ball.PossessorId is null && !state.IsBallOutOfPlay; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
    }

    var receiver = state.Players.SingleOrDefault(player => player.HasPossession);
    Assert(receiver is { Team: TeamSide.Away } && receiver.Id != taker.Id, "The kick-in should be passed to a team-mate.");
}

static void ComputerKickInTakerKicksWithNobodyFreeAndDoesNotShoot()
{
    // Within shooting range of Home's goal: it may not shoot, and kicks sooner than a pass in open play is made.
    var engine = PutBallOut(TeamSide.Home, new Vector2(FieldDimensions.Default.Left + 7f, FieldDimensions.Default.Top - 1f));
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var state = engine.State;
    while (state.IsBallOutOfPlay)
    {
        engine.StepTick(PlayerInput.Empty, computers);
    }

    var taker = state.Players.Single(player => player.HasPossession);
    Assert(taker.Team == TeamSide.Away, "The computer's team should have the kick-in.");
    var shots = 0;
    for (var tick = 0; tick < 30 && taker.HasPossession; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        shots += state.FeedbackEvents.Count(feedback => feedback.Type == GameplayFeedbackType.ShotContact);
    }

    Assert(!taker.HasPossession, "The computer's kick-in taker should kick within half a second, free team-mate or not.");
    Assert(shots == 0, "A kick-in is passed, not shot.");
}

static void PersonsRestartIsNotTakenForThem()
{
    // The computer plays everyone the person does not; it must leave the person's taker alone.
    var kickIn = PutBallOut(TeamSide.Away, new Vector2(3f, FieldDimensions.Default.Top - 1f));
    var kickoff = MatchEngine.CreateDefault(startWithKickoff: true);
    foreach (var engine in new[] { kickIn, kickoff })
    {
        var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
        while (engine.State.IsBallOutOfPlay)
        {
            engine.StepTick(PlayerInput.Empty, computers);
        }

        var taker = engine.State.Players.Single(player => player.HasPossession);
        Assert(taker.Team == TeamSide.Home && taker.Id == engine.State.ActivePlayerId, "The person's taker should be the player they control.");
        for (var tick = 0; tick < 60; tick++)
        {
            engine.StepTick(PlayerInput.Empty, computers);
        }

        Assert(taker.HasPossession, "With no input the person's taker should still be standing over the ball a second later.");
    }
}

static void KickInTakerStandsUntilTheBallIsKicked()
{
    var engine = PutBallOut(TeamSide.Away, new Vector2(3f, FieldDimensions.Default.Top - 1f));
    var state = engine.State;
    var taker = state.Players.Single(player => player.HasPossession);
    var inward = Vector2.Normalize(new Vector2(0f, -taker.Position.Y));
    // One tick of play first: it stands the taker's body inside the line.
    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
    var spot = taker.Position;
    foreach (var stick in new[] { Vector2.UnitX, inward, -inward })
    {
        StepMany(engine, new PlayerInput(stick, ActionDown: false), 20);
        Assert(taker.HasPossession && taker.Position == spot, $"The kick-in taker should stand with the stick at {stick}.");
        Assert(!state.IsBallOutOfPlay, $"Aiming with the stick at {stick} should not put the ball out.");
    }

    // Aimed along the line and held there, as a person holds it: the tap still finds a team-mate.
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: true), 3);
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 3);
    Assert(!taker.HasPossession, "A tap should kick the ball in.");
    Assert(state.ActivePlayerId != taker.Id, "The tap should be played to a team-mate, who becomes the person's player.");
    for (var tick = 0; tick < 240 && state.Ball.PossessorId is null && !state.IsBallOutOfPlay; tick++)
    {
        engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));
    }

    Assert(state.Ball.PossessorId == state.ActivePlayerId, "The team-mate should collect the kick-in with the stick still held along the line.");
    var collectedAt = state.ActivePlayer.Position;
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: false), 20);
    Assert(state.ActivePlayer.Position.X > collectedAt.X + 0.5f, "Once he has the ball the stick is his.");

    // A held kick finds nobody, so control stays on the taker, and once the ball is kicked he is free to move.
    var shot = PutBallOut(TeamSide.Away, new Vector2(3f, FieldDimensions.Default.Top - 1f));
    var shooter = shot.State.Players.Single(player => player.HasPossession);
    StepMany(shot, PlayerInput.Empty, shot.Tuning.RestartDelayTicks + 1);
    var shotSpot = shooter.Position;
    StepMany(shot, new PlayerInput(inward, ActionDown: true), shot.Tuning.TapPassMaxTicks + 1);
    Assert(!shooter.HasPossession && shooter.Position == shotSpot, "A held kick should be struck from the spot.");
    StepMany(shot, new PlayerInput(inward, ActionDown: false), 20);
    Assert(shooter.Position != shotSpot, "Once the ball is kicked the taker is free to move.");
}

static void ControlFollowsTheBallWhenDefending()
{
    var setup = MatchEngine.CreateDefault();
    ClearPossession(setup);
    var home = setup.State.Players.Where(player => player.Team == TeamSide.Home && !player.IsGoalkeeper).ToArray();
    var carrier = setup.State.Players.First(player => player.Team == TeamSide.Away && !player.IsGoalkeeper);
    home[0].Position = new Vector2(-12f, -8f);
    home[1].Position = new Vector2(-12f, 8f);
    home[2].Position = new Vector2(-17f, -3f);
    home[3].Position = new Vector2(-17f, 3f);
    carrier.Position = new Vector2(-8f, -8f);
    setup.State.Ball.Position = carrier.Position;
    var engine = new MatchEngine(setup.State, setup.Tuning, opponentMovementEnabled: false);
    engine.StepTick(PlayerInput.Empty);
    Assert(carrier.HasPossession, "The opponent should collect the ball at its feet.");
    Assert(engine.State.ActivePlayerId == home[0].Id, "Control should start on the defender nearest the carrier.");

    // The carrier takes the ball across the court, as a dribble does over a few seconds.
    carrier.Position = new Vector2(-8f, 8f);
    engine.State.Ball.Position = carrier.Position + carrier.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    Assert(engine.State.ActivePlayerId == home[0].Id, "Control should not move while the button is held for a tackle.");
    engine.StepTick(PlayerInput.Empty);
    Assert(carrier.HasPossession, "The carrier should still have the ball.");
    Assert(engine.State.ActivePlayerId == home[1].Id, "Control should follow the ball to the defender now nearest it.");
}

static void OpponentsStayAwayFromKickInUntilPlayed()
{
    // A person who waits on a kick-in keeps the ball for the whole count, then is open to a challenge.
    var engine = PutBallOut(TeamSide.Away, new Vector2(3f, FieldDimensions.Default.Top - 1f));
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var state = engine.State;
    var spot = state.LastEvent.Position;
    var taker = state.Players.Single(player => player.HasPossession);
    var away = state.Players.Where(player => player.Team == TeamSide.Away && !player.IsGoalkeeper).ToArray();
    bool Crowded() => away.Any(player =>
        Vector2.Distance(player.Position, spot) < engine.Tuning.RestartOpponentDistance + player.Radius - 0.001f);
    for (var tick = 1; tick < engine.Tuning.RestartDelayTicks + engine.Tuning.RestartProtectionTicks; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(!Crowded(), $"Away should stay five metres from the kick-in (tick {tick}).");
    }

    Assert(taker.HasPossession, "A taker who waits should still have the ball until the count ends.");

    // The wall holds a person too. Nobody moves Home in the first run, so its taker never plays the ball;
    // in the second the computer taker plays it, and the person closes in long before the count would end.
    foreach (var takerPlays in new[] { false, true })
    {
        engine = MatchEngine.CreateDefault(userControlledTeam: TeamSide.Away);
        ClearPossession(engine);
        engine.State.LastTouchTeam = TeamSide.Away;
        engine.State.Ball.Position = new Vector2(3f, FieldDimensions.Default.Top - 1f);
        engine.StepTick(PlayerInput.Empty);
        computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
        state = engine.State;
        spot = state.LastEvent.Position;
        var entered = false;
        for (var tick = 0; tick < engine.Tuning.RestartDelayTicks + 200 && !entered; tick++)
        {
            var person = state.Players.Single(player => player.Id == state.ActivePlayerId);
            var input = new PlayerInput(Vector2.Normalize(spot - person.Position), ActionDown: !takerPlays && tick % 40 < 20);
            if (takerPlays)
            {
                engine.StepTick(input, computers);
            }
            else
            {
                engine.StepTick(input);
            }

            entered = Vector2.Distance(person.Position, spot) < engine.Tuning.RestartOpponentDistance + person.Radius - 0.001f;
        }

        Assert(
            entered == takerPlays,
            takerPlays
                ? "A person should be able to close in once the kick-in has been played."
                : "A person's player should be held five metres off while the taker waits.");
    }
}

static void RestartNotPlayedInFourSecondsGoesToOtherTeam()
{
    // Nobody moves anyone here, so no taker ever plays the ball.
    static void WaitOutTheCount(MatchEngine engine)
    {
        StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + engine.Tuning.RestartProtectionTicks - 1);
        Assert(engine.State.LastEvent.Type != MatchEventType.FourSeconds, "The count should not end early.");
        engine.StepTick(PlayerInput.Empty);
        Assert(
            engine.State.IsBallOutOfPlay && engine.State.LastEvent.Type == MatchEventType.FourSeconds,
            $"Four seconds without playing the ball should stop play, got {engine.State.LastEvent.Type}.");
    }

    var engine = PutBallOut(TeamSide.Away, new Vector2(3f, FieldDimensions.Default.Top - 1f));
    var spot = engine.State.LastEvent.Position;
    WaitOutTheCount(engine);
    var taker = engine.State.Players.Single(player => player.HasPossession);
    Assert(
        engine.State.LastEvent is { Restart: RestartKind.KickIn, Team: TeamSide.Away } && taker.Team == TeamSide.Away,
        "A kick-in not taken in time should become the other team's kick-in.");
    Assert(engine.State.LastEvent.Position == spot && taker.Position == spot, "It is taken from the same spot.");
    WaitOutTheCount(engine);
    Assert(engine.State.LastEvent.Team == TeamSide.Home, "The count applies to the new taker as well.");

    engine = PutBallOut(TeamSide.Home, new Vector2(FieldDimensions.Default.Left - 1f, 3f));
    Assert(engine.State.LastEvent is { Restart: RestartKind.Corner, Team: TeamSide.Away }, "Expected a corner to Away.");
    WaitOutTheCount(engine);
    var keeper = engine.State.Players.Single(player => player.HasPossession);
    Assert(
        engine.State.LastEvent is { Restart: RestartKind.GoalClearance, Team: TeamSide.Home }
            && keeper is { IsGoalkeeper: true, Team: TeamSide.Home },
        "A corner not taken in time should become the defending team's goal clearance.");

    var (foulEngine, _, carrier) = CreateSlideFromBehind(PhysicsTuning.Default, TeamSide.Away);
    foulEngine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    for (var tick = 0; tick < 8 && !foulEngine.State.IsBallOutOfPlay; tick++)
    {
        foulEngine.StepTick(PlayerInput.Empty);
    }

    Assert(foulEngine.State.LastEvent is { Restart: RestartKind.FreeKick, Team: TeamSide.Home }, "Expected a free kick to Home.");
    Assert(carrier.Team == TeamSide.Home, "The fouled carrier is Home's.");
    WaitOutTheCount(foulEngine);
    Assert(
        foulEngine.State.LastEvent is { Restart: RestartKind.FreeKick, Team: TeamSide.Away },
        "A free kick not taken in time should become the other team's free kick.");
}

static void ButtonHeldThroughStoppageDoesNotKickOnResume()
{
    var engine = PutBallOut(TeamSide.Away, new Vector2(3f, FieldDimensions.Default.Top - 1f));
    var taker = engine.State.Players.Single(player => player.HasPossession);
    var held = new PlayerInput(Vector2.Zero, ActionDown: true);
    Assert(engine.State.ActivePlayerId == taker.Id, "The user should control the taker.");

    StepMany(engine, held, engine.Tuning.RestartDelayTicks + engine.Tuning.TapPassMaxTicks + 10);
    Assert(!engine.State.IsBallOutOfPlay, "Play should have resumed.");
    Assert(taker.HasPossession, "A button held since before the restart should not kick the ball.");

    engine.StepTick(PlayerInput.Empty);
    Assert(taker.HasPossession, "Releasing that stale hold should not pass either.");

    StepMany(engine, held, engine.Tuning.TapPassMaxTicks + 2);
    Assert(!taker.HasPossession, "A fresh press after the restart should kick normally.");
}

static string RunUnattendedMatchWithForcedOuts()
{
    var engine = MatchEngine.CreateDefault();
    var computerPlayers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var field = engine.State.Field;
    var forcedExits = new[]
    {
        new Vector2(4f, field.Top - 1f),
        new Vector2(field.Left - 1f, 6f),
        new Vector2(-4f, field.Bottom + 1f),
        new Vector2(field.Right + 1f, -6f)
    };
    var stoppages = 0;
    var consecutiveStoppedTicks = 0;
    for (var tick = 0; tick < 6000; tick++)
    {
        if (tick % 400 == 399 && !engine.State.IsBallOutOfPlay)
        {
            ClearPossession(engine);
            engine.State.Ball.Position = forcedExits[tick / 400 % forcedExits.Length];
        }

        var wasOut = engine.State.IsBallOutOfPlay;
        engine.StepTick(PlayerInput.Empty, computerPlayers);
        if (engine.State.IsBallOutOfPlay)
        {
            stoppages += wasOut ? 0 : 1;
            consecutiveStoppedTicks++;
            Assert(
                consecutiveStoppedTicks <= engine.Tuning.RestartDelayTicks,
                $"Play stayed stopped past the restart delay at tick {tick} ({engine.State.LastEvent.Description}).");
        }
        else
        {
            consecutiveStoppedTicks = 0;
        }
    }

    // 15 exits are forced. A few more can happen in open play, but a taker who keeps putting the
    // ball straight back out would stop play far more often than this.
    Assert(stoppages is >= 14 and <= 30, $"Expected roughly one stoppage per forced exit, got {stoppages}.");
    return $"{stoppages} {engine.State.Ball.Position:R} "
        + string.Join(";", engine.State.Players.Select(player => $"{player.Position:R}"));
}

static void UnattendedMatchKeepsResumingAfterForcedOuts()
{
    var first = RunUnattendedMatchWithForcedOuts();
    var second = RunUnattendedMatchWithForcedOuts();

    Assert(first == second, "Restarts should replay to the same state.");
}

static void SlidingPlayerTakesRestartOnTheirFeet()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    var spot = new Vector2(3f, engine.State.Field.Top);
    var slider = engine.State.Players.Single(player => player.Id == 2);
    slider.Position = spot + new Vector2(0f, 4f);
    slider.SlideTicksRemaining = 20;
    slider.SlideRecoveryTicksRemaining = 20;
    engine.State.LastTouchTeam = TeamSide.Away;
    engine.State.Ball.Position = spot + new Vector2(0f, -3f);
    engine.StepTick(PlayerInput.Empty);

    Assert(slider.HasPossession, "The nearest home outfielder should take the kick-in.");
    Assert(!slider.IsSliding && !slider.IsRecoveringFromSlide, "The taker should not resume mid-slide.");
}

static void GoalResetsEveryPlayerToKickoffPositions()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    foreach (var player in engine.State.Players)
    {
        player.Position += new Vector2(1.5f, -2f);
        player.SlideRecoveryTicksRemaining = 10;
    }

    engine.State.Ball.Position = new Vector2(engine.State.Field.Right + 1f, 0f);
    engine.StepTick(PlayerInput.Empty);

    var state = engine.State;
    var taker = state.Players.Single(player => player.HasPossession);
    Assert(state.HomeScore == 1 && state.LastEvent.Type == MatchEventType.GoalScored, "Home should have scored.");
    Assert(taker.Team == TeamSide.Away, "The conceding team should kick off.");
    foreach (var player in state.Players.Where(player => player.Id != taker.Id))
    {
        Assert(StandsForKickoff(engine, player), $"Player {player.Id} should be back at their kickoff position.");
        Assert(!player.IsRecoveringFromSlide, $"Player {player.Id} should be on their feet for the kickoff.");
    }

    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks);
    Assert(!state.IsBallOutOfPlay, "Play should resume from the kickoff on its own.");
}

static void MatchOpensWithKickoff()
{
    foreach (var userTeam in new TeamSide?[] { TeamSide.Home, null })
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: userTeam, startWithKickoff: true);
        var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
        foreach (var snapshot in new[] { engine.CurrentSnapshot, engine.PreviousSnapshot })
        {
            var taker = snapshot.Players.Single(player => player.Id == snapshot.Ball.PossessorId);
            Assert(snapshot.Ball.Position == Vector2.Zero, "The match should open with the ball on the centre spot.");
            Assert(
                taker.Team == TeamSide.Home && taker.FutsalRole == FutsalOutfieldRole.Pivo,
                "Home's forward-most outfielder should take the first kickoff.");
            Assert(
                snapshot.ActivePlayerId == (userTeam is null ? 0 : taker.Id),
                "A person should control the kickoff taker, and nobody should be active when no person plays.");
            Assert(
                snapshot.IsBallOutOfPlay && snapshot.LastEvent is { Restart: RestartKind.Kickoff, Team: TeamSide.Home },
                "The match should open on a wait for Home's kickoff.");
        }

        Assert(
            engine.State.Players.Where(player => !player.HasPossession).All(player => StandsForKickoff(engine, player)),
            "Everyone but the taker should stand on their kickoff position.");

        // The clock and the players wait; then the kickoff is live.
        for (var tick = 1; tick < engine.Tuning.RestartDelayTicks; tick++)
        {
            Step(new PlayerInput(Vector2.UnitX, ActionDown: tick % 20 < 5));
        }

        Assert(engine.State is { IsBallOutOfPlay: true, ClockSeconds: 0f }, "The clock should not run before the first kickoff.");
        Assert(engine.State.Ball.Position == Vector2.Zero, "The ball should not be played during the wait.");
        Step(PlayerInput.Empty);
        Assert(!engine.State.IsBallOutOfPlay, "The kickoff should be live after the restart pause.");

        void Step(PlayerInput input) => engine.StepTick(computers.CreateControlFrame(
            engine.CurrentSnapshot,
            userTeam is null ? new Dictionary<int, PlayerInput>() : new Dictionary<int, PlayerInput> { [engine.State.ActivePlayerId] = input }));
    }

    var plain = MatchEngine.CreateDefault();
    Assert(plain.CurrentSnapshot.Ball.Position != Vector2.Zero, "A match not asked for a kickoff keeps the opening the scenarios are built on.");
}

// A player whose kickoff position is inside the centre circle waits where not even its reach is inside it when the other team kicks off.
static bool StandsForKickoff(MatchEngine engine, PlayerState player)
{
    var edge = engine.State.Field.CenterCircleRadius + player.Radius + PhysicsTuning.Default.FootReach;
    var kickingOff = engine.State.Players.Single(candidate => candidate.HasPossession).Team;
    return player.Team != kickingOff && player.KickoffPosition.Length() < edge
        ? MathF.Abs(player.Position.Length() - edge) < 0.001f
        : player.Position == player.KickoffPosition;
}

static bool IsInsideCentreCircle(MatchEngine engine, PlayerState player) =>
    player.Position.Length() < engine.State.Field.CenterCircleRadius + player.Radius - 0.001f;

static void OtherTeamWaitsOutsideCentreCircleAtKickoff()
{
    // A person who does nothing at the kickoff keeps the ball for the whole count, then loses the kickoff.
    var engine = MatchEngine.CreateDefault(startWithKickoff: true);
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var state = engine.State;
    engine.ResumeFromRestart();
    var taker = state.Players.Single(player => player.HasPossession);
    var away = state.Players.Where(player => player.Team == TeamSide.Away).ToArray();
    for (var tick = 1; tick < engine.Tuning.KickoffProtectionTicks; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(!away.Any(player => IsInsideCentreCircle(engine, player)), $"Away should wait outside the centre circle (tick {tick}).");
    }

    Assert(taker.HasPossession && !state.IsBallOutOfPlay, "A taker who waits should still have the ball until the count ends.");
    engine.StepTick(PlayerInput.Empty, computers);
    Assert(
        state.IsBallOutOfPlay && state.LastEvent is { Type: MatchEventType.FourSeconds, Restart: RestartKind.Kickoff, Team: TeamSide.Away },
        $"After four seconds the kickoff should go to Away, got {state.LastEvent}.");
    Assert(
        state.Players.Single(player => player.HasPossession) is { Team: TeamSide.Away, FutsalRole: FutsalOutfieldRole.Pivo },
        "Away's forward-most outfielder should stand over the ball.");
    Assert(
        state.Players.Where(player => !player.HasPossession).All(player => StandsForKickoff(engine, player)),
        "Both teams should be back on their kickoff positions.");
    while (state.IsBallOutOfPlay)
    {
        engine.StepTick(PlayerInput.Empty, computers);
    }

    for (var tick = 0; tick < 60; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
    }

    Assert(state.LastTouchTeam == TeamSide.Away && state.UntakenRestart == RestartKind.None, "Away should take the kickoff it was given.");

    // The wall holds a person too, running or sliding. Nobody moves Home here, so its taker never plays the ball.
    engine = MatchEngine.CreateDefault(userControlledTeam: TeamSide.Away, startWithKickoff: true);
    engine.ResumeFromRestart();
    for (var tick = 0; tick < 200; tick++)
    {
        engine.StepTick(new PlayerInput(new Vector2(-1f, 0f), tick % 40 < 20));
        var person = engine.State.Players.Single(player => player.Id == engine.State.ActivePlayerId);
        Assert(!IsInsideCentreCircle(engine, person), $"A person's player should be held outside the centre circle (tick {tick}).");
    }

    // Once the taker has played the ball the circle is open, long before the count would end.
    engine = MatchEngine.CreateDefault(userControlledTeam: TeamSide.Away, startWithKickoff: true);
    engine.ResumeFromRestart();
    computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var entered = false;
    for (var tick = 0; tick < 120 && !entered; tick++)
    {
        engine.StepTick(new PlayerInput(new Vector2(-1f, 0f), ActionDown: false), computers);
        entered = IsInsideCentreCircle(engine, engine.State.Players.Single(player => player.Id == engine.State.ActivePlayerId));
    }

    Assert(entered, "A person should be able to enter the circle once the kickoff has been played.");
}

static void TapAtKickoffReachesTeamMate()
{
    // The stick pushed forward does not run the ball out of the circle: a kickoff is kicked.
    var held = MatchEngine.CreateDefault(startWithKickoff: true);
    held.ResumeFromRestart();
    var holder = held.State.Players.Single(player => player.HasPossession);
    var stood = holder.Position;
    for (var tick = 0; tick < 20; tick++)
    {
        held.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));
        Assert(holder.HasPossession, $"The kickoff taker should keep the ball when the stick is pushed forward (tick {tick}).");
    }

    Assert(holder.Position == stood, "The kickoff taker should stand until the ball is kicked.");

    // Every team-mate is behind the taker, whatever the stick says. The stick stays held, as a person holds it,
    // and the press lasts as long as a person's does.
    foreach (var (pressTicks, pressAt) in new[] { (3, 20), (10, 20) })
        foreach (var stick in new[] { Vector2.Zero, Vector2.UnitX, -Vector2.UnitX, Vector2.UnitY, -Vector2.UnitY, new Vector2(1f, 1f), new Vector2(1f, -1f), new Vector2(-1f, 1f), new Vector2(-1f, -1f) })
        {
            var engine = MatchEngine.CreateDefault(startWithKickoff: true);
            engine.ResumeFromRestart();
            var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
            var state = engine.State;
            var taker = state.Players.Single(player => player.HasPossession);
            PlayerState? receiver = null;
            for (var tick = 0; tick < pressAt + 120 && receiver is null && !state.IsBallOutOfPlay; tick++)
            {
                engine.StepTick(new PlayerInput(stick, ActionDown: tick >= pressAt && tick < pressAt + pressTicks), computers);
                receiver = state.Players.SingleOrDefault(player => player.HasPossession && player.Id != taker.Id);
            }

            Assert(
                receiver is { Team: TeamSide.Home },
                $"A {pressTicks}-tick tap at tick {pressAt} of the kickoff with the stick at {stick} should reach a team-mate, not {receiver?.Team.ToString() ?? "nobody"}.");
        }
}

static void KickoffTakerStandsOverTheBallAndKeepsIt()
{
    var engine = MatchEngine.CreateDefault();
    ClearPossession(engine);
    engine.State.Ball.Position = new Vector2(engine.State.Field.Right + 1f, 0f);
    engine.StepTick(PlayerInput.Empty);

    var state = engine.State;
    var taker = state.Players.Single(player => player.HasPossession);
    Assert(taker.FutsalRole == FutsalOutfieldRole.Pivo, "The forward-most outfielder should take the kickoff.");
    Assert(state.Ball.Position == Vector2.Zero, "The kickoff is taken from the centre spot.");
    Assert(
        Vector2.Distance(taker.Position, state.Ball.Position) <= engine.Tuning.DribbleLeadDistance + 0.001f,
        "The taker should stand over the ball, not metres behind it.");

    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 10);
    Assert(taker.HasPossession, "The taker should still have the ball once play resumes.");
}

static void BallCarriedOverTouchlineIsOutAgainstCarrier()
{
    var engine = MatchEngine.CreateDefault();
    var state = engine.State;
    var carrier = state.ActivePlayer;
    Assert(carrier.HasPossession && carrier.Team == TeamSide.Home, "The Home active player should start with the ball.");
    foreach (var other in state.Players.Where(player => player.Id != carrier.Id && player.Role == PlayerRole.Outfield))
    {
        other.Position = new Vector2(other.Position.X, state.Field.Bottom - other.Radius);
    }

    for (var tick = 0; tick < 120 && !state.IsBallOutOfPlay; tick++)
    {
        engine.StepTick(new PlayerInput(-Vector2.UnitY, ActionDown: false));
    }

    Assert(state.LastEvent.Type == MatchEventType.TouchlineOut, "Dribbling the ball over the touchline should stop play.");
    Assert(state.LastEvent.Team == TeamSide.Away, "The kick-in goes against the player who carried it out.");
}

static void ComputerCornerTakerCarriesBallIntoCourt()
{
    var engine = MatchEngine.CreateDefault();
    var state = engine.State;
    ClearPossession(engine);
    state.LastTouchTeam = TeamSide.Home;
    state.Ball.Position = new Vector2(state.Field.Left - 1f, -8f);
    engine.StepTick(PlayerInput.Empty);
    Assert(state.LastEvent.Restart == RestartKind.Corner && state.LastEvent.Team == TeamSide.Away, "Away should have a corner.");

    engine.ResumeFromRestart();
    // Every opponent stands inside the court, so the emptiest space is beyond the lines.
    var taker = state.Players.Single(player => player.HasPossession);
    foreach (var opponent in state.Players.Where(player => player.Team == TeamSide.Home && player.Role == PlayerRole.Outfield))
    {
        opponent.Position = taker.Position + new Vector2(3.5f, 3.5f);
    }

    var recognized = new SafePossessionPattern().TryRecognize(
        new PlayerDecisionContext(MatchSnapshot.FromState(state), taker.Id),
        out var opportunity);
    Assert(recognized, "The corner taker should be weighing where to carry the ball.");
    Assert(
        opportunity.CarryDirection.X >= 0f && opportunity.CarryDirection.Y >= 0f,
        $"The corner taker should carry into the court, not {opportunity.CarryDirection}.");
}

static void GoalkeeperSmothersBallDribbledStraightAtIt()
{
    var engine = MatchEngine.CreateDefault();
    var state = engine.State;
    var carrier = state.ActivePlayer;
    foreach (var other in state.Players.Where(player => player.Role == PlayerRole.Outfield && player.Id != carrier.Id))
    {
        other.Position = new Vector2(other.Position.X, state.Field.Bottom - other.Radius);
    }

    carrier.Position = new Vector2(8f, 1f);
    state.Ball.Position = new Vector2(9f, 1f);
    var goalkeeper = state.Players.Single(player => player.IsGoalkeeper && player.Team == TeamSide.Away);

    // The button is never pressed: the carrier just runs at the goal.
    for (var tick = 0; tick < 80 && !goalkeeper.HasPossession && state.LastEvent.Type == MatchEventType.None; tick++)
    {
        engine.StepTick(new PlayerInput(Vector2.UnitX, ActionDown: false));
    }

    Assert(state.HomeScore == 0, "Walking the ball at a set goalkeeper should not score.");
    Assert(goalkeeper.HasPossession, "The goalkeeper should take a ball dribbled into it.");
}

static void AdjacentOpponentsDoNotSwapBallEveryTick()
{
    Assert(CountPossessionSwaps(PhysicsTuning.Default) <= 2, "Two players standing together should not trade the ball back and forth.");
    // The same pair with the protection switched off shows what it prevents.
    Assert(
        CountPossessionSwaps(PhysicsTuning.Default with { NewPossessionProtectionTicks = 0 }) > 10,
        "Without protection this pair should trade the ball constantly; if not, the scenario proves nothing.");

    static int CountPossessionSwaps(PhysicsTuning tuning)
    {
        // Strong tacklers with weak control: each wins the ball cleanly from the other.
        var attributes = new PlayerAttributes(8, 8, 8, Tackling: 15, BallControl: 4, 8, 8);
        PlayerState Create(int id, TeamSide team, Vector2 position, Azimuth facing) => new(id, "Player", team, position)
        {
            Facing = facing,
            Attributes = attributes,
            Radius = tuning.PlayerRadius,
            MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
            AccelerationPerTick = tuning.PlayerAccelerationPerTick,
            FrictionPerTick = tuning.PlayerFrictionPerTick
        };
        var home = Create(1, TeamSide.Home, Vector2.Zero, Azimuth.East);
        var away = Create(2, TeamSide.Away, new Vector2(2f, 0f), Azimuth.West);
        away.HasPossession = true;
        var ball = new BallState
        {
            Radius = tuning.BallRadius,
            Position = away.Position + away.Facing.ToUnitVector() * tuning.DribbleLeadDistance,
            PossessorId = away.Id
        };
        var engine = new MatchEngine(new MatchState(FieldDimensions.Default, new[] { home, away }, ball, activePlayerId: home.Id), tuning);

        var swaps = 0;
        var holder = engine.State.Ball.PossessorId;
        for (var tick = 0; tick < 60; tick++)
        {
            engine.StepTick(PlayerInput.Empty);
            if (engine.State.Ball.PossessorId is int current && current != holder)
            {
                swaps++;
                holder = current;
            }
        }

        return swaps;
    }
}

static void UnattendedMatchRepeatsForSeedAndDiffersBetweenSeeds()
{
    var first = MatchRunner.Play(seed: 3, halfLengthSeconds: 10f);
    Assert(first.Fault is null, $"A short unattended match should reach full time: {first.Fault}");
    Assert(first == MatchRunner.Play(seed: 3, halfLengthSeconds: 10f), "The same seed should play the same match.");
    Assert(first != MatchRunner.Play(seed: 4, halfLengthSeconds: 10f), "Another seed should play a different match.");

    // With identical squads only the computer players' decisions can differ.
    var equalFirst = MatchRunner.Play(seed: 3, halfLengthSeconds: 10f, equalSquads: true);
    Assert(equalFirst == MatchRunner.Play(seed: 3, halfLengthSeconds: 10f, equalSquads: true), "Equal squads with the same seed should play the same match.");
    Assert(equalFirst != MatchRunner.Play(seed: 4, halfLengthSeconds: 10f, equalSquads: true), "Equal squads with another seed should play a different match.");
}

static void MatchPlaysTwoHalvesAndThenStaysFinished()
{
    var tuning = PhysicsTuning.Default with { HalfLengthSeconds = 1f };
    var engine = MatchEngine.CreateDefault(tuning);
    var state = engine.State;
    var halfTicks = (int)MathF.Round(tuning.HalfLengthSeconds / tuning.TickSeconds);

    StepMany(engine, PlayerInput.Empty, halfTicks - 1);
    Assert(!state.IsBallOutOfPlay && state.Period == 1, "The first half should still be live just before time.");

    StepMany(engine, PlayerInput.Empty, 2);
    Assert(state.LastEvent.Type == MatchEventType.HalfTime, $"Expected half-time, got {state.LastEvent.Type}.");
    Assert(state.IsBallOutOfPlay && state.Period == 2 && !state.IsMatchOver, "Half-time should stop play and start period 2.");
    Assert(
        state.Players.Single(player => player.HasPossession).Team == TeamSide.Away,
        "Away should kick off the second half.");

    var guard = 0;
    while (state.IsBallOutOfPlay && guard++ < 1000)
    {
        engine.StepTick(PlayerInput.Empty);
    }

    Assert(!state.IsBallOutOfPlay, "The second half should start on its own.");

    StepMany(engine, PlayerInput.Empty, halfTicks + 2);
    Assert(state.IsMatchOver, "The match should be over after the second half.");
    Assert(state.LastEvent.Type == MatchEventType.FullTime, $"Expected full time, got {state.LastEvent.Type}.");

    var clockAtFullTime = state.ClockSeconds;
    engine.ResumeFromRestart();
    StepMany(engine, new PlayerInput(Vector2.UnitX, ActionDown: true), 600);
    Assert(state.IsMatchOver && state.IsBallOutOfPlay, "A finished match should stay finished.");
    Assert(state.ClockSeconds == clockAtFullTime, "The clock should not run after full time.");
    Assert(engine.CurrentSnapshot.IsMatchOver && engine.CurrentSnapshot.Period == 2, "The snapshot should report the result state.");
}

static void HalfTimeInterruptsLivePlayCleanly()
{
    var first = RunShortMatchWithLiveAi();
    Assert(first == RunShortMatchWithLiveAi(), "A full short match should replay identically.");
}

static string RunShortMatchWithLiveAi()
{
    // Five-second halves end in the middle of passes, dribbles and held shots.
    var engine = MatchEngine.CreateDefault(PhysicsTuning.Default with { HalfLengthSeconds = 5f });
    var computerPlayers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var state = engine.State;
    var sawHalfTime = false;
    for (var tick = 0; tick < 2000 && !state.IsMatchOver; tick++)
    {
        var angle = tick * 0.05f;
        var move = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        engine.StepTick(new PlayerInput(move, tick % 90 < (tick % 180 < 90 ? 3 : 20)), computerPlayers);
        if (!sawHalfTime && state.LastEvent.Type == MatchEventType.HalfTime)
        {
            sawHalfTime = true;
            var taker = state.Players.Single(player => player.HasPossession);
            Assert(taker.Team == TeamSide.Away && state.Ball.PossessorId == taker.Id, "Away should hold the ball at half-time.");
            Assert(state.Ball.Position == Vector2.Zero && state.Ball.Height == 0f, "The ball should be on the centre spot.");
            Assert(
                state.Players.Where(player => player.Id != taker.Id).All(player => StandsForKickoff(engine, player)),
                "Everyone else should be back at their kickoff position.");
        }
    }

    Assert(sawHalfTime, "The match should reach half-time.");
    Assert(state.IsMatchOver && state.Period == 2, "The match should reach full time.");
    Assert(state.Players.Count(player => player.HasPossession) <= 1, "At most one player may hold the ball at full time.");
    return $"t{state.Tick} {state.HomeScore}-{state.AwayScore} {state.ClockSeconds:R} "
        + string.Join(";", state.Players.Select(player => $"{player.Id}:{player.Position:R}"));
}

static (MatchEngine Engine, ComputerPlayerController Computers, PlayerState Shooter) CreateShootingChance(
    float distanceFromGoalLine,
    Vector2? blockerOffset = null,
    float lateralOffset = 2f)
{
    var setup = MatchEngine.CreateDefault();
    var state = setup.State;
    var shooter = state.Players.Single(player => player.Id == 10);
    shooter.Position = new Vector2(state.Field.Left + distanceFromGoalLine, lateralOffset);
    foreach (var defender in state.Players.Where(player => player.Team == TeamSide.Home && player.Role == PlayerRole.Outfield))
    {
        defender.Position = new Vector2(state.Field.Right - 3f, defender.Id - 5f);
    }

    if (blockerOffset is Vector2 offset)
    {
        state.Players.Single(player => player.Id == 1).Position = shooter.Position + offset;
    }

    GivePossession(setup, shooter);

    // A new engine over the edited state starts from a fresh snapshot, which is what the brains read.
    var engine = new MatchEngine(setup.State, setup.Tuning);
    return (engine, ComputerPlayerController.CreateDefault(engine.CurrentSnapshot), shooter);
}

static void ComputerCarrierShootsFromRangeAndLeavesTheShotAlone()
{
    var (engine, computers, shooter) = CreateShootingChance(distanceFromGoalLine: 8f);
    var state = engine.State;

    engine.StepTick(PlayerInput.Empty, computers);
    Assert(
        computers.LastDecisions[shooter.Id].Kind == PlayerInstructionKind.ShootAtGoal,
        $"Expected a shot, got {computers.LastDecisions[shooter.Id].Kind}.");

    var guard = 0;
    while (shooter.HasPossession && guard++ < engine.Tuning.TapPassMaxTicks + 4)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(
            !shooter.HasPossession || computers.LastDecisions[shooter.Id].Input.ActionDown,
            "The button should stay down until the shot leaves.");
    }

    Assert(state.Ball.PossessorId is null, "The held button should release a shot.");
    Assert(
        state.Ball.Velocity.Length() > engine.Tuning.PassSpeedPerTick * 1.3f && state.Ball.Velocity.X < 0f,
        "The ball should leave at shot pace toward the Home goal.");
    Assert(
        MathF.Abs(ProjectedYAtX(state.Ball, state.Field.Left)) < state.Field.GoalWidth * 0.5f,
        "The shot should be on target.");

    for (var tick = 0; tick < ShootAtGoalInstruction.FollowThroughTicks; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        if (state.Ball.IsPossessed || state.IsBallOutOfPlay)
        {
            break;
        }

        var decision = computers.LastDecisions[shooter.Id];
        Assert(
            decision.Kind == PlayerInstructionKind.ShootAtGoal && decision.Input.Move == Vector2.Zero && !decision.Input.ActionDown,
            "The shooter should keep the stick neutral while the shot can still be bent.");
        Assert(state.Ball.CurveSpinZ == 0f, "A computer shot should not pick up accidental curve.");
    }
}

// A computer shot with nobody but the goalkeeper in the way and an opponent at his back: where the ball was going to cross the goal line as it
// left the foot, and the ball two ticks later, before the goalkeeper has it.
static (float StruckY, float EndY, float Spin, float VerticalVelocity) ShootWithTouch(TeamSide team, ShotTouch touch, float distance, float lateral)
{
    var setup = MatchEngine.CreateDefault(userControlledTeam: null);
    var state = setup.State;
    var attack = team == TeamSide.Home ? 1f : -1f;
    var goalX = attack * state.Field.Right;
    var shooter = state.Players.First(player => player.Team == team && player.Role == PlayerRole.Outfield);
    foreach (var other in state.Players.Where(player => player.Role == PlayerRole.Outfield))
    {
        other.Position = new Vector2(-attack * 12f, other.Id - 5f);
    }

    shooter.Position = new Vector2(goalX - attack * distance, lateral);
    // Somebody at his back, or from distance he would carry the ball closer first.
    state.Players.First(player => player.Team != team && player.Role == PlayerRole.Outfield).Position =
        shooter.Position + new Vector2(-attack * 1.8f, 0f);
    GivePossession(setup, shooter);
    var engine = new MatchEngine(state, setup.Tuning, userControlledTeam: null);
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    computers.SetShotTouch(team, touch);
    var nobody = new Dictionary<int, PlayerInput>();
    void Step() => engine.StepTick(computers.CreateControlFrame(engine.CurrentSnapshot, nobody));
    for (var tick = 0; tick < 60 && shooter.HasPossession; tick++)
    {
        Step();
    }

    Assert(!state.Ball.IsPossessed && state.Ball.Velocity.X * attack > 0f, $"{team} should have shot.");
    var struckY = ProjectedYAtX(state.Ball, goalX);
    Step();
    var verticalVelocity = state.Ball.VerticalVelocity;
    var spin = state.Ball.CurveSpinZ;
    Step();
    Step();
    return (struckY, ProjectedYAtX(state.Ball, goalX), spin, verticalVelocity);
}

static void ComputerCurlsShotTowardsPost()
{
    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        foreach (var side in new[] { -1f, 1f })
        {
            var plain = ShootWithTouch(team, ShotTouch.None, 9f, side * 0.9f);
            var curled = ShootWithTouch(team, ShotTouch.Curl, 9f, side * 0.9f);
            Assert(plain.StruckY * side is > 0.6f and < 1.2f, $"{team}: the shot should start within the goalkeeper's reach: {plain.StruckY}.");
            Assert(plain.Spin == 0f && curled.Spin != 0f, $"{team}: only the touch that curls should spin the ball.");
            Assert(curled.EndY * side > plain.EndY * side + 0.05f, $"{team}: the curl should go out towards the nearer post: {plain.EndY} to {curled.EndY}.");
            Assert(MathF.Abs(curled.EndY) < 1.5f, $"{team}: the curl should stay inside the post: {curled.EndY}.");
        }

        Assert(ShootWithTouch(team, ShotTouch.Curl, 9f, 2f).Spin == 0f, $"{team}: a shot already close to the post should be left alone.");
        var farPost = ShootWithTouch(team, ShotTouch.Curl, 8f, 7f);
        Assert(farPost is { StruckY: < -0.6f and > -1.2f, Spin: 0f }, $"{team}: a shot from the side at the far post should be left alone: {farPost.StruckY}.");
        Assert(ShootWithTouch(team, ShotTouch.Curl, 9f, 0f).Spin == 0f, $"{team}: a shot down the middle should be left alone.");
    }
}

static void ComputerLiftsShotFromDistance()
{
    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        var plain = ShootWithTouch(team, ShotTouch.None, 11f, 2f);
        Assert(ShootWithTouch(team, ShotTouch.Curl, 11f, 2f) == plain, $"{team}: a touch that only curls should not lift.");
        var lifted = ShootWithTouch(team, ShotTouch.CurlAndLift, 11f, 2f);
        Assert(lifted.VerticalVelocity > plain.VerticalVelocity + 0.05f && lifted.Spin == 0f, $"{team}: a shot from distance should be lifted: {plain.VerticalVelocity} to {lifted.VerticalVelocity}.");
        Assert(
            ShootWithTouch(team, ShotTouch.CurlAndLift, 7f, 2f) == ShootWithTouch(team, ShotTouch.None, 7f, 2f),
            $"{team}: a shot from close in should stay low.");
    }
}

static void ComputerCarrierDoesNotShootFromDistanceOrThroughDefender()
{
    var (farEngine, farComputers, farShooter) = CreateShootingChance(distanceFromGoalLine: 16f);
    farEngine.StepTick(PlayerInput.Empty, farComputers);
    Assert(
        farComputers.LastDecisions[farShooter.Id].Kind != PlayerInstructionKind.ShootAtGoal,
        "A carrier outside shooting range should not shoot.");

    var (blockedEngine, blockedComputers, blockedShooter) = CreateShootingChance(
        distanceFromGoalLine: 8f,
        blockerOffset: new Vector2(-2.5f, -0.6f));
    blockedEngine.StepTick(PlayerInput.Empty, blockedComputers);
    Assert(
        blockedComputers.LastDecisions[blockedShooter.Id].Kind != PlayerInstructionKind.ShootAtGoal,
        "A carrier with a defender in the shooting lane should not shoot.");

    var (wideEngine, wideComputers, wideShooter) = CreateShootingChance(distanceFromGoalLine: 1.2f, lateralOffset: 8.5f);
    wideEngine.StepTick(PlayerInput.Empty, wideComputers);
    Assert(
        wideComputers.LastDecisions[wideShooter.Id].Kind != PlayerInstructionKind.ShootAtGoal,
        "A carrier near the corner should not shoot across the face of goal.");
}

static void ComputerPresserSlidesAtCarrierWithinReach()
{
    var (farEngine, farComputers, farPresser) = CreatePressingDuel(presserDistance: 5f);
    farEngine.StepTick(PlayerInput.Empty, farComputers);
    Assert(
        farComputers.LastDecisions[farPresser.Id].Kind == PlayerInstructionKind.PressureBallCarrier
            && !farComputers.LastDecisions[farPresser.Id].Input.ActionDown,
        "A presser out of reach should close down without sliding.");
    Assert(!farPresser.IsSliding, "A presser out of reach should stay on their feet.");

    var (engine, computers, presser) = CreatePressingDuel(presserDistance: PressureBallCarrierInstruction.TackleRange - 0.2f);
    for (var tick = 0; tick < PressureBallCarrierInstruction.JockeyTicksBeforeTackle; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(!presser.IsSliding, "The presser should shadow the carrier before committing to a slide.");
    }

    engine.StepTick(PlayerInput.Empty, computers);
    Assert(
        computers.LastDecisions[presser.Id].Kind == PlayerInstructionKind.PressureBallCarrier
            && computers.LastDecisions[presser.Id].Input.ActionDown,
        "A presser who has shadowed a carrier within reach should press the button.");
    Assert(presser.IsSliding, "The press should start a slide, the same tackle a human has.");

    // The stick-and-button grammar has no other tackle, and one press must not become a string of slides.
    for (var tick = 0; tick < 60; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(
            !computers.LastDecisions[presser.Id].Input.ActionDown
                || computers.LastDecisions[presser.Id].Kind != PlayerInstructionKind.PressureBallCarrier,
            "The presser should not slide again straight away.");
    }
}

static void SlideThroughCarriersBackIsFoul()
{
    foreach (var sliderTeam in new[] { TeamSide.Home, TeamSide.Away })
    {
        var (engine, slider, carrier) = CreateSlideFromBehind(PhysicsTuning.Default, sliderTeam);
        engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
        StepMany(engine, PlayerInput.Empty, 8);

        var state = engine.State;
        Assert(
            state.IsBallOutOfPlay && state.LastEvent.Type == MatchEventType.Foul && state.LastEvent.Restart == RestartKind.FreeKick,
            "A slide from behind that cannot reach the ball should stop play for a free kick.");
        Assert(state.LastEvent.Team == carrier.Team, "The free kick goes to the team of the player who was fouled.");
        Assert(carrier.HasPossession, "The fouled player should stand over the ball to take the kick.");
        Assert(!slider.IsSliding, "The player who fouled should not keep sliding through the stoppage.");
        Assert(
            Vector2.Distance(slider.Position, carrier.Position) >= engine.Tuning.RestartOpponentDistance - 0.01f,
            "The player who fouled should be moved back from the free kick.");

        StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
        Assert(!state.IsBallOutOfPlay && carrier.HasPossession, "Play should resume on its own with the fouled team in possession.");
    }

    // The rule's own number switches it off: the same slide then wins the ball as before.
    var (offEngine, _, offCarrier) = CreateSlideFromBehind(PhysicsTuning.Default with { SlideFoulBehindDot = 2f }, TeamSide.Home);
    offEngine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    StepMany(offEngine, PlayerInput.Empty, 8);
    Assert(
        !offEngine.State.IsBallOutOfPlay && !offCarrier.HasPossession,
        "With the foul rule switched off a slide from behind should knock the ball loose.");

    // From behind but with the ball within reach is a fair tackle.
    var (nearEngine, _, nearCarrier) = CreateSlideFromBehind(PhysicsTuning.Default, TeamSide.Home, ballLead: -0.5f);
    nearEngine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    StepMany(nearEngine, PlayerInput.Empty, 8);
    Assert(
        !nearEngine.State.IsBallOutOfPlay && !nearCarrier.HasPossession,
        "A slide from behind that reaches the ball should win it without a foul.");

    var (ownEngine, _, _) = CreateSlideFromBehind(PhysicsTuning.Default, TeamSide.Home, sameTeam: true);
    ownEngine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    StepMany(ownEngine, PlayerInput.Empty, 8);
    Assert(!ownEngine.State.IsBallOutOfPlay, "Sliding into a team-mate should not earn the team a free kick.");
}

static (MatchEngine Engine, PlayerState Slider, PlayerState Carrier) CreateSlideFromBehind(
    PhysicsTuning tuning,
    TeamSide sliderTeam,
    float? ballLead = null,
    bool sameTeam = false)
{
    PlayerState Create(int id, TeamSide team, Vector2 position) => new(id, team.ToString(), team, position)
    {
        Facing = Azimuth.East,
        Attributes = new PlayerAttributes(8, 8, 8, 8, 8, 8, 8),
        Radius = tuning.PlayerRadius,
        MaxSpeedPerTick = tuning.PlayerMaxSpeedPerTick,
        AccelerationPerTick = tuning.PlayerAccelerationPerTick,
        FrictionPerTick = tuning.PlayerFrictionPerTick
    };

    var slider = Create(1, sliderTeam, Vector2.Zero);
    var carrier = Create(2, (sliderTeam == TeamSide.Home) == sameTeam ? TeamSide.Home : TeamSide.Away, new Vector2(2f, 0f));
    carrier.HasPossession = true;
    var ball = new BallState
    {
        Radius = tuning.BallRadius,
        Position = carrier.Position + carrier.Facing.ToUnitVector() * (ballLead ?? tuning.DribbleLeadDistance),
        PossessorId = carrier.Id
    };
    var engine = new MatchEngine(
        new MatchState(FieldDimensions.Default, new[] { slider, carrier }, ball, activePlayerId: slider.Id),
        tuning,
        userControlledTeam: sliderTeam);
    return (engine, slider, carrier);
}

// Away's person slides through the back of a Home carrier who stands at the spot facing Away's goal.
static MatchEngine AwayFoulsHomeCarrierAt(Vector2 at, MatchEngine? engine = null)
{
    engine ??= MatchEngine.CreateDefault(userControlledTeam: TeamSide.Away);
    var state = engine.State;
    var carrier = state.Players.First(player => player.Team == TeamSide.Home && !player.IsGoalkeeper);
    var slider = state.Players.Single(player => player.Id == state.ActivePlayerId);
    carrier.Position = at;
    carrier.Facing = Azimuth.East;
    carrier.Velocity = Vector2.Zero;
    slider.Position = at - new Vector2(2f, 0f);
    slider.Facing = Azimuth.East;
    slider.Velocity = Vector2.Zero;
    GivePossession(engine, carrier);
    engine.StepTick(new PlayerInput(Vector2.Zero, ActionDown: true));
    for (var tick = 0; tick < 12 && !state.IsBallOutOfPlay; tick++)
    {
        engine.StepTick(PlayerInput.Empty);
    }

    Assert(state.LastEvent.Type == MatchEventType.Foul, $"The slide at {at} should be a foul, got {state.LastEvent.Type}.");
    return engine;
}

static void FoulInAreaIsPenaltyAndBooking()
{
    var engine = AwayFoulsHomeCarrierAt(new Vector2(14.8f, 0.5f));
    var state = engine.State;
    Assert(state.LastEvent is { Restart: RestartKind.Penalty, Team: TeamSide.Home }, $"Expected a penalty to Home, got {state.LastEvent.Restart}.");
    Assert(engine.LastCard is { Team: TeamSide.Away, Red: false }, $"The foul should be a yellow card for Away, got {engine.LastCard}.");
    var booked = state.Players.Single(player => player.Team == TeamSide.Away && player.ShirtNumber == engine.LastCard.Shirt && !player.IsGoalkeeper);
    Assert(engine.OnYellow(booked.Id), "The fouler should be on a yellow card.");
    Assert(state.Players.Count == 10, "A yellow card should send nobody off.");
}

static void DuelGoalkeeperIsHeldToFourSeconds()
{
    var engine = MatchEngine.CreateDefault();
    engine.StartDuel();
    var state = engine.State;
    var goalkeeper = state.Players.Single(player => player.Team == TeamSide.Away && player.IsGoalkeeper);
    ClearPossession(engine);
    state.Ball.Position = goalkeeper.Position - new Vector2(0.5f, 0f);
    state.Ball.Height = 0f;
    engine.StepTick(PlayerInput.Empty);
    Assert(state.Ball.PossessorId == goalkeeper.Id, "Test setup should result in an Away goalkeeper catch.");

    // Without a duel a computer's goalkeeper releases after GoalkeeperAiDistributionDelayTicks.
    StepMany(engine, PlayerInput.Empty, engine.Tuning.GoalkeeperUserDistributionTimeoutTicks - 1);
    Assert(goalkeeper.HasPossession && !state.IsBallOutOfPlay, "Red's goalkeeper should wait for Red's person for four seconds.");
    engine.StepTick(PlayerInput.Empty);
    Assert(
        state.LastEvent is { Type: MatchEventType.FourSeconds, Restart: RestartKind.IndirectFreeKick, Team: TeamSide.Home },
        $"Holding it longer should give Home an indirect free kick, got {state.LastEvent}.");
}

static void DuelPersonTakesKickoff()
{
    var engine = MatchEngine.CreateDefault(startWithKickoff: true);
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var state = engine.State;
    engine.StartDuel();
    var blue = new PlayerInputBuffer();
    var red = new PlayerInputBuffer();
    void Tick(bool redButton = false)
    {
        blue.Capture(PlayerInput.Empty);
        red.Capture(new PlayerInput(Vector2.Zero, redButton));
        engine.Step(engine.Tuning.TickSeconds, blue, computers, redBuffer: red);
    }

    // Home leaves its kickoff untaken, so it goes to Away, whose taker is then Red's person.
    for (var tick = 0; tick < 1200 && state.LastEvent is not { Restart: RestartKind.Kickoff, Team: TeamSide.Away }; tick++)
    {
        Tick();
    }

    for (var tick = 0; tick < 1200 && state.IsBallOutOfPlay; tick++)
    {
        Tick();
    }

    var taker = state.Players.Single(player => player.HasPossession);
    Assert(taker.Team == TeamSide.Away && engine.RedId == taker.Id, $"Red's person should have the Away kickoff taker, has {engine.RedId} and the taker is {taker.Id}.");
    Assert(taker.Facing == Azimuth.West, $"A person's taker faces forward, got {taker.Facing}.");
    Assert(
        !state.Players.Any(player => player.Team == TeamSide.Home && IsInsideCentreCircle(engine, player)),
        "Home should wait outside the centre circle.");

    Tick(redButton: true);
    Tick(redButton: true);
    for (var tick = 0; tick < 90 && (state.Ball.PossessorId is null || state.Ball.PossessorId == taker.Id); tick++)
    {
        Tick();
    }

    var receiver = state.Players.Single(player => player.HasPossession);
    Assert(receiver.Team == TeamSide.Away && receiver.Id != taker.Id, $"A tap should pass to a team-mate, the ball is with {receiver.Id}.");
    Assert(engine.RedId == receiver.Id, "Red's person should have the receiver.");
}

static void FoulInAreaIsPenalty()
{
    var engine = AwayFoulsHomeCarrierAt(new Vector2(14.8f, 0.5f));
    var state = engine.State;
    var mark = new Vector2(state.Field.Right - state.Field.PenaltyMarkDistance, 0f);
    var taker = state.Players.Single(player => player.HasPossession);
    var takerSpot = taker.Position;
    bool Waits(PlayerState player) =>
        player.Position.X <= mark.X + 0.001f
        && Vector2.Distance(player.Position, mark) >= engine.Tuning.RestartOpponentDistance + player.Radius - 0.001f;

    Assert(state.LastEvent is { Restart: RestartKind.Penalty, Team: TeamSide.Home }, $"Expected a penalty to Home, got {state.LastEvent.Restart}.");
    Assert(state.AwayFouls == 1 && state.HomeFouls == 0, "The foul should count against Away.");
    Assert(state.Ball.Position == mark, "The ball goes on the penalty mark.");
    Assert(
        taker.Team == TeamSide.Home && taker.Facing == Azimuth.East && Vector2.Distance(takerSpot, mark - new Vector2(engine.Tuning.DribbleLeadDistance, 0f)) < 0.001f,
        "A Home player stands behind the ball facing the goal.");
    foreach (var other in state.Players.Where(player => !player.IsGoalkeeper && player.Id != taker.Id))
    {
        Assert(Waits(other), $"Player {other.Id} should wait behind the ball, five metres from it.");
    }

    // The stick only aims, whoever takes it, and Away's person cannot get ahead of the ball or near it.
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    for (var tick = 0; tick < engine.Tuning.RestartDelayTicks + 100; tick++)
    {
        var person = state.Players.Single(player => player.Id == state.ActivePlayerId);
        var inputs = new Dictionary<int, PlayerInput>
        {
            [taker.Id] = new(new Vector2(1f, 0f), ActionDown: false),
            [person.Id] = new(Vector2.Normalize(new Vector2(state.Field.Right, 0f) - person.Position), tick % 40 < 20),
        };
        engine.StepTick(computers.CreateControlFrame(engine.CurrentSnapshot, inputs));
        Assert(taker.Position == takerSpot && taker.HasPossession, $"The taker should stay on the spot with the ball (tick {tick}).");
        Assert(Waits(person), $"A person's player should be held behind the ball (tick {tick}).");
    }

    // A held button shoots, and then everyone is free.
    for (var tick = 0; tick < 60 && taker.HasPossession; tick++)
    {
        var inputs = new Dictionary<int, PlayerInput> { [taker.Id] = new(new Vector2(1f, 0f), ActionDown: true) };
        engine.StepTick(computers.CreateControlFrame(engine.CurrentSnapshot, inputs));
    }

    Assert(!taker.HasPossession && state.Ball.Velocity.X > 0f, "Holding the button should shoot the penalty at the goal.");

    // Not taken in four seconds: a free kick to the defending team.
    engine = AwayFoulsHomeCarrierAt(new Vector2(14.8f, 0.5f));
    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + engine.Tuning.RestartProtectionTicks);
    Assert(
        engine.State.LastEvent is { Type: MatchEventType.FourSeconds, Restart: RestartKind.FreeKick, Team: TeamSide.Away },
        "A penalty not taken in four seconds should become the defending team's free kick.");
}

static void SixthFoulOfHalfIsTenMetreKick()
{
    var engine = AwayFoulsHomeCarrierAt(new Vector2(5f, 0.5f));
    var state = engine.State;
    Assert(state.LastEvent.Restart == RestartKind.FreeKick && state.AwayFouls == 1, "A first foul outside the area is a free kick.");

    state.AwayFouls = engine.Tuning.AccumulatedFoulLimit - 1;
    // Each foul is somewhere new: the last free kick was never played, so its spot is still guarded.
    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
    AwayFoulsHomeCarrierAt(new Vector2(5f, -5f), engine);
    Assert(state.LastEvent.Restart == RestartKind.FreeKick, "The fifth foul is still a free kick.");

    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
    AwayFoulsHomeCarrierAt(new Vector2(5f, 0.5f), engine);
    var mark = new Vector2(state.Field.Right - state.Field.SecondPenaltyMarkDistance, 0f);
    var taker = state.Players.Single(player => player.HasPossession);
    Assert(state.LastEvent is { Restart: RestartKind.TenMetreKick, Team: TeamSide.Home }, $"The sixth foul should be a 10 m kick, got {state.LastEvent.Restart}.");
    Assert(state.Ball.Position == mark, "A foul further out is punished from the second penalty mark.");
    foreach (var other in state.Players.Where(player => !player.IsGoalkeeper && player.Id != taker.Id))
    {
        Assert(
            other.Position.X <= mark.X + 0.001f
                && Vector2.Distance(other.Position, mark) >= engine.Tuning.RestartOpponentDistance + other.Radius - 0.001f,
            $"Player {other.Id} should wait behind the ball: there is no wall at a 10 m kick.");
    }

    // A foul nearer the goal than the mark, but outside the area, is punished from where it happened.
    var near = new Vector2(13f, 6f);
    var later = MatchEngine.CreateDefault(userControlledTeam: TeamSide.Away);
    later.State.AwayFouls = engine.Tuning.AccumulatedFoulLimit + 1;
    AwayFoulsHomeCarrierAt(near, later);
    Assert(
        later.State.LastEvent.Restart == RestartKind.TenMetreKick && later.State.Ball.Position == near,
        $"A seventh foul 7 m out should be kicked from there, got {later.State.LastEvent.Restart} at {later.State.Ball.Position}.");

    // Half-time wipes the count.
    StepMany(engine, PlayerInput.Empty, engine.Tuning.RestartDelayTicks + 1);
    state.ClockSeconds = engine.Tuning.HalfLengthSeconds - 0.001f;
    engine.StepTick(PlayerInput.Empty);
    Assert(state.Period == 2 && state.AwayFouls == 0, "The foul count should start again in the second half.");
}

static void ComputerTakerShootsSpotKicksInTime()
{
    foreach (var (at, fouls, kind) in new[]
             {
                 (new Vector2(14.8f, 0.5f), 0, RestartKind.Penalty),
                 (new Vector2(5f, 0.5f), 5, RestartKind.TenMetreKick),
                 (new Vector2(13f, 6f), 5, RestartKind.TenMetreKick),
                 // Beside the goal line the goal is nearly side-on: no shooting chance in open play.
                 (new Vector2(18.5f, 9f), 5, RestartKind.TenMetreKick),
             })
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: TeamSide.Away);
        engine.State.AwayFouls = fouls;
        AwayFoulsHomeCarrierAt(at, engine);
        Assert(engine.State.LastEvent.Restart == kind, $"Expected {kind}, got {engine.State.LastEvent.Restart}.");
        AssertTakerShootsAtGoal(engine, $"{kind} at {at}");
    }
}

static void ComputerTakerShootsFreeKickInRange()
{
    var at = new Vector2(9.6f, 3f);
    var engine = AwayFoulsHomeCarrierAt(at);
    Assert(engine.State.LastEvent.Restart == RestartKind.FreeKick, $"Expected a free kick, got {engine.State.LastEvent.Restart}.");
    ClearTheWayToAwaysGoal(engine);
    AssertTakerShootsAtGoal(engine, $"free kick at {at}");
}

static void ComputerTakerPassesFreeKickOutOfRangeOrBlocked()
{
    foreach (var (at, blocked) in new[] { (new Vector2(2f, 3f), false), (new Vector2(9.6f, 3f), true) })
    {
        var engine = AwayFoulsHomeCarrierAt(at);
        var state = engine.State;
        ClearTheWayToAwaysGoal(engine);
        if (blocked)
        {
            state.Players.First(player => player.Team == TeamSide.Away && !player.IsGoalkeeper && player.Id != state.ActivePlayerId)
                .Position = new Vector2(15.2f, 1.4f);
        }

        var (shots, passes) = PlayRestartToTheKick(engine);
        Assert(shots == 0 && passes == 1, $"A free kick at {at} (blocked: {blocked}) should be passed, got {shots} shots and {passes} passes.");
    }
}

static void ComputerKickInTakerNearGoalDoesNotShoot()
{
    // In range and in front of Home's goal, with an opponent as near as allowed: in open play this player shoots.
    var engine = PutBallOut(TeamSide.Home, new Vector2(FieldDimensions.Default.Left + 6f, FieldDimensions.Default.Top - 1f));
    foreach (var other in engine.State.Players.Where(player => player.Team == TeamSide.Home && !player.IsGoalkeeper))
    {
        other.Position = new Vector2(other.Id == 2 ? -11f : 5f, other.Id == 2 ? -5f : other.Id - 5f);
    }

    var (shots, passes) = PlayRestartToTheKick(engine);
    Assert(shots == 0 && passes == 1, $"A kick-in in shooting range is passed, got {shots} shots and {passes} passes.");
}

static void ClearTheWayToAwaysGoal(MatchEngine engine)
{
    foreach (var other in engine.State.Players.Where(player => player.Team == TeamSide.Away && !player.IsGoalkeeper))
    {
        other.Position = new Vector2(-5f, other.Id - 5f);
    }
}

// Runs a computer's restart until its taker has kicked the ball, and counts the kicks by kind.
static (int Shots, int Passes) PlayRestartToTheKick(MatchEngine engine)
{
    var state = engine.State;
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var taker = state.Players.Single(player => player.HasPossession);
    var (shots, passes) = (0, 0);
    var given = state.LastEvent;
    for (var tick = 0; tick < engine.Tuning.RestartDelayTicks + engine.Tuning.RestartProtectionTicks + 5 && taker.HasPossession; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(state.LastEvent == given || state.LastEvent.Type != MatchEventType.FourSeconds, "A computer taker should not run out the count.");
        shots += state.FeedbackEvents.Count(feedback => feedback.Type == GameplayFeedbackType.ShotContact);
        passes += state.FeedbackEvents.Count(feedback => feedback.Type == GameplayFeedbackType.PassContact);
    }

    return (shots, passes);
}

static void AssertTakerShootsAtGoal(MatchEngine engine, string what)
{
    var (shots, passes) = PlayRestartToTheKick(engine);
    Assert(shots == 1 && passes == 0, $"A computer should shoot the {what}, got {shots} shots and {passes} passes.");
    var (ball, field) = (engine.State.Ball, engine.State.Field);
    Assert(ball.Velocity.X > 0.0001f, $"The {what} should go towards the goal line.");
    var crossing = ball.Position.Y + ball.Velocity.Y * (field.Right - ball.Position.X) / ball.Velocity.X;
    Assert(MathF.Abs(crossing) < field.GoalWidth / 2f, $"The {what} should go between the posts, crosses at {crossing}.");
}

static void ComputerPresserDoesNotSlideThroughCarriersBack()
{
    var (engine, computers, presser) = CreatePressingDuel(
        presserDistance: PressureBallCarrierInstruction.TackleRange - 0.2f,
        carrierShieldsBall: true);
    var carrier = engine.State.Players.Single(player => player.Id == engine.State.ActivePlayerId);

    // The carrier is a person's player given no input: someone standing still with their back to the presser.
    for (var tick = 0; tick < 120 && carrier.HasPossession; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        Assert(
            !computers.LastDecisions[presser.Id].Input.ActionDown && !presser.IsSliding,
            "A presser behind a carrier who shields the ball should not slide through their back.");
    }

    Assert(
        !carrier.HasPossession && engine.State.LastEvent.Type != MatchEventType.Foul,
        "The presser should step round and take the ball on their feet, so shielding it is not a way to keep it for ever.");
}

static (MatchEngine Engine, ComputerPlayerController Computers, PlayerState Presser) CreatePressingDuel(float presserDistance, bool carrierShieldsBall = false)
{
    var setup = MatchEngine.CreateDefault();
    var state = setup.State;
    var carrier = state.Players.Single(player => player.Id == state.ActivePlayerId);
    var presser = state.Players.Single(player => player.Id == 10);
    foreach (var other in state.Players.Where(player => player.Team == TeamSide.Away && player.Role == PlayerRole.Outfield && player.Id != presser.Id))
    {
        other.Position = new Vector2(state.Field.Right - 3f, other.Id - 5f);
    }

    carrier.Position = Vector2.Zero;
    // Side-on to the presser, or with their back to the presser and the ball beyond their body.
    carrier.Facing = carrierShieldsBall ? Azimuth.West : Azimuth.North;
    GivePossession(setup, carrier);
    presser.Position = new Vector2(presserDistance, 0f);
    presser.Facing = Azimuth.West;
    var engine = new MatchEngine(setup.State, setup.Tuning);
    return (engine, ComputerPlayerController.CreateDefault(engine.CurrentSnapshot), presser);
}

static void ReleasingButtonWithoutBallDoesNotStealIt()
{
    var engine = MatchEngine.CreateDefault();
    var state = engine.State;
    var holder = state.Players.Single(player => player.HasPossession);
    var thief = state.Players.Single(player => player.Id == 10);

    StepMany(engine, new PlayerInput(Vector2.Zero, ActionDown: true), 3);
    Assert(holder.HasPossession, "The holder should still be winding up.");

    thief.Position = holder.Position + new Vector2(1.5f, 0f);
    GivePossession(engine, thief);
    engine.StepTick(PlayerInput.Empty);

    Assert(thief.HasPossession && !holder.HasPossession, "Letting go of the button must not win the ball back.");
    Assert(!holder.IsSliding, "Letting go of the button must not start a slide.");
}

static void GoalkeeperGuardsFromInsideOwnArea()
{
    foreach (var ballOffset in new[] { new Vector2(7f, 6f), new Vector2(3.5f, -5.7f), new Vector2(1f, 8.9f), new Vector2(18f, 0f), new Vector2(30f, -7f) })
    {
        var engine = MatchEngine.CreateDefault();
        var state = engine.State;
        var goalkeeper = state.Players.Single(player => player.Team == TeamSide.Home && player.IsGoalkeeper);
        var carrier = state.Players.Single(player => player.Id == 10);
        carrier.Position = new Vector2(state.Field.Left + ballOffset.X, ballOffset.Y);
        GivePossession(engine, carrier);

        StepMany(engine, PlayerInput.Empty, 240);

        Assert(
            state.Field.ContainsInPenaltyArea(TeamSide.Home, goalkeeper.Position),
            $"With the ball at {ballOffset} the goalkeeper should stay where it can use its hands, not at {goalkeeper.Position}.");
        Assert(
            MathF.Abs(goalkeeper.Position.Y) <= MathF.Abs(carrier.Position.Y) + 0.01f
                && MathF.Sign(goalkeeper.Position.Y) * MathF.Sign(carrier.Position.Y) >= 0f,
            $"With the ball at {ballOffset} the goalkeeper should stand between the ball and the goal centre.");
    }
}

static void SetGoalkeeperIsBeatenFromRangeButNotFromDistance()
{
    // Unopposed standing shots at a goalkeeper who has had time to set, from a grid of positions.
    // The bounds are a balance contract: goals must be possible, and never free from long range.
    var goals = 0;
    var shots = 0;
    foreach (var distance in new[] { 5f, 7f, 9f, 11f, 14f, 18f })
    {
        foreach (var lateral in new[] { 0f, 2f, 4f, 6f })
        {
            var scored = StandingShotScores(distance, lateral);
            shots++;
            goals += scored ? 1 : 0;
            Assert(!(scored && distance >= 18f), $"A shot from {distance} m should not beat a set goalkeeper.");
            Assert(!(scored && lateral == 0f && distance >= 7f), $"A shot straight at a set goalkeeper from {distance} m should be saved.");
        }
    }

    // Measured at 8 of 24 when written.
    Assert(
        goals >= 4 && goals <= 12,
        $"Expected a set goalkeeper to concede 4 to 12 of {shots} unopposed shots, got {goals}.");
}

static bool StandingShotScores(float distanceFromGoalLine, float lateralOffset)
{
    var engine = MatchEngine.CreateDefault();
    var state = engine.State;
    foreach (var other in state.Players.Where(player => player.Role == PlayerRole.Outfield && player.Id != 10))
    {
        other.Position = new Vector2(state.Field.Right - 2f, other.Id - 5f);
    }

    var shooter = state.Players.Single(player => player.Id == 10);
    shooter.Position = new Vector2(state.Field.Left + distanceFromGoalLine, lateralOffset);
    shooter.Facing = Azimuth.West;
    GivePossession(engine, shooter);
    for (var tick = 0; tick < 90; tick++)
    {
        engine.StepTick(PlayerControlFrame.Empty);
    }

    Assert(shooter.HasPossession, "The shooter should still have the ball once the goalkeeper has set.");
    var goalkeeper = state.Players.Single(player => player.Team == TeamSide.Home && player.IsGoalkeeper);
    var aim = new Vector2(state.Field.Left, goalkeeper.Position.Y > 0f ? -1.4f : 1.4f);
    var move = Vector2.Normalize(aim - shooter.Position);
    for (var tick = 0; tick < 200; tick++)
    {
        var input = tick < engine.Tuning.TapPassMaxTicks + 3 ? new PlayerInput(move, ActionDown: true) : PlayerInput.Empty;
        engine.StepTick(PlayerControlFrame.ForPlayer(shooter.Id, input));
        if (state.AwayScore > 0)
        {
            return true;
        }

        if (state.IsBallOutOfPlay || state.Ball.PossessorId is int possessorId && possessorId != shooter.Id)
        {
            return false;
        }
    }

    return false;
}

static void HalfCourtTeamWaitsAtHalfway()
{
    var engine = MatchEngine.CreateDefault(userControlledTeam: null);
    var state = engine.State;
    var carrier = state.Players.Single(player => player.Id == 4);
    var homeOutfielders = state.Players
        .Where(player => player.Team == TeamSide.Home && player.Role == PlayerRole.Outfield)
        .Select(player => player.Id)
        .ToArray();
    var pressure = new BallCarrierPressurePattern();
    var cover = new BallCarrierCoverPattern();

    Vector2 Target<T>(IPlayerPattern<T> pattern, Func<T, Vector2> pick, TeamTactic? tactic)
        where T : struct
    {
        var snapshot = MatchSnapshot.FromState(state);
        foreach (var id in homeOutfielders)
        {
            if (pattern.TryRecognize(new PlayerDecisionContext(snapshot, id, tactic), out var match))
            {
                return pick(match);
            }
        }

        throw new InvalidOperationException("Nobody took the job.");
    }

    // Home defends the left goal, so its halfway press line is x = 0. The carrier is deep in its own half.
    carrier.Position = new Vector2(12f, 3f);
    GivePossession(engine, carrier);
    Assert(Target(pressure, match => match.Target, null).X > 9f, "By default the presser should go to the carrier.");
    Assert(
        Target(pressure, match => match.Target, TeamTactic.HalfCourt).X <= 0f,
        "Told to wait at halfway, the presser should not cross it.");
    Assert(
        Target(cover, match => match.Target, TeamTactic.HalfCourt).X < Target(pressure, match => match.Target, TeamTactic.HalfCourt).X,
        "The cover should stay behind its presser.");

    var defaultFrame = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    var halfCourtFrame = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    halfCourtFrame.SetTactic(TeamSide.Home, TeamTactic.HalfCourt);
    var nobody = new Dictionary<int, PlayerInput>();
    var snapshotDeep = MatchSnapshot.FromState(state);
    defaultFrame.CreateControlFrame(snapshotDeep, nobody);
    halfCourtFrame.CreateControlFrame(snapshotDeep, nobody);
    Assert(
        homeOutfielders.Any(id => defaultFrame.LastDecisions[id].Input != halfCourtFrame.LastDecisions[id].Input),
        "The tactic should change what the team that was given it does.");

    // Now Home has the ball deep in its own half: only a tactic given to Away may change what Away does.
    var homeCarrier = state.Players.Single(player => player.Id == 1);
    homeCarrier.Position = new Vector2(-12f, 3f);
    GivePossession(engine, homeCarrier);
    var snapshotHomeBall = MatchSnapshot.FromState(state);
    int[] awayOutfielders = [4, 5, 6, 10];
    var plain = ComputerPlayerController.CreateDefault(snapshotHomeBall);
    var homeHalfCourt = ComputerPlayerController.CreateDefault(snapshotHomeBall);
    homeHalfCourt.SetTactic(TeamSide.Home, TeamTactic.HalfCourt);
    var awayHalfCourt = ComputerPlayerController.CreateDefault(snapshotHomeBall);
    awayHalfCourt.SetTactic(TeamSide.Away, TeamTactic.HalfCourt);
    plain.CreateControlFrame(snapshotHomeBall, nobody);
    homeHalfCourt.CreateControlFrame(snapshotHomeBall, nobody);
    awayHalfCourt.CreateControlFrame(snapshotHomeBall, nobody);
    Assert(
        awayOutfielders.All(id => plain.LastDecisions[id] == homeHalfCourt.LastDecisions[id]),
        "A tactic given to one team should not change the other team.");
    Assert(
        awayOutfielders.Any(id => plain.LastDecisions[id] != awayHalfCourt.LastDecisions[id]),
        "The same tactic given to the defending team should change it.");

    // Once the carrier is inside the line, the tactic changes nothing.
    carrier.Position = new Vector2(-5f, 3f);
    GivePossession(engine, carrier);
    Assert(
        Target(pressure, match => match.Target, TeamTactic.HalfCourt) == Target(pressure, match => match.Target, null)
            && Target(cover, match => match.Target, TeamTactic.HalfCourt) == Target(cover, match => match.Target, null),
        "Inside the press line the team should press as it does by default.");

    // A loose ball is an emergency, wherever it is.
    ClearPossession(engine);
    state.Ball.Position = new Vector2(12f, 3f);
    state.Ball.Velocity = Vector2.Zero;
    var looseSnapshot = MatchSnapshot.FromState(state);
    Assert(
        homeOutfielders.Any(id => ComputerPlayerBrain.CreateDefault()
            .Decide(new PlayerDecisionContext(looseSnapshot, id, TeamTactic.HalfCourt)).Kind == PlayerInstructionKind.RecoverLooseBall),
        "A loose ball beyond the press line should still be chased.");
}

static void PushUpTeamMarksFurtherFromOwnGoal()
{
    var engine = MatchEngine.CreateDefault(userControlledTeam: null);
    var state = engine.State;
    var marking = new StructuredMarkingPattern();
    int[] homeOutfielders = [1, 2, 3, 9];
    int[] awayOutfielders = [4, 5, 6, 10];

    // Away's fixo has the ball deep in its own half and its team-mates are all in that half too.
    var carrier = state.Players.Single(player => player.Id == 4);
    carrier.Position = new Vector2(14f, 0f);
    GivePossession(engine, carrier);
    var snapshot = MatchSnapshot.FromState(state);

    Dictionary<int, float> MarkTargets(TeamTactic? tactic) => homeOutfielders
        .Where(id => marking.TryRecognize(new PlayerDecisionContext(snapshot, id, tactic), out _))
        .ToDictionary(
            id => id,
            id =>
            {
                marking.TryRecognize(new PlayerDecisionContext(snapshot, id, tactic), out var match);
                return match.Target.X;
            });

    var deep = MarkTargets(null);
    var up = MarkTargets(TeamTactic.PushUp);
    Assert(deep.Count == 2, $"Two players should mark while the other two press and cover (got {deep.Count}).");
    Assert(up.Keys.Order().SequenceEqual(deep.Keys.Order()), "Pushing up should not change who marks.");
    foreach (var (id, x) in deep)
    {
        Assert(
            MathF.Abs(up[id] - x - TeamTactic.PushUp.MarkersUpMetres) < 0.01f,
            $"Told to push up, a marker held back by its depth limit should stand that much further up ({x:0.0} m, pushed up {up[id]:0.0} m).");
    }

    // A marker whose opponent is deep in Home's half stands inside its limit: there only its anchor moves, so it
    // goes up by part of the distance.
    foreach (var attacker in state.Players.Where(player => player.Id is 5 or 6 or 10))
    {
        attacker.Position = new Vector2(-17f, attacker.Position.Y);
    }

    snapshot = MatchSnapshot.FromState(state);
    var deepInside = MarkTargets(null);
    var upInside = MarkTargets(TeamTactic.PushUp);
    Assert(deepInside.Count > 0, "Somebody should mark the attackers near Home's goal.");
    foreach (var (id, x) in deepInside)
    {
        var moved = upInside[id] - x;
        Assert(
            moved > 0.5f && moved < TeamTactic.PushUp.MarkersUpMetres - 0.5f,
            $"Inside its limit a marker told to push up should stand part of the way further up (moved {moved:0.0} m).");
    }

    // The tactic belongs to the team that was given it. Home has the ball, so Away is the team that marks.
    var homeCarrier = state.Players.Single(player => player.Id == 1);
    homeCarrier.Position = new Vector2(-14f, 0f);
    GivePossession(engine, homeCarrier);
    snapshot = MatchSnapshot.FromState(state);
    var nobody = new Dictionary<int, PlayerInput>();
    var plain = ComputerPlayerController.CreateDefault(snapshot);
    var homeUp = ComputerPlayerController.CreateDefault(snapshot);
    homeUp.SetTactic(TeamSide.Home, TeamTactic.PushUp);
    var awayUp = ComputerPlayerController.CreateDefault(snapshot);
    awayUp.SetTactic(TeamSide.Away, TeamTactic.PushUp);
    plain.CreateControlFrame(snapshot, nobody);
    homeUp.CreateControlFrame(snapshot, nobody);
    awayUp.CreateControlFrame(snapshot, nobody);
    Assert(
        awayOutfielders.All(id => plain.LastDecisions[id] == homeUp.LastDecisions[id]),
        "Home pushing up should not change what Away does.");
    Assert(
        awayOutfielders.Any(id => plain.LastDecisions[id].Input != awayUp.LastDecisions[id].Input),
        "Away pushing up should move one of Away's markers differently.");
}

static void TacticReachesTeammatesOfPersonsPlayer()
{
    // Home is the person's team. Their player is always the one who presses, so a tactic can only change the other three.
    var engine = MatchEngine.CreateDefault(userControlledTeam: TeamSide.Home);
    var state = engine.State;
    var carrier = state.Players.Single(player => player.Id == 4);
    carrier.Position = new Vector2(14f, 0f);
    GivePossession(engine, carrier);
    var snapshot = MatchSnapshot.FromState(state);
    var personsPlayer = snapshot.ActivePlayerId;
    var person = new Dictionary<int, PlayerInput> { [personsPlayer] = PlayerInput.Empty };
    var teammates = snapshot.Players
        .Where(player => player.Team == TeamSide.Home && player.Role == PlayerRole.Outfield && player.Id != personsPlayer)
        .Select(player => player.Id)
        .ToArray();
    Assert(teammates.Length == 3, "The person should hold one of Home's four outfielders.");

    IReadOnlyDictionary<int, PlayerDecision> Decide(TeamTactic tactic)
    {
        var controller = ComputerPlayerController.CreateDefault(snapshot);
        controller.SetTactic(TeamSide.Home, tactic);
        controller.CreateControlFrame(snapshot, person);
        return controller.LastDecisions;
    }

    var high = Decide(TeamTactic.HighPress);
    var half = Decide(TeamTactic.HalfCourt);
    var up = Decide(TeamTactic.PushUp);
    Assert(!high.ContainsKey(personsPlayer), "The computer should not decide for the person's player.");

    int[] Changed(IReadOnlyDictionary<int, PlayerDecision> other) =>
        teammates.Where(id => high[id].Input != other[id].Input).ToArray();

    var cover = teammates.Single(id => high[id].Kind == PlayerInstructionKind.CoverBallCarrier);
    Assert(
        Changed(half).SequenceEqual([cover]),
        $"Half court should change only the cover on a person's team (changed {string.Join(",", Changed(half))}).");
    Assert(
        Changed(up).Length > 0 && Changed(up).All(id => high[id].Kind == PlayerInstructionKind.MarkOpponent),
        $"Push up should change only the markers on a person's team (changed {string.Join(",", Changed(up))}).");
}

static void PatientCarrierKeepsBallLonger()
{
    var passer = TicksBeforePass(PlayerHabits.Passer);
    var usual = TicksBeforePass(PlayerHabits.Neutral);
    var runner = TicksBeforePass(PlayerHabits.Runner);
    Assert(
        passer < usual && usual < runner && runner < int.MaxValue,
        $"Every carrier should pass, later the more patient it is (passer {passer}, usual {usual}, runner {runner}).");
}

static void NervousCarrierRushesWhenItMatters()
{
    var calm = TicksBeforePass(PlayerHabits.Neutral, PlayerTraits.Neutral, period: 2);
    var nervous = TicksBeforePass(PlayerHabits.Neutral, PlayerTraits.Nervous, period: 2);
    var early = TicksBeforePass(PlayerHabits.Neutral, PlayerTraits.Nervous, period: 1);
    Assert(nervous < calm, $"A nervous carrier should pass sooner late in a level match (calm {calm}, nervous {nervous}).");
    Assert(early == TicksBeforePass(PlayerHabits.Neutral), $"Composure should not matter in the first half (nervous {early}).");
}

// An open Home ala in its own half with a free team-mate ahead; every computer player decides through the controller.
static int TicksBeforePass(PlayerHabits habits, PlayerTraits? traits = null, int period = 1)
{
    var engine = MatchEngine.CreateDefault(userControlledTeam: null);
    var state = engine.State;
    state.Period = period;
    var carrier = state.Players.Single(player => player.Id == 2);
    carrier.Position = new Vector2(-4f, 0f);
    carrier.Facing = Azimuth.East;
    foreach (var other in state.Players.Where(player => player.Id != carrier.Id && player.Role == PlayerRole.Outfield))
    {
        other.Position = new Vector2(other.Team == TeamSide.Home ? -12f : 16f, other.Id - 5f);
    }

    state.Players.Single(player => player.Id == 3).Position = new Vector2(4f, -3f);
    GivePossession(engine, carrier);
    var computers = ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
    computers.SetHabits(carrier.Id, habits);
    Assert(computers.HabitsOf(carrier.Id) == habits, "The controller should keep the habits it was given.");
    if (traits is not null)
    {
        computers.SetTraits(carrier.Id, traits);
    }

    var nobody = new Dictionary<int, PlayerInput>();
    for (var tick = 1; tick <= 180; tick++)
    {
        engine.StepTick(computers.CreateControlFrame(engine.CurrentSnapshot, nobody));
        if (computers.LastDecisions[carrier.Id] is { Kind: PlayerInstructionKind.RetainPossession, Input.ActionDown: true })
        {
            return tick;
        }
    }

    return int.MaxValue;
}

static void RiskyCarrierCarriesTowardGoal()
{
    var usual = CarryX(PlayerHabits.Neutral);
    var risky = CarryX(new PlayerHabits(forwardRisk: PlayerHabits.MaximumForwardRisk));
    Assert(risky > usual + 0.1f, $"A carrier who takes risks should carry further forward (usual {usual:0.00}, risky {risky:0.00}).");

    // Side on in its own half with a presser straight ahead: safe space is sideways, the goal is through the presser.
    static float CarryX(PlayerHabits habits)
    {
        var engine = MatchEngine.CreateDefault(userControlledTeam: null);
        var state = engine.State;
        var carrier = state.Players.Single(player => player.Id == 2);
        carrier.Position = new Vector2(-6f, 0f);
        carrier.Facing = Azimuth.South;
        foreach (var other in state.Players.Where(player => player.Id != carrier.Id))
        {
            other.Position = new Vector2(other.Team == TeamSide.Home ? -17f : 17f, other.Id - 5f);
        }

        state.Players.Single(player => player.Id == 10).Position = carrier.Position + new Vector2(2.5f, 0f);
        GivePossession(engine, carrier);
        // The snapshot is taken from the state, which GivePossession has just changed.
        var snapshot = MatchSnapshot.FromState(state);
        var computers = ComputerPlayerController.CreateDefault(snapshot);
        computers.SetHabits(carrier.Id, habits);
        computers.CreateControlFrame(snapshot, new Dictionary<int, PlayerInput>());
        var decision = computers.LastDecisions[carrier.Id];
        Assert(decision.Kind == PlayerInstructionKind.RetainPossession, $"The carrier should be carrying, not {decision.Kind}.");
        return decision.Input.Move.X;
    }
}

static void RiskyCarrierStillShoots()
{
    // The shooting chance the plain shooting scenario uses, 8 m out; forward risk must not turn the shot into a carry.
    var (engine, computers, shooter) = CreateShootingChance(distanceFromGoalLine: 8f);
    computers.SetHabits(shooter.Id, new PlayerHabits(carryPatience: PlayerHabits.MaximumCarryPatience, forwardRisk: PlayerHabits.MaximumForwardRisk));
    engine.StepTick(PlayerInput.Empty, computers);
    var kind = computers.LastDecisions[shooter.Id].Kind;
    Assert(kind == PlayerInstructionKind.ShootAtGoal, $"A carrier who takes risks should still shoot when open, not {kind}.");
}

static void HabitsOutsideBoundsAreRefused()
{
    foreach (var make in new Func<PlayerHabits>[]
    {
        () => new PlayerHabits(carryPatience: PlayerHabits.MaximumCarryPatience + 0.01f),
        () => new PlayerHabits(carryPatience: PlayerHabits.MinimumCarryPatience - 0.01f),
        () => new PlayerHabits(forwardRisk: float.NaN),
        () => new PlayerHabits(forwardRisk: PlayerHabits.MaximumForwardRisk + 0.01f)
    })
    {
        try
        {
            make();
            Assert(false, "Habits outside their bounds should be refused.");
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }

    Assert(new PlayerHabits() == PlayerHabits.Neutral, "Default habits should be the neutral ones.");
}

static void SpellLedgerCountsHowSpellsEnded()
{
    var engine = MatchEngine.CreateDefault(PhysicsTuning.Default);
    var state = engine.State;
    var ledger = new SpellLedger();
    var first = state.Players.Single(player => player.Id == 1);
    var second = state.Players.Single(player => player.Id == 2);
    var opponent = state.Players.First(player => player.Team == TeamSide.Away && !player.IsGoalkeeper);
    void Watch(long tick) => ledger.Watch(MatchSnapshot.FromState(state) with { Tick = tick });

    // Home attacks toward +X: the first player holds the ball a second and takes it 3 m forward, then a team-mate has it.
    GivePossession(engine, first);
    var start = state.Ball.Position;
    Watch(0);
    state.Ball.Position = start + new System.Numerics.Vector2(3f, 0f);
    Watch(SpellLedger.LongSpellTicks + 10);
    GivePossession(engine, second);
    Watch(SpellLedger.LongSpellTicks + 11);
    // The team-mate holds it briefly and the other team has it next.
    Watch(SpellLedger.LongSpellTicks + 20);
    GivePossession(engine, opponent);
    Watch(SpellLedger.LongSpellTicks + 21);

    var held = ledger.Of(first.Id);
    Assert(held.Long == new SpellEnds(1, 0) && held.Forward == new SpellEnds(1, 0) && held.Spells == 1, $"A long forward spell that a team-mate took on should be kept, long and forward, got {held}.");
    Assert(MathF.Abs(held.ForwardMetres - 3f) < 0.01f, $"The spell should count the 3 m carried, got {held.ForwardMetres}.");
    Assert(held.MetresInForward == held.ForwardMetres, $"The 3 m came from a forward spell, got {held.MetresInForward}.");
    var lost = ledger.Of(second.Id);
    Assert(lost.Short == new SpellEnds(0, 1) && lost.Other == new SpellEnds(0, 1), $"A short spell the other team ended should be lost, short and not forward, got {lost}.");
    Assert(ledger.Of(opponent.Id).Spells == 0, "A spell still running should not be counted yet.");
}

static void HabitsLearnFromOwnSpells()
{
    var even = new SpellEnds(50, 50);
    var court = new PlayerSpells(even, even, even, even, 0f);
    // Long holds and forward carries kept the ball for this player far more often than his other spells.
    var worked = new PlayerSpells(new SpellEnds(9, 1), new SpellEnds(5, 5), new SpellEnds(9, 1), new SpellEnds(5, 5), 0f);
    var failed = new PlayerSpells(new SpellEnds(1, 9), new SpellEnds(5, 5), new SpellEnds(1, 9), new SpellEnds(5, 5), 0f);
    var after = PlayerHabits.Neutral.After(worked, court);
    Assert(after.CarryPatience > 1f, $"Holding on, when it kept the ball, should be done more, got {after.CarryPatience}.");
    after = PlayerHabits.Neutral.After(failed, court);
    Assert(after.CarryPatience < 1f, $"Holding on, when it lost the ball, should be done less, got {after.CarryPatience}.");
    Assert(PlayerHabits.Neutral.After(worked, court, rate: 0f) == PlayerHabits.Neutral, "A player who does not learn should not change.");

    // A few spells teach nothing; the habit only settles toward neutral.
    var few = new PlayerSpells(new SpellEnds(2, 0), new SpellEnds(1, 1), new SpellEnds(2, 0), new SpellEnds(1, 1), 0f);
    var runner = PlayerHabits.Runner;
    after = runner.After(few, court);
    Assert(after.CarryPatience < runner.CarryPatience && after.CarryPatience > 1f && after.ForwardRisk < runner.ForwardRisk, "Without evidence habits should only settle toward neutral.");

    // The same evidence match after match brings a habit to rest inside its bounds, not against one.
    var habits = PlayerHabits.Neutral;
    for (var match = 0; match < 200; match++)
    {
        habits = habits.After(worked, court);
    }

    Assert(habits.CarryPatience < PlayerHabits.MaximumCarryPatience, $"Habits should settle inside their bounds, got {habits.CarryPatience}.");
}

static void ForwardRiskLearnsFromGroundGained()
{
    // Ten forward spells and ten others, the others all kept and going nowhere.
    static PlayerSpells Spells(int forwardKept, float metresEach) =>
        new(new SpellEnds(5, 5), new SpellEnds(5, 5), new SpellEnds(forwardKept, 10 - forwardKept), new SpellEnds(10, 0), 10 * metresEach, 10 * metresEach);

    // Judged by the share kept these look worse than staying put; the 6 m gained outweigh one ball lost in ten.
    var pays = Spells(forwardKept: 9, metresEach: 6f);
    Assert(MathF.Abs(pays.ForwardWorthMetres - (6f - PlayerSpells.LostBallMetres / 10f)) < 0.001f, $"Worth should be the ground gained less the balls lost, got {pays.ForwardWorthMetres}.");
    var after = PlayerHabits.Neutral.After(pays, court: pays);
    Assert(after.ForwardRisk > 0f, $"Forward carries that gain more than they lose should be done more, even where the whole court does the same, got {after.ForwardRisk}.");

    // Half of them lost is more than 3 m each can make up for.
    after = PlayerHabits.Neutral.After(Spells(forwardKept: 5, metresEach: 3f), court: pays);
    Assert(after.ForwardRisk < 0f, $"Forward carries that lose more than they gain should be done less, got {after.ForwardRisk}.");

    var few = new PlayerSpells(default, default, new SpellEnds(PlayerHabits.MinimumSpellsToCompare - 1, 0), new SpellEnds(10, 0), 30f, 30f);
    Assert(PlayerHabits.Neutral.After(few, court: pays).ForwardRisk == 0f, "A few forward spells should teach nothing.");

    var habits = PlayerHabits.Neutral;
    for (var match = 0; match < 200; match++)
    {
        habits = habits.After(pays, court: pays);
    }

    Assert(habits.ForwardRisk is > 0.1f and < PlayerHabits.MaximumForwardRisk, $"Forward risk should settle inside its bounds, got {habits.ForwardRisk}.");
}

static void PlayerDevelopsByFit()
{
    Assert(PlayerTraits.Fit(0.5f, [0.5f, 0.5f]) == 1f && PlayerTraits.Fit(0.9f, [0.2f, 0.4f]) == 0f && PlayerTraits.Fit(0.3f, []) == 1f, "Fit should be 1 at the group's temperament and 0 half the scale away.");
    Assert(MathF.Abs(PlayerTraits.Fit(0.6f, [0.4f]) - 0.6f) < 0.0001f, "Fit should fall with the distance from the group's temperament.");

    var even = new SpellEnds(50, 50);
    var court = new PlayerSpells(even, even, even, even, 0f);
    var worked = new PlayerSpells(new SpellEnds(9, 1), new SpellEnds(5, 5), new SpellEnds(9, 1), new SpellEnds(5, 5), 0f);
    Assert(PlayerTraits.Neutral.Develop(PlayerHabits.Neutral, worked, court, fit: 1f) == PlayerHabits.Neutral.After(worked, court), "Neutral traits in a group he fits should learn exactly as habits do.");

    // The same player, with the same evidence every match, in a group he fits and in one he does not.
    var fitting = PlayerHabits.Neutral;
    var misfit = PlayerHabits.Neutral;
    var quick = PlayerHabits.Neutral;
    var keen = new PlayerTraits(learning: 1f);
    for (var match = 0; match < 10; match++)
    {
        fitting = PlayerTraits.Neutral.Develop(fitting, worked, court, fit: 1f);
        misfit = PlayerTraits.Neutral.Develop(misfit, worked, court, fit: 0.2f);
        quick = keen.Develop(quick, worked, court, fit: 1f);
    }

    Assert(fitting.CarryPatience > misfit.CarryPatience + 0.05f, $"A player should develop further where he fits (fits {fitting.CarryPatience}, does not {misfit.CarryPatience}).");
    Assert(quick.CarryPatience > fitting.CarryPatience, $"A keen learner should develop faster (keen {quick.CarryPatience}, usual {fitting.CarryPatience}).");

    // Moved to a group he does not fit at all, what he had learned fades.
    var moved = fitting;
    for (var match = 0; match < 10; match++)
    {
        moved = PlayerTraits.Neutral.Develop(moved, worked, court, fit: 0f);
    }

    Assert(moved.CarryPatience < 1f + (fitting.CarryPatience - 1f) * 0.2f, $"What he learned should fade in a group he does not fit (was {fitting.CarryPatience}, now {moved.CarryPatience}).");

    foreach (var make in new Func<PlayerTraits>[] { () => new PlayerTraits(learning: 1.01f), () => new PlayerTraits(temperament: -0.01f), () => new PlayerTraits(composure: float.NaN) })
    {
        try
        {
            make();
            Assert(false, "Traits outside 0 to 1 should be refused.");
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }
}

static void RecklessPresserSlidesThroughBack()
{
    var (engine, computers, presser) = CreatePressingDuel(
        presserDistance: PressureBallCarrierInstruction.TackleRange - 0.2f,
        carrierShieldsBall: true);
    computers.SetTraits(presser.Id, PlayerTraits.Reckless);
    var slid = false;
    for (var tick = 0; tick < 240 && !slid; tick++)
    {
        engine.StepTick(PlayerInput.Empty, computers);
        slid = presser.IsSliding || engine.State.LastEvent.Type == MatchEventType.Foul;
    }

    Assert(slid, "A presser with no discipline should sometimes slide in behind a carrier who shields the ball.");
}

static void CoachPlacesPlayersByAttributes()
{
    // Rolled into the wrong slots: the fastest is at fixo, the best tackler at pivo.
    PlayerAttributes[] players =
    [
        PlayerAttributes.DefaultOutfield with { Speed = 15, BallControl = 8, Tackling = 4 },
        PlayerAttributes.DefaultOutfield with { Speed = 9, BallControl = 9, Tackling = 8 },
        PlayerAttributes.DefaultOutfield with { Speed = 10, BallControl = 9, Tackling = 7 },
        PlayerAttributes.DefaultOutfield with { Speed = 5, BallControl = 12, Tackling = 15 }
    ];
    var placed = new CoachModel(insight: 1f).Arrange(players);
    Assert(placed[0] == 3 && placed[3] == 0, $"The tackler should play fixo and the fastest pivo, got {string.Join(",", placed)}.");
    Assert(new CoachModel().Arrange(players).SequenceEqual([0, 1, 2, 3]), "A coach of usual insight should leave players where they are.");
}

static void CoachLearnsTacticFromResults()
{
    var coach = new CoachModel();
    var tried = new List<TeamTactic>();
    var pays = new Dictionary<TeamTactic, int> { [TeamTactic.HighPress] = -1, [TeamTactic.HalfCourt] = 2, [TeamTactic.PushUp] = 0 };
    for (var match = 0; match < CoachModel.Tactics.Count * CoachModel.TrialsPerTactic + 5; match++)
    {
        var tactic = coach.UsualTactic;
        tried.Add(tactic);
        coach.Record(tactic, pays[tactic]);
    }

    Assert(CoachModel.Tactics.All(tactic => tried.Count(t => t == tactic) >= CoachModel.TrialsPerTactic), "A coach should give every tactic its trials.");
    Assert(tried.TakeLast(5).All(tactic => tactic == TeamTactic.HalfCourt), "After the trials a coach should start with the tactic that has worked best.");
}

static void DisciplinedPlayerTakesUpCoachStyle()
{
    var spells = new PlayerSpells(new SpellEnds(5, 5), new SpellEnds(5, 5), new SpellEnds(5, 5), new SpellEnds(5, 5), 0f);
    var coach = new CoachModel(asks: PlayerHabits.Runner);
    var keen = PlayerHabits.Neutral;
    var wilful = PlayerHabits.Neutral;
    for (var match = 0; match < 10; match++)
    {
        keen = new PlayerTraits(discipline: 1f).Develop(keen, spells, spells, fit: 1f, asked: coach.Asks);
        wilful = new PlayerTraits(discipline: 0f).Develop(wilful, spells, spells, fit: 1f, asked: coach.Asks);
    }

    Assert(keen.CarryPatience > 1.2f && keen.ForwardRisk > 0.05f, $"A disciplined player should move toward what his coach asks, got {keen.CarryPatience} and {keen.ForwardRisk}.");
    Assert(wilful == PlayerHabits.Neutral, $"A player with no discipline should not, got {wilful.CarryPatience}.");
    Assert(PlayerTraits.Fit(0.2f, [0.2f, 0.2f, 0.9f]) < PlayerTraits.Fit(0.2f, [0.2f, 0.2f, 0.2f]), "A coach of another temperament should lower a player's fit like a team-mate would.");
}

static void TrainingSessionDevelopsSquad()
{
    var keen = new PlayerTraits(learning: 1f);
    IReadOnlyList<SquadPlayer> squad =
    [
        new("Ana", PlayerAttributes.DefaultOutfield with { Tackling = 14, BallControl = 12 }, PlayerHabits.Neutral, keen),
        new("Bo", PlayerAttributes.DefaultOutfield with { Speed = 13 }, PlayerHabits.Neutral, keen),
        new("Cy", PlayerAttributes.DefaultOutfield, PlayerHabits.Runner, keen),
        new("Di", PlayerAttributes.DefaultOutfield with { Speed = 14, BallControl = 6 }, PlayerHabits.Neutral, keen)
    ];

    var (own, court) = Training.Drill(squad, coach: null, seed: 3);
    Assert(own.All(spells => spells.Spells > 0) && court.Spells >= own.Sum(spells => spells.Spells), "A drill should give every squad player spells on the ball.");

    var once = Training.Session(squad, new CoachModel(), seed: 7);
    var again = Training.Session(squad, new CoachModel(), seed: 7);
    Assert(once.SequenceEqual(again), "The same session should replay from its seed.");
    Assert(
        once.Select(player => player.Name).SequenceEqual(squad.Select(player => player.Name))
            && !once.Select(player => player.Habits).SequenceEqual(squad.Select(player => player.Habits)),
        "A session should keep the squad and change how its players play.");
    Assert(once[2].Habits.CarryPatience < PlayerHabits.Runner.CarryPatience, "Habits that are not borne out should settle back over a session.");
}

static string WithInsight(string careerJson, int insight)
{
    var json = System.Text.Json.Nodes.JsonNode.Parse(careerJson)!;
    json["Coach"]!["Insight"] = insight;
    return json.ToJsonString();
}

static void CareerDevelopsAndIsSavedWhole()
{
    Assert(Career.New(5).ToJson() == Career.New(5).ToJson() && Career.New(5).ToJson() != Career.New(6).ToJson(), "A seed should always roll the same career.");

    var career = Career.New(5);
    var lineup = career.Lineup();
    var (own, court) = Training.Drill(lineup, career.Coach, seed: 1);
    var tactic = career.Coach.UsualTactic;
    career.AfterMatch(own, court, tactic, new CareerResult(3, 1));
    Assert(career.MatchesPlayed == 1 && career.Coach.ResultsWith(tactic) == (1, 2), "A finished match should be counted and its result remembered.");
    Assert(
        career.Squad.Select(player => player.Name).Order().SequenceEqual(lineup.Select(player => player.Name).Order())
            && !career.Squad.Select(player => player.Habits).SequenceEqual(lineup.Select(player => player.Habits)),
        "A match and its training should keep the squad and change how its players play.");

    var path = Path.Combine(Path.GetTempPath(), $"swof-career-{Environment.ProcessId}.json");
    try
    {
        career.Save(path);
        var loaded = Career.LoadOrNew(path, seed: 99);
        Assert(loaded.ToJson() == career.ToJson() && loaded.Coach.UsualTactic == career.Coach.UsualTactic, "A saved career should load as it was.");
        Assert(loaded.LastResult == new CareerResult(3, 1), "A saved career should remember its last result.");
    }
    finally
    {
        File.Delete(path);
    }

    Assert(Career.LoadOrNew(path, seed: 5).ToJson() == Career.New(5).ToJson(), "With no file a new career should be rolled.");
    foreach (var broken in new[] { "not json", Career.New(5).ToJson().Replace("\"Version\": 1", "\"Version\": 2"), Career.New(5).ToJson().Replace("\"CarryPatience\": 1", "\"CarryPatience\": 9"), Career.New(5).ToJson().Replace("\"Habits\"", "\"Habit\""), WithInsight(Career.New(5).ToJson(), 9) })
    {
        try
        {
            Career.FromJson(broken);
            Assert(false, "A file that is not a career of this version should be refused.");
        }
        catch (InvalidDataException)
        {
        }
    }
}

static void TeamFollowsScore()
{
    // The rule counts time across both halves, so the clock must not start again at half-time.
    var tuning = PhysicsTuning.Default with { HalfLengthSeconds = 10f };
    var clockEngine = MatchEngine.CreateDefault(tuning);
    StepMany(clockEngine, PlayerInput.Empty, (int)MathF.Round(10f / tuning.TickSeconds) + 2);
    Assert(
        clockEngine.State.Period == 2 && clockEngine.State.ClockSeconds >= 10f,
        $"The clock should run on through half-time (period {clockEngine.State.Period}, {clockEngine.State.ClockSeconds:0.0} s).");

    var engine = MatchEngine.CreateDefault(userControlledTeam: null);
    var state = engine.State;
    var rule = TacticByScore.ChaseAndHold(matchLengthSeconds: 20f);
    var carrier = state.Players.Single(player => player.Id == 4);
    carrier.Position = new Vector2(14f, 0f);
    GivePossession(engine, carrier);
    var level = MatchSnapshot.FromState(state) with { HomeScore = 1, AwayScore = 1, ClockSeconds = 5f };
    var usual = TeamTactic.HighPress;

    foreach (var team in new[] { TeamSide.Home, TeamSide.Away })
    {
        var ahead = team == TeamSide.Home ? level with { HomeScore = 2 } : level with { AwayScore = 2 };
        var behind = team == TeamSide.Home ? level with { AwayScore = 2 } : level with { HomeScore = 2 };
        Assert(rule.Choose(level, team, usual) == usual, $"{team} level should play as usual.");
        Assert(rule.Choose(level with { ClockSeconds = 19f }, team, usual) == usual, $"{team} level late should play as usual.");
        Assert(rule.Choose(behind, team, usual) == TeamTactic.PushUp, $"{team} behind should push up.");
        Assert(rule.Choose(behind with { ClockSeconds = 19f }, team, usual) == TeamTactic.PushUp, $"{team} behind late should push up.");
        Assert(rule.Choose(ahead, team, usual) == usual, $"{team} ahead early should play as usual.");
        Assert(rule.Choose(ahead with { ClockSeconds = 14.9f }, team, usual) == usual, $"{team} ahead before the last quarter should play as usual.");
        Assert(rule.Choose(ahead with { ClockSeconds = 15f }, team, usual) == TeamTactic.HalfCourt, $"{team} ahead in the last quarter should wait at halfway.");
        Assert(
            new TacticByScore(20f).Choose(behind, team, usual) == usual,
            "A rule with nothing to swap to should leave the usual tactic.");
    }

    // Through the controller: Home with the rule, behind, plays as a team told to push up; Away is untouched.
    var homeBehind = level with { AwayScore = 2 };
    var nobody = new Dictionary<int, PlayerInput>();
    IReadOnlyDictionary<int, PlayerDecision> Decide(Action<ComputerPlayerController> setUp, MatchSnapshot match)
    {
        var controller = ComputerPlayerController.CreateDefault(match);
        setUp(controller);
        controller.CreateControlFrame(match, nobody);
        return controller.LastDecisions;
    }

    var plain = Decide(_ => { }, homeBehind);
    var pushedUp = Decide(controller => controller.SetTactic(TeamSide.Home, TeamTactic.PushUp), homeBehind);
    var byScore = Decide(controller => controller.SetTacticByScore(TeamSide.Home, rule), homeBehind);
    var byScoreLevel = Decide(controller => controller.SetTacticByScore(TeamSide.Home, rule), level);
    var plainLevel = Decide(_ => { }, level);
    Assert(!plain.SequenceEqual(pushedUp), "Pushing up should change something in this position.");
    Assert(byScore.SequenceEqual(pushedUp), "Behind, a team following the score should play exactly as one told to push up.");
    Assert(byScoreLevel.SequenceEqual(plainLevel), "Level, a team following the score should play as usual.");

    // Home has the ball and Away is behind: a rule given to Home must not move Away, a rule given to Away must.
    var homeCarrier = state.Players.Single(player => player.Id == 1);
    homeCarrier.Position = new Vector2(-14f, 0f);
    GivePossession(engine, homeCarrier);
    var awayBehind = MatchSnapshot.FromState(state) with { HomeScore = 2, AwayScore = 1, ClockSeconds = 5f };
    int[] awayOutfielders = [4, 5, 6, 10];
    var plainAway = Decide(_ => { }, awayBehind);
    var homeRule = Decide(controller => controller.SetTacticByScore(TeamSide.Home, rule), awayBehind);
    var awayRule = Decide(controller => controller.SetTacticByScore(TeamSide.Away, rule), awayBehind);
    Assert(
        awayOutfielders.All(id => plainAway[id] == homeRule[id]),
        "A rule given to Home should not change what Away does.");
    Assert(
        awayOutfielders.Any(id => plainAway[id] != awayRule[id]),
        "The same rule given to Away, which is behind, should change what Away does.");
}

static void TouchThatChoosesNewMatchGivesNoInput()
{
    // What the game does at full time: the pause menu's items are swapped for the result and "New match",
    // and swapped back the moment that item is touched, with the finger still on the screen.
    var screen = new Vector2(1000f, 500f);
    string[] pauseLabels = ["Resume", "One", "Two", "Three"];
    var menu = new PauseMenu(pauseLabels);
    var controls = new TouchControls();

    menu.Labels = ["Result", "New match"];
    menu.Open();
    var newMatch = menu.ItemBounds(1, screen);
    var onNewMatch = (newMatch.Min + newMatch.Max) / 2f;
    Assert(onNewMatch.X >= screen.X / 2f, "The scenario needs the item on the action half, where an unowned touch is a pass.");
    Assert(
        menu.ItemBounds(1, screen) != new PauseMenu(pauseLabels).ItemBounds(1, screen),
        "The items should be laid out for the labels shown now, not the ones the menu was made with.");

    var chosen = menu.Read([new TouchPoint(0, onNewMatch)], screen, out var remaining);
    Assert(chosen == 1 && remaining.Count == 0, "A touch on the second item should choose it.");

    menu.Labels = pauseLabels;
    menu.Close();
    chosen = menu.Read([new TouchPoint(0, onNewMatch)], screen, out remaining);
    Assert(
        chosen is null && !menu.IsOpen && controls.Read(remaining, screen) == PlayerInput.Empty,
        "The finger that chose the new match should not press the action button while it stays down.");

    menu.Read([], screen, out _);
    menu.Read([new TouchPoint(0, onNewMatch)], screen, out remaining);
    Assert(controls.Read(remaining, screen).ActionDown, "A new touch after that should press the action button again.");
}

static void PauseMenuOwnsItsTouches()
{
    var screen = new Vector2(1000f, 500f);
    var menu = new PauseMenu(["Resume", "One", "Two"]);
    var controls = new TouchControls();
    var button = PauseMenu.ButtonBounds(screen);
    var onButton = (button.Min + button.Max) / 2f;
    var onResume = Centre(menu.ItemBounds(0, screen));
    var onTwo = Centre(menu.ItemBounds(2, screen));

    // The pause button sits on the action half of the screen, so an unowned touch there would be a pass.
    Assert(onButton.X > screen.X / 2f, "The scenario needs the pause button on the action half.");

    (int? Chosen, PlayerInput Input) Read(params TouchPoint[] touches)
    {
        var chosen = menu.Read(touches, screen, out var remaining);
        return (chosen, controls.Read(remaining, screen));
    }

    var read = Read(new TouchPoint(0, new Vector2(800f, 300f)));
    Assert(!menu.IsOpen && read.Input.ActionDown, "A touch away from the pause button should still press the action button.");
    read = Read(new TouchPoint(0, onButton));
    Assert(
        !menu.IsOpen && read.Input.ActionDown,
        "A touch dragged onto the pause button should keep pressing the action button and not pause the match.");
    Read();

    read = Read(new TouchPoint(0, onButton));
    Assert(menu.IsOpen, "A touch that starts on the pause button should open the menu.");
    Assert(read.Chosen is null && read.Input == PlayerInput.Empty, "The opening touch should choose nothing and give no input.");

    read = Read(new TouchPoint(0, onTwo));
    Assert(read.Chosen is null && read.Input == PlayerInput.Empty, "The opening touch dragged onto an item should still choose nothing.");
    Read();

    read = Read(new TouchPoint(0, new Vector2(950f, 450f)));
    Assert(read.Chosen is null && menu.IsOpen, "A touch beside the items should choose nothing and leave the menu open.");
    Assert(read.Input == PlayerInput.Empty, "No touch should reach the action button while the menu is open.");
    Read();

    // The mouse is always touch 0: released and pressed again it is a new touch.
    read = Read(new TouchPoint(0, onTwo));
    Assert(read.Chosen == 2, "A new touch on an item should choose it.");
    read = Read(new TouchPoint(0, onTwo));
    Assert(read.Chosen is null, "A held touch should choose its item once.");
    Read();

    read = Read(new TouchPoint(0, onResume));
    Assert(read.Chosen == 0, "A new touch on the first item should choose it.");
    menu.Close();
    read = Read(new TouchPoint(0, onResume + new Vector2(300f, 0f)));
    Assert(
        read.Input == PlayerInput.Empty,
        "The touch that closed the menu should give no stick or action until it is released.");
    Read();

    read = Read(new TouchPoint(0, new Vector2(800f, 300f)));
    Assert(!menu.IsOpen && read.Input.ActionDown, "After the menu closes a new touch should press the action button again.");

    // A stick already held when the menu opens some other way must not carry on when it closes.
    Read();
    Read(new TouchPoint(1, new Vector2(200f, 300f)));
    menu.Open();
    Read(new TouchPoint(1, new Vector2(260f, 300f)));
    menu.Close();
    read = Read(new TouchPoint(1, new Vector2(260f, 300f)));
    Assert(read.Input == PlayerInput.Empty, "A touch held through the menu should give no input after it closes.");

    static Vector2 Centre(ScreenRect rect) => (rect.Min + rect.Max) / 2f;
}

static void PauseMenuFitsScreens()
{
    var menu = new PauseMenu(["Resume", "One", "Two", "Three"]);
    foreach (var screen in new[] { new Vector2(1920f, 1080f), new Vector2(844f, 390f), new Vector2(390f, 844f) })
    {
        var rects = Enumerable.Range(0, menu.Labels.Count)
            .Select(index => menu.ItemBounds(index, screen))
            .Append(PauseMenu.ButtonBounds(screen))
            .ToArray();
        foreach (var rect in rects)
        {
            Assert(
                rect.Min.X >= 0f && rect.Min.Y >= 0f && rect.Max.X <= screen.X && rect.Max.Y <= screen.Y,
                $"Every item and the pause button should be on a {screen.X} by {screen.Y} screen.");
            Assert(
                rects.Count(other => other.Min.X < rect.Max.X && rect.Min.X < other.Max.X && other.Min.Y < rect.Max.Y && rect.Min.Y < other.Max.Y) == 1,
                $"Nothing should overlap on a {screen.X} by {screen.Y} screen.");
        }
    }
}

static void TouchesGiveStickAndOneButton()
{
    var screen = new Vector2(1000f, 500f);
    var radius = 500f * TouchControls.StickRadiusFraction;
    var start = new Vector2(200f, 300f);
    var controls = new TouchControls();

    var input = controls.Read([new TouchPoint(1, start)], screen);
    Assert(input == PlayerInput.Empty, "A touch that has not moved should give no input.");
    Assert(controls.StickOrigin == start, "The stick should be centred where the touch started.");

    input = controls.Read([new TouchPoint(1, start + new Vector2(5f, 0f))], screen);
    Assert(input.Move == Vector2.Zero, "A drag inside the dead zone should not move the player.");

    input = controls.Read([new TouchPoint(1, start + new Vector2(0f, -30f))], screen);
    Assert(input.Move == new Vector2(0f, -1f) && !input.ActionDown, "A drag up should push the stick up only.");

    input = controls.Read([new TouchPoint(1, start + new Vector2(400f, 0f))], screen);
    Assert(input.Move == Vector2.UnitX, "A stick touch dragged across the middle should still be the stick.");
    Assert(!input.ActionDown, "A stick touch dragged onto the button side should not press the button.");
    Assert(controls.StickKnob == start + new Vector2(radius, 0f), "The knob should stop at the stick radius.");

    input = controls.Read([new TouchPoint(1, start + new Vector2(400f, 0f)), new TouchPoint(2, new Vector2(800f, 300f))], screen);
    Assert(input.Move == Vector2.UnitX && input.ActionDown, "Stick and button should work together.");

    input = controls.Read([new TouchPoint(1, start + new Vector2(400f, 0f)), new TouchPoint(2, new Vector2(100f, 300f))], screen);
    Assert(input.ActionDown, "A button touch dragged onto the stick side should still hold the button.");

    input = controls.Read([new TouchPoint(1, start + new Vector2(400f, 0f)), new TouchPoint(3, new Vector2(50f, 50f))], screen);
    Assert(input.Move == Vector2.UnitX && !input.ActionDown, "Releasing the button should keep the stick's push.");
    Assert(controls.StickOrigin == start, "A second touch on the stick side should not move the stick.");

    input = controls.Read([], screen);
    Assert(input == PlayerInput.Empty && controls.StickOrigin is null, "Lifting every touch should release everything.");

    input = controls.Read([new TouchPoint(4, new Vector2(900f, 100f))], screen);
    Assert(input.Move == Vector2.Zero && input.ActionDown, "A touch on the right half should press the button only.");
    input = controls.Read([new TouchPoint(4, new Vector2(100f, 100f))], screen);
    input = controls.Read([new TouchPoint(4, new Vector2(100f, 300f))], screen);
    Assert(input.Move == Vector2.Zero && input.ActionDown && controls.StickOrigin is null,
        "A button touch dragged onto the left half should stay the button and not become the stick.");
    controls.Reset();
    input = controls.Read([], screen);
    Assert(!input.ActionDown, "A reset should release the button.");
}

static void ShortTouchPassesAndHeldTouchShoots()
{
    var screen = new Vector2(1000f, 500f);
    TouchPoint[] button = [new TouchPoint(1, new Vector2(800f, 300f))];

    foreach (var (heldTicks, expected) in new[] { (3, GameplayFeedbackType.PassContact), (40, GameplayFeedbackType.ShotContact) })
    {
        var engine = MatchEngine.CreateDefault();
        var controls = new TouchControls();
        var buffer = new PlayerInputBuffer();
        var kinds = new List<GameplayFeedbackType>();
        for (var tick = 0; tick < heldTicks + 30; tick++)
        {
            buffer.Capture(controls.Read(tick < heldTicks ? button : [], screen));
            engine.StepTick(buffer.ConsumeForTick());
            kinds.AddRange(engine.CurrentSnapshot.FeedbackEvents.Select(feedback => feedback.Type));
        }

        var other = expected == GameplayFeedbackType.PassContact ? GameplayFeedbackType.ShotContact : GameplayFeedbackType.PassContact;
        Assert(kinds.Contains(expected) && !kinds.Contains(other), $"A touch held {heldTicks} ticks should give a {expected} only.");
    }
}

static void StepMany(MatchEngine engine, PlayerInput input, int count)
{
    for (var i = 0; i < count; i++)
    {
        engine.StepTick(input);
    }
}

static void ClearPossession(MatchEngine engine)
{
    foreach (var player in engine.State.Players)
    {
        player.HasPossession = false;
    }

    engine.State.Ball.PossessorId = null;
    engine.State.Ball.ControlKind = BallControlKind.None;
    engine.State.Ball.Velocity = Vector2.Zero;
}

static void GivePossession(MatchEngine engine, PlayerState player)
{
    ClearPossession(engine);
    player.HasPossession = true;
    engine.State.Ball.PossessorId = player.Id;
    engine.State.Ball.ControlKind = BallControlKind.Feet;
    engine.State.Ball.Position = player.Position
        + player.Facing.ToUnitVector() * engine.Tuning.DribbleLeadDistance;
}

static float ProjectedYAtX(BallState ball, float targetX)
{
    Assert(MathF.Abs(ball.Velocity.X) > 0.0001f, "The test shot must travel toward a goal line.");
    var ticksToTarget = (targetX - ball.Position.X) / ball.Velocity.X;
    return ball.Position.Y + ball.Velocity.Y * ticksToTarget;
}

// Feeds a coach one snapshot a tick for some seconds of play and returns the tactic it has the team play at the end.
static TeamTactic WatchFor(Coach coach, TeamTactic usual, ref MatchSnapshot match, float seconds, Func<MatchSnapshot, MatchSnapshot>? change = null)
{
    for (var tick = 0; tick < (int)MathF.Round(seconds * 60f); tick++)
    {
        match = match with { Tick = match.Tick + 1, ClockSeconds = match.ClockSeconds + 1f / 60f };
        match = change?.Invoke(match) ?? match;
        coach.Watch(match, usual);
    }

    return coach.Tactic(usual);
}

static void CoachDecidesOnLookAndTeamFollowsAfterDelay()
{
    var match = MatchEngine.CreateDefault().CurrentSnapshot;
    var coach = new Coach(TeamSide.Home, TacticByScore.ChaseAndHold(360f));
    var usual = TeamTactic.HighPress;
    Assert(WatchFor(coach, usual, ref match, 1f) == usual, "A coach should start from the tactic the team was given.");

    // Home concedes one second in. The coach next looks at ten seconds and the team follows five seconds later.
    match = match with { AwayScore = 1 };
    Assert(WatchFor(coach, usual, ref match, 8.5f) == usual, "A coach should not react before its next look.");
    Assert(WatchFor(coach, usual, ref match, 4.5f) == usual, "The team should not follow a decision before the delay has passed.");
    Assert(WatchFor(coach, usual, ref match, 1.5f) == TeamTactic.PushUp, "A team that is losing should push up once the decision has reached it.");
    Assert(coach.Changes == 1, "One change of tactic should be counted.");

    match = match with { HomeScore = 1 };
    Assert(WatchFor(coach, usual, ref match, 16f) == usual, "A team that has drawn level should go back to its usual tactic.");
    Assert(coach.Changes == 2, "Going back is a change too.");

    // A new match starts the coach again.
    match = match with { Tick = 0, ClockSeconds = 0f, HomeScore = 0, AwayScore = 3 };
    Assert(WatchFor(coach, usual, ref match, 1f) == usual && coach.Changes == 0, "A new match should start from the usual tactic.");

    // Through the controller: only the coached team changes, and its players are given what the coach asked for.
    var computers = ComputerPlayerController.CreateDefault(match);
    computers.SetCoach(TeamSide.Away, new Coach(TeamSide.Away, TacticByScore.ChaseAndHold(360f)));
    match = match with { Tick = 0, ClockSeconds = 0f, HomeScore = 1, AwayScore = 0 };
    var nobody = new Dictionary<int, PlayerInput>();
    for (var tick = 0; tick < 16 * 60; tick++)
    {
        match = match with { Tick = match.Tick + 1, ClockSeconds = match.ClockSeconds + 1f / 60f };
        computers.CreateControlFrame(match, nobody);
    }

    Assert(computers.TacticNow(match, TeamSide.Away) == TeamTactic.PushUp, "A coached team that is losing should be given the coach's tactic.");
    Assert(computers.TacticNow(match, TeamSide.Home) == TeamTactic.HighPress, "A team with no coach should keep its tactic.");
    Assert(computers.CoachChanges == 1, "The controller should count the change.");
}

// The match with one more shot by a team, as a coach would see it.
static MatchSnapshot WithShotBy(MatchSnapshot match, TeamSide team)
{
    var sequence = match.FeedbackEvents.Count == 0 ? 1 : match.FeedbackEvents[^1].Sequence + 1;
    var shot = new GameplayFeedbackEvent(sequence, match.Tick, GameplayFeedbackType.ShotContact, null, team, Vector2.Zero, Vector2.UnitX, 1f);
    return match with { FeedbackEvents = [.. match.FeedbackEvents, shot] };
}

static void RunOfPlayCountsShotsAndLossesAndFades()
{
    var engine = MatchEngine.CreateDefault();
    MatchSnapshot HeldBy(int playerId, float x)
    {
        var player = engine.State.Players.Single(candidate => candidate.Id == playerId);
        player.Position = new Vector2(x, 0f);
        GivePossession(engine, player);
        return MatchSnapshot.FromState(engine.State);
    }

    (float Home, float Away) After(params MatchSnapshot[] matches)
    {
        var home = new RunOfPlay(TeamSide.Home, memorySeconds: 60f);
        var away = new RunOfPlay(TeamSide.Away, memorySeconds: 60f);
        foreach (var match in matches)
        {
            home.Watch(match);
            away.Watch(match);
        }

        Assert(MathF.Abs(home.Trouble + away.Trouble) < 0.0001f, "One team's trouble should be the other's comfort.");
        return (home.Trouble, away.Trouble);
    }

    var homeDeep = HeldBy(1, -10f);
    var homeHigh = HeldBy(1, 10f);
    var awayDeep = HeldBy(4, 10f);
    var awayHigh = HeldBy(4, -10f);
    const float Loss = RunOfPlay.LossInOwnHalf;
    Assert(After(homeDeep, awayHigh).Home == Loss, "Home losing the ball in its own half should count against it.");
    Assert(After(homeHigh, awayDeep).Home == 0f, "A ball lost in the other team's half should not count.");
    Assert(After(awayDeep, homeHigh).Away == Loss, "Away's own half is the other end.");
    Assert(After(homeDeep, homeHigh).Home == 0f, "Keeping the ball should not count.");

    var shot = WithShotBy(homeHigh, TeamSide.Away);
    Assert(After(shot, shot, shot).Home == 1f, "A shot against should count once, however long the match remembers it.");
    var faded = After(shot, shot with { ClockSeconds = shot.ClockSeconds + 60f }).Home;
    Assert(MathF.Abs(faded - MathF.Exp(-1f)) < 0.0001f, $"After the length of the memory a shot should count about a third: {faded}.");
}

static void CoachReadsTheRunOfPlay()
{
    var plan = TacticByScore.ChaseAndHold(360f);
    var usual = TeamTactic.HighPress;
    var kickoff = MatchEngine.CreateDefault().CurrentSnapshot;
    MatchSnapshot ShotsAgainstHome(MatchSnapshot match, int shots) =>
        Enumerable.Range(0, shots).Aggregate(match, (seen, _) => WithShotBy(seen, TeamSide.Away));

    // Level, but four shots to none: pushed up on the next look, after the delay.
    var coach = new Coach(TeamSide.Home, plan);
    var match = kickoff;
    WatchFor(coach, usual, ref match, 1f);
    match = ShotsAgainstHome(match, 4);
    Assert(WatchFor(coach, usual, ref match, 13f) == usual && coach.IsOutplayed, "The run of play should wait for a look and the delay like the score.");
    Assert(WatchFor(coach, usual, ref match, 2f) == TeamTactic.PushUp, "An outplayed team that is level should push up.");

    // It does not go back at the first sign of relief, only once play is even.
    match = WithShotBy(WithShotBy(match, TeamSide.Home), TeamSide.Home);
    Assert(WatchFor(coach, usual, ref match, 16f) == TeamTactic.PushUp, "Having a little less of the worse of it should not change the coach's mind.");
    match = WithShotBy(WithShotBy(match, TeamSide.Home), TeamSide.Home);
    Assert(WatchFor(coach, usual, ref match, 16f) == usual && coach.Changes == 2, "Once play is even the team should go back to its usual tactic.");

    // A new match forgets the last one.
    match = ShotsAgainstHome(match, 8);
    WatchFor(coach, usual, ref match, 16f);
    Assert(coach.IsOutplayed, "Eight more shots against should read as being outplayed.");
    match = kickoff;
    Assert(WatchFor(coach, usual, ref match, 16f) == usual && !coach.IsOutplayed, "A new match should start with nothing seen.");

    // Two shots to none is not enough, and the same four shots say nothing to the team that had them.
    match = ShotsAgainstHome(kickoff, 2);
    Assert(WatchFor(new Coach(TeamSide.Home, plan), usual, ref match, 16f) == usual, "Two shots against is no trend.");
    match = ShotsAgainstHome(kickoff, 4);
    Assert(WatchFor(new Coach(TeamSide.Away, plan), usual, ref match, 16f) == usual, "A team that is on top should play as usual.");

    // Leading late: a team holding its lead waits, one that is outplayed does not sit back, and a coach who reads only the score does.
    TeamTactic LeadingLate(Coach late, int shots)
    {
        var seen = ShotsAgainstHome(kickoff with { HomeScore = 1, ClockSeconds = 300f }, shots);
        return WatchFor(late, usual, ref seen, 16f);
    }

    Assert(LeadingLate(new Coach(TeamSide.Home, plan), 0) == TeamTactic.HalfCourt, "A team leading late should wait.");
    Assert(LeadingLate(new Coach(TeamSide.Home, plan), 5) == TeamTactic.PushUp, "A team leading late that is outplayed should not sit back.");
    Assert(LeadingLate(new Coach(TeamSide.Home, plan) { TroubleToAct = float.PositiveInfinity }, 5) == TeamTactic.HalfCourt, "A coach who reads only the score should wait whatever the play.");
}

static void SameSeedWithCoachesReplaysSameMatch()
{
    var first = MatchRunner.Play(3, halfLengthSeconds: 30f, equalSquads: true, homeTactic: TeamTactic.HalfCourt, awayTactic: TeamTactic.HalfCourt, homeCoach: true, awayCoach: true);
    var second = MatchRunner.Play(3, halfLengthSeconds: 30f, equalSquads: true, homeTactic: TeamTactic.HalfCourt, awayTactic: TeamTactic.HalfCourt, homeCoach: true, awayCoach: true);
    Assert(first == second, "The same seed with coaches should give the same match.");
    Assert(first.Fault is null, $"A coached match should finish: {first.Fault}");
}

static void SecondHalfIsSeenFromTheOtherEnd()
{
    var tuning = PhysicsTuning.Default with { HalfLengthSeconds = 1f };
    var engine = MatchEngine.CreateDefault(tuning);
    var first = engine.CurrentSnapshot;
    Assert(!first.EndsChanged, "The first half should be seen as it is simulated.");
    var halfTicks = (int)MathF.Round(tuning.HalfLengthSeconds / tuning.TickSeconds);
    for (var tick = 0; tick <= halfTicks; tick++)
    {
        engine.StepTick(PlayerInput.Empty);
    }

    var second = engine.CurrentSnapshot;
    Assert(second.Period == 2 && second.EndsChanged, "Teams should change ends for the second half.");

    var turned = second.TurnedAround();
    var keeper = second.Players.First(player => player.Team == TeamSide.Home && player.Role == PlayerRole.Goalkeeper);
    var turnedKeeper = turned.Players.Single(player => player.Id == keeper.Id);
    Assert(keeper.Position.X < 0f && turnedKeeper.Position.X > 0f, "After the turn Home should defend the east goal.");
    Assert(
        Vector2.Distance(turnedKeeper.Facing.ToUnitVector(), -keeper.Facing.ToUnitVector()) < 0.001f,
        "A turned player should face the opposite way.");
    Assert(turned.Ball.Position == -second.Ball.Position, "The ball should turn with the court.");
    Assert(turned.LastEvent.Position == -second.LastEvent.Position, "The restart spot should turn with the court.");
    Assert(turned.HomeScore == second.HomeScore && turned.Tick == second.Tick, "A turn should change nothing but directions.");

    Assert(first.AsSeen() == first && first.FromScreen(new PlayerInput(Vector2.UnitX, false)).Move == Vector2.UnitX, "Nothing should turn in the first half.");

    // A stick pushed right on the screen moves the person's player right on the screen in both halves.
    engine.ResumeFromRestart();
    var before = engine.CurrentSnapshot.AsSeen().ActivePlayer.Position;
    for (var tick = 0; tick < 30; tick++)
    {
        engine.StepTick(engine.CurrentSnapshot.FromScreen(new PlayerInput(Vector2.UnitX, ActionDown: false)));
    }

    var after = engine.CurrentSnapshot.AsSeen().ActivePlayer.Position;
    Assert(engine.CurrentSnapshot.Period == 2 && after.X > before.X + 1f, $"A stick pushed right in the second half should move the player right as seen, not from {before.X} to {after.X}.");

    var back = turned.TurnedAround();
    for (var index = 0; index < second.Players.Count; index++)
    {
        Assert(
            Vector2.Distance(back.Players[index].Position, second.Players[index].Position) < 0.0001f
                && MathF.Abs(back.Players[index].Facing.NormalizedDegrees - second.Players[index].Facing.NormalizedDegrees) < 0.01f,
            "Turning twice should give the same view back.");
    }
}

// One frame of the flow with keys only, on a 1280 by 720 screen.
static FlowEvent FlowFrame(MatchFlow flow, MatchSnapshot match, float stickY = 0f, bool button = false, bool pause = false, float seconds = 0f)
{
    return flow.Update(match, new PlayerInput(new Vector2(0f, stickY), button), pause, [], new Vector2(1280f, 720f), seconds, out _);
}

static void StartScreenPicksDifficultyAndStartsMatch()
{
    var match = MatchEngine.CreateDefault(startWithKickoff: true).CurrentSnapshot;
    var flow = new MatchFlow();
    Assert(flow.Screen == MatchScreen.Start && flow.IsMenuOpen && flow.Heading == Product.Name, "The game should open on a start screen headed by the product's name.");
    Assert(flow.Menu.Labels.SequenceEqual(["Play", "Career", "Difficulty: normal"]) && flow.Lines.Count == 0, "The start screen should offer Play, the career and the difficulty, normal first.");

    // A held stick moves the cursor once, and a held button chooses once.
    FlowFrame(flow, match, stickY: 1f);
    FlowFrame(flow, match, stickY: 1f);
    Assert(flow.Cursor == 1, "A stick held down should move the cursor one item, not run to the end or past it.");
    FlowFrame(flow, match);
    FlowFrame(flow, match, stickY: 1f);
    FlowFrame(flow, match, button: true);
    FlowFrame(flow, match, button: true);
    Assert(flow.Difficulty == Difficulty.Hard && flow.Menu.Labels[2] == "Difficulty: hard", "A held button should step the difficulty once.");
    FlowFrame(flow, match);
    FlowFrame(flow, match, button: true);
    FlowFrame(flow, match);
    FlowFrame(flow, match, button: true);
    Assert(flow.Difficulty == Difficulty.Normal, "The difficulty should go round: normal, hard, easy, normal.");
    FlowFrame(flow, match);
    FlowFrame(flow, match, stickY: -1f);
    FlowFrame(flow, match);
    FlowFrame(flow, match, stickY: -1f);
    FlowFrame(flow, match);
    FlowFrame(flow, match, stickY: -1f);
    Assert(flow.Cursor == 0, "A stick held up should stop on the first item.");
    Assert(FlowFrame(flow, match, button: true) == FlowEvent.StartMatch, "The button on Play should ask the host for a match.");
    Assert(flow.Screen == MatchScreen.Playing && !flow.IsMenuOpen && !flow.Menu.IsOpen, "After Play the match should be on screen with no menu.");

    Assert(new MatchFlow(startScreen: false).Screen == MatchScreen.Playing, "A flow asked for no start screen should open in a match.");
}

static void CareerScreenBetweenMatches()
{
    var match = MatchEngine.CreateDefault(startWithKickoff: true).CurrentSnapshot;
    var path = Path.Combine(Path.GetTempPath(), $"swof-career-screen-{Environment.ProcessId}.json");
    try
    {
        var flow = new MatchFlow(tactic: TeamTactic.PushUp, careerPath: path, careerSeed: 5);
        Assert(!File.Exists(path) && flow.Career is null, "Nothing should be read or written until the career is opened.");

        // Lets go of everything, moves down and presses the button.
        FlowEvent Choose(int down, float seconds = 0f)
        {
            FlowFrame(flow, match, seconds: seconds);
            for (var i = 0; i < down; i++)
            {
                FlowFrame(flow, match, stickY: 1f, seconds: seconds);
                FlowFrame(flow, match, seconds: seconds);
            }

            return FlowFrame(flow, match, button: true, seconds: seconds);
        }

        Assert(Choose(1) == FlowEvent.None && flow.Screen == MatchScreen.Career && flow.Heading == "Career", "Career on the start screen should open the career.");
        Assert(flow.Menu.Labels.SequenceEqual(["Play", "Leave"]), "The career should offer its next match and leaving.");
        var lineup = Career.New(5).Lineup();
        Assert(
            flow.Lines.SequenceEqual(
            [
                $"Fixo: {lineup[0].Name}   Left ala: {lineup[1].Name}   Right ala: {lineup[2].Name}   Pivo: {lineup[3].Name}",
                "Coach's tactic: high press",
                "Matches: 0"
            ]),
            $"The career should show the squad in its slots and the coach's tactic ({string.Join(" / ", flow.Lines)}).");
        Assert(File.Exists(path) && Career.LoadOrNew(path, 99).ToJson() == Career.New(5).ToJson(), "A new career should be kept at once, so the squad shown is the squad that plays.");

        // Play, and leave the match early: it counts for nothing and the career is still there.
        Assert(Choose(0) == FlowEvent.StartMatch && flow.Screen == MatchScreen.Playing && flow.Career is not null && flow.Lines.Count == 0, "Play should ask the host for a career match.");
        flow.SetTactic(flow.Career!.Coach.UsualTactic);
        FlowFrame(flow, match, pause: true);
        Assert(Choose(4) == FlowEvent.LeaveMatch && flow.Screen == MatchScreen.Career && flow.Career.MatchesPlayed == 0, "Leaving a career match should go back to the career and count nothing.");

        // Play to full time: the career is finished and saved before the flow sees the end.
        Assert(Choose(0) == FlowEvent.StartMatch, "Play should start the match again.");
        var (own, court) = Training.Drill(flow.Career.Lineup(), flow.Career.Coach, seed: 1);
        flow.FinishCareerMatch(own, court, flow.Tactic, new CareerResult(2, 1));
        match = match with { HomeScore = 2, AwayScore = 1, IsMatchOver = true };
        FlowFrame(flow, match, seconds: 100f);
        Assert(flow.Screen == MatchScreen.Career && flow.Lines[2] == "Matches: 1   Last result: Home 2 - 1 Away", $"Full time should show the career with the result ({string.Join(" / ", flow.Lines)}).");
        Assert(Career.LoadOrNew(path, 99).MatchesPlayed == 1, "Full time should save the career.");
        Assert(Choose(0, seconds: 100.5f) == FlowEvent.None && flow.Screen == MatchScreen.Career, "A press meant for a last shot should not start the next match.");
        Assert(Choose(0, seconds: 101.1f) == FlowEvent.StartMatch, "After a second Play should start the next match.");

        // Leaving the career turns it off for the matches after it.
        match = match with { IsMatchOver = false };
        FlowFrame(flow, match, pause: true, seconds: 102f);
        Assert(Choose(4, seconds: 102f) == FlowEvent.LeaveMatch && Choose(1, seconds: 102f) == FlowEvent.LeaveMatch, "Leave should leave the match, then the career.");
        Assert(flow.Screen == MatchScreen.Start && flow.Career is null && flow.Tactic == TeamTactic.PushUp, "Outside the career there should be no squad, and the person's own tactic should be back.");
        flow.FinishCareerMatch(own, court, flow.Tactic, new CareerResult(9, 0));
        Assert(Career.LoadOrNew(path, 99).MatchesPlayed == 1, "A match outside the career should not count in it.");
        Assert(Choose(0, seconds: 103f) == FlowEvent.StartMatch, "Play should start a plain match.");
        FlowFrame(flow, match with { IsMatchOver = true }, seconds: 200f);
        Assert(flow.Screen == MatchScreen.FullTime, "A plain match should end on the plain result.");
    }
    finally
    {
        File.Delete(path);
    }
}

static void CareerNamesReachTheMatch()
{
    static PlayerState[] Home(MatchEngine engine) => [.. engine.State.Players.Where(player => player.Team == TeamSide.Home && !player.IsGoalkeeper)];

    Assert(new MatchFlow().Lineup is null, "Outside a career there should be no lineup.");
    Assert(
        Home(MatchEngine.CreateDefault()).Select(player => player.Name).SequenceEqual(["Mara", "Rook", "Vale", "Tavi"]),
        "A match outside a career should keep its own names.");

    var path = Path.Combine(Path.GetTempPath(), $"swof-career-names-{Environment.ProcessId}.json");
    try
    {
        // The squad is told apart by name and attributes, and the coach moves at least one of them.
        var career = Enumerable.Range(0, 50).Select(Career.New).First(career => !career.Lineup().SequenceEqual(career.Squad));
        var moved = career.Squad.Where((player, slot) => career.Lineup()[slot] != player).First();
        var json = System.Text.Json.Nodes.JsonNode.Parse(career.ToJson())!;
        json["Squad"]![career.Squad.ToList().IndexOf(moved)]!["Name"] = "Jos\u00e9";
        File.WriteAllText(path, json.ToJsonString());

        var flow = new MatchFlow(careerPath: path);
        flow.OpenCareer();
        var lineup = flow.Lineup!;
        var engine = MatchEngine.CreateDefault(
            outfieldAttributes: [.. lineup.Select(player => player.Attributes), .. MatchEngine.DefaultSquad.Skip(4)],
            homeNames: [.. lineup.Select(player => player.Name)]);
        foreach (var player in career.Squad)
        {
            var name = player == moved ? "Jos?" : player.Name;
            var onCourt = Home(engine).Single(other => other.Name == name);
            Assert(onCourt.Attributes == player.Attributes, $"{name} should still be himself in the slot the coach gave him.");
        }

        Assert(
            engine.CurrentSnapshot.Players[career.Lineup().ToList().IndexOf(moved)].Name == "Jos?",
            "A host should be given a name its font can draw, in the slot the career screen shows.");
        Assert(flow.Career!.Squad.Any(player => player.Name == "Jos\u00e9"), "The career should keep the name as it is spelled.");
    }
    finally
    {
        File.Delete(path);
    }
}

static void CareerScreenRefusesForeignFile()
{
    var match = MatchEngine.CreateDefault(startWithKickoff: true).CurrentSnapshot;
    var path = Path.Combine(Path.GetTempPath(), $"swof-career-refus\u00e9-{Environment.ProcessId}.json");
    try
    {
        var foreign = Career.New(5).ToJson().Replace("\"Version\": 1", "\"Version\": 2");
        File.WriteAllText(path, foreign);
        var flow = new MatchFlow(careerPath: path);
        flow.OpenCareer(intoMatch: true);
        Assert(flow.Screen == MatchScreen.Career && flow.Career is null && flow.Menu.Labels.SequenceEqual(["Leave"]), "A career of another version should not be played.");
        Assert(
            flow.Lines[0].Contains("not a career") && flow.Lines.All(line => line.All(character => character is >= ' ' and <= '~')),
            "The screen should say why, in characters the font has.");
        Assert(File.ReadAllText(path) == foreign, "The refused file should be left as it was.");
        Assert(FlowFrame(flow, match, button: true) == FlowEvent.LeaveMatch && flow.Screen == MatchScreen.Start, "The button should leave for the start screen.");

        // A folder stands where the file should be: the career plays, and the screen says it is not kept.
        File.Delete(path);
        Directory.CreateDirectory(path);
        flow.OpenCareer();
        Assert(flow.Career is not null && flow.Lines.Contains("The career could not be saved:") && flow.Menu.Labels.Count == 2, "A career that cannot be saved should still be played, and say so.");
    }
    finally
    {
        File.Delete(path + ".new");
        if (Directory.Exists(path))
        {
            Directory.Delete(path);
        }

        File.Delete(path);
    }
}

static void MenuButtonNeverReachesMatch()
{
    var engine = MatchEngine.CreateDefault(startWithKickoff: true);
    engine.ResumeFromRestart();
    var flow = new MatchFlow();
    var held = new PlayerInput(Vector2.Zero, ActionDown: true);
    Assert(FlowFrame(flow, engine.CurrentSnapshot, button: true) == FlowEvent.StartMatch, "The button on Play should start the match.");
    Assert(!flow.ForMatch(held).ActionDown, "The press that chose Play should not be the match's.");

    // The host's order: the buffer starts from what the match may see, then the button is let go.
    var buffer = new PlayerInputBuffer();
    buffer.Reset(flow.ForMatch(held));
    var taker = engine.State.Players.Single(player => player.HasPossession);
    for (var tick = 0; tick < 30; tick++)
    {
        var input = new PlayerInput(Vector2.Zero, ActionDown: tick < 6);
        FlowFrame(flow, engine.CurrentSnapshot, button: input.ActionDown);
        buffer.Capture(flow.ForMatch(input));
        engine.StepTick(buffer.ConsumeForTick());
        Assert(taker.HasPossession, $"Letting go of the button that chose Play should not pass the kickoff (tick {tick}).");
    }

    FlowFrame(flow, engine.CurrentSnapshot, button: true);
    Assert(flow.ForMatch(held).ActionDown, "A press made after the button was let go should be the match's.");

    // The same for the pause key closing the menu while the button is down.
    FlowFrame(flow, engine.CurrentSnapshot);
    FlowFrame(flow, engine.CurrentSnapshot, pause: true);
    FlowFrame(flow, engine.CurrentSnapshot, stickY: 1f);
    FlowFrame(flow, engine.CurrentSnapshot, button: true);
    Assert(flow.Screen == MatchScreen.Paused, "Choosing a tactic should leave the pause menu open.");
    FlowFrame(flow, engine.CurrentSnapshot, button: true, pause: true);
    Assert(flow.Screen == MatchScreen.Playing && !flow.ForMatch(held).ActionDown, "A button down when the pause menu closes should wait to be let go.");
}

static void PauseMenuChangesTacticAndLeavesMatch()
{
    var match = MatchEngine.CreateDefault(startWithKickoff: true).CurrentSnapshot;
    var flow = new MatchFlow(startScreen: false);
    FlowFrame(flow, match, pause: true);
    Assert(flow.Screen == MatchScreen.Paused && flow.Heading == "Paused" && flow.Menu.IsOpen, "The pause key should open the pause menu.");
    Assert(
        flow.Menu.Labels.SequenceEqual(["Resume", "Tactic: high press (on)", "Tactic: half court", "Tactic: push up", "Leave match"]),
        "The pause menu should offer resume, the three tactics with the one in use marked, and leaving.");

    void Down(int times)
    {
        for (var i = 0; i < times; i++)
        {
            FlowFrame(flow, match, stickY: 1f);
            FlowFrame(flow, match);
        }
    }

    FlowFrame(flow, match, stickY: 1f);
    FlowFrame(flow, match, stickY: 1f);
    FlowFrame(flow, match, stickY: 1f);
    Assert(flow.Cursor == 1, "A stick held down should move the cursor one item, not one a frame.");
    FlowFrame(flow, match);
    Down(2);
    Assert(FlowFrame(flow, match, button: true) == FlowEvent.TacticChanged && flow.Tactic == TeamTactic.PushUp, "Choosing a tactic should change it and tell the host.");
    Assert(flow.Screen == MatchScreen.Paused && flow.Menu.Labels[3] == "Tactic: push up (on)", "The menu should stay open and mark the new tactic.");
    FlowFrame(flow, match);
    Down(5);
    Assert(flow.Cursor == 4, "The cursor should stop on the last item.");
    Assert(FlowFrame(flow, match, button: true) == FlowEvent.LeaveMatch && flow.Screen == MatchScreen.Start, "Leave match should go back to the start screen.");
    Assert(flow.Tactic == TeamTactic.PushUp, "The tactic chosen should be kept for the next match.");

    // Resume, and the pause key as a toggle.
    flow = new MatchFlow(startScreen: false);
    FlowFrame(flow, match, pause: true);
    Assert(FlowFrame(flow, match, button: true) == FlowEvent.None && flow.Screen == MatchScreen.Playing, "Resume should go back to the match.");
    FlowFrame(flow, match);
    FlowFrame(flow, match, pause: true);
    FlowFrame(flow, match, pause: true);
    Assert(flow.Screen == MatchScreen.Playing, "The pause key should close the menu it opened.");

    // The stick does nothing to a menu that is not open, and the pause key does nothing on the start screen.
    FlowFrame(flow, match, stickY: 1f);
    Assert(flow.Cursor == 0, "The stick should not move a cursor during play.");
    var start = new MatchFlow();
    FlowFrame(start, match, pause: true);
    Assert(start.Screen == MatchScreen.Start, "The pause key should do nothing on the start screen.");
}

static void FullTimeShowsResultAndWaits()
{
    var match = MatchEngine.CreateDefault(startWithKickoff: true).CurrentSnapshot with { HomeScore = 2, AwayScore = 1, IsMatchOver = true };
    var flow = new MatchFlow(startScreen: false);
    FlowFrame(flow, match, seconds: 100f);
    Assert(flow.Screen == MatchScreen.FullTime && flow.Heading == "Full time   Home 2 - 1 Away", "Full time should show the result.");
    Assert(flow.Menu.Labels.SequenceEqual(["New match", "Leave match"]), "Full time should offer a new match and leaving.");

    // A press meant for a last shot lands in the first second and must not start the next match.
    Assert(FlowFrame(flow, match, button: true, seconds: 100.5f) == FlowEvent.None && flow.Screen == MatchScreen.FullTime, "Nothing should be chosen in the first second of the result.");
    FlowFrame(flow, match, seconds: 100.6f);
    FlowFrame(flow, match, pause: true, seconds: 100.7f);
    Assert(flow.Screen == MatchScreen.FullTime, "The pause key should not close the result.");
    Assert(FlowFrame(flow, match, button: true, seconds: 101.1f) == FlowEvent.StartMatch && flow.Screen == MatchScreen.Playing, "After a second the button should start a new match.");

    // The other item leaves.
    flow = new MatchFlow(startScreen: false);
    FlowFrame(flow, match);
    FlowFrame(flow, match, stickY: 1f, seconds: 2f);
    Assert(FlowFrame(flow, match, button: true, seconds: 2.1f) == FlowEvent.LeaveMatch && flow.Screen == MatchScreen.Start, "Leave match at full time should go to the start screen.");
    FlowFrame(flow, match, seconds: 3f);
    Assert(flow.Screen == MatchScreen.Start, "A finished match behind the start screen should not bring the result back.");
}

static void TouchOnPlayStartsMatchAndStaysMenus()
{
    var match = MatchEngine.CreateDefault(startWithKickoff: true).CurrentSnapshot;
    var screen = new Vector2(1280f, 720f);
    var flow = new MatchFlow();
    var play = flow.Menu.ItemBounds(0, screen);
    var finger = new TouchPoint(0, (play.Min + play.Max) / 2f);

    var result = flow.Update(match, PlayerInput.Empty, false, [finger], screen, 0f, out var remaining);
    Assert(result == FlowEvent.StartMatch && flow.Screen == MatchScreen.Playing, "A touch on Play should start the match.");
    Assert(remaining.Count == 0, "The touch that chose Play should not also be the stick or the button.");
    flow.Update(match, PlayerInput.Empty, false, [finger], screen, 0.1f, out remaining);
    Assert(remaining.Count == 0 && flow.Screen == MatchScreen.Playing, "A finger still down after Play should stay the menu's and choose nothing more.");
    flow.Update(match, PlayerInput.Empty, false, [], screen, 0.2f, out _);
    flow.Update(match, PlayerInput.Empty, false, [finger], screen, 0.3f, out remaining);
    Assert(remaining.Count == 1, "A new touch during play should be the match's.");

    // The pause button in the corner opens the pause menu.
    flow.Update(match, PlayerInput.Empty, false, [], screen, 0.4f, out _);
    var corner = PauseMenu.ButtonBounds(screen);
    flow.Update(match, PlayerInput.Empty, false, [new TouchPoint(1, (corner.Min + corner.Max) / 2f)], screen, 0.5f, out remaining);
    Assert(flow.Screen == MatchScreen.Paused && remaining.Count == 0, "A touch on the pause button should open the pause menu.");
}

static void DifficultyChangesOpponentOnly()
{
    var squad = MatchEngine.DefaultSquad;
    foreach (var level in Difficulty.All)
    {
        var changed = level.Squad(squad, TeamSide.Away);
        Assert(changed.Take(4).SequenceEqual(squad.Take(4)), $"{level.Name}: the person's players should be as they were.");
        for (var i = 4; i < 8; i++)
        {
            Assert(changed[i].Speed <= squad[i].Speed, $"{level.Name}: no level should make an opponent faster than it is.");
            Assert(changed[i] with { Speed = squad[i].Speed } == squad[i], $"{level.Name}: only speed should change.");
        }
    }

    Assert(Difficulty.Easy.Squad(squad, TeamSide.Away).Skip(4).Zip(squad.Skip(4)).All(pair => pair.First.Speed < pair.Second.Speed || pair.Second.Speed == 0), "Easy opponents should be slower.");
    Assert(Difficulty.Normal.Squad(squad, TeamSide.Away).SequenceEqual(squad), "Normal should change nobody.");
    Assert(
        (Difficulty.Easy.OpponentShotTouch, Difficulty.Normal.OpponentShotTouch, Difficulty.Hard.OpponentShotTouch) == (ShotTouch.None, ShotTouch.Curl, ShotTouch.CurlAndLift),
        "Each level should do more with a shot than the one below.");

    var match = MatchEngine.CreateDefault(startWithKickoff: true).CurrentSnapshot;
    var computers = ComputerPlayerController.CreateDefault(match);
    Difficulty.Hard.Brief(computers, TeamSide.Away, 360f);
    Assert(computers.TacticNow(match, TeamSide.Away) == TeamTactic.PushUp, "A hard opponent should push up.");
    Assert(computers.TacticNow(match, TeamSide.Home) == TeamTactic.HighPress, "The person's team should keep its own tactic.");

    // Its coach: a hard opponent that leads late waits at halfway, which no tactic alone does.
    match = match with { AwayScore = 1 };
    var nobody = new Dictionary<int, PlayerInput>();
    for (var tick = 0; tick < 330 * 60; tick += 30)
    {
        match = match with { Tick = tick + 1, ClockSeconds = tick / 60f };
        computers.CreateControlFrame(match, nobody);
    }

    Assert(computers.TacticNow(match, TeamSide.Away) == TeamTactic.HalfCourt, "A hard opponent should have a coach that changes its tactic by the score.");

    var easy = ComputerPlayerController.CreateDefault(match);
    Difficulty.Easy.Brief(easy, TeamSide.Away, 360f);
    easy.CreateControlFrame(match, nobody);
    Assert(easy.TacticNow(match, TeamSide.Away) == TeamTactic.HighPress, "An easy opponent should have no coach.");
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static bool Near(float actual, float expected)
{
    return MathF.Abs(actual - expected) < 0.0001f;
}

sealed class StubPlayerInstruction(PlayerInstructionCandidate? candidate) : IPlayerInstruction
{
    public PlayerInstructionCandidate? Evaluate(PlayerDecisionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return candidate;
    }
}
