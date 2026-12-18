using System.Numerics;
using Swof.Engine.AI;

namespace Swof.Engine;

/// <summary>The product's name, written once.</summary>
public static class Product
{
    public const string Name = "SWOF";
}

public enum MatchScreen
{
    Start,
    Playing,
    Paused,
    FullTime,

    /// <summary>The career between matches, or why it could not be opened.</summary>
    Career
}

/// <summary>What the host must do after a read of the flow.</summary>
public enum FlowEvent
{
    None,

    /// <summary>
    /// Start a new match with <see cref="MatchFlow.Difficulty"/> and <see cref="MatchFlow.Tactic"/>, and with Home as
    /// the squad of <see cref="MatchFlow.Career"/> when there is one.
    /// </summary>
    StartMatch,

    /// <summary>The match or the career was left; a fresh match waits behind the menu.</summary>
    LeaveMatch,

    /// <summary><see cref="MatchFlow.Tactic"/> changed during a match.</summary>
    TacticChanged
}

/// <summary>
/// Which screen the game is on and what its menu holds: the start screen, the career between its matches, the
/// match, the pause menu and the result at full time. A host draws <see cref="Heading"/>, <see cref="Lines"/> and
/// <see cref="Menu"/> and acts on the events; it decides nothing itself. Menus are worked with the same stick and
/// button as the match, or by touching an item.
/// </summary>
public sealed class MatchFlow
{
    /// <summary>A touch or press meant for a last shot must not start the next match before the result is seen.</summary>
    public const float ResultHoldSeconds = 1f;

    public static IReadOnlyList<TeamTactic> Tactics { get; } = [TeamTactic.HighPress, TeamTactic.HalfCourt, TeamTactic.PushUp];

    private static readonly string[] SlotNames = ["Fixo", "Left ala", "Right ala", "Pivo"];

    private readonly string _careerPath;
    private readonly int _careerSeed;
    private int _stick;
    private bool _buttonDown;
    private bool _buttonIsMenus;
    private float _heldUntilSeconds;
    private string _result = string.Empty;
    private string? _careerProblem;
    private TeamTactic _tacticOutsideCareer;

    /// <param name="startScreen">False opens straight into a match, for demos and captured frames.</param>
    /// <param name="tactic">The person's team's tactic at the start.</param>
    /// <param name="careerPath">The file the career is kept in; <see cref="AI.Career.DefaultPath"/> when omitted. Nothing is read until the career is opened.</param>
    /// <param name="careerSeed">What a new career is rolled from when there is no file.</param>
    public MatchFlow(bool startScreen = true, TeamTactic? tactic = null, string? careerPath = null, int careerSeed = 0)
    {
        Tactic = tactic ?? TeamTactic.HighPress;
        _tacticOutsideCareer = Tactic;
        _careerPath = careerPath ?? Career.DefaultPath;
        _careerSeed = careerSeed;
        Show(startScreen ? MatchScreen.Start : MatchScreen.Playing, 0f);
    }

    public PauseMenu Menu { get; } = new([]);

    public MatchScreen Screen { get; private set; }

    public Difficulty Difficulty { get; private set; } = Difficulty.Normal;

    /// <summary>The person's team's tactic.</summary>
    public TeamTactic Tactic { get; private set; }

    /// <summary>The career being played, or null outside one.</summary>
    public Career? Career { get; private set; }

    /// <summary>
    /// The career's players in the slots they take in the next match, named as a host can draw them, or null outside a
    /// career. The career keeps the names as its file spells them.
    /// </summary>
    public IReadOnlyList<SquadPlayer>? Lineup =>
        Career is null ? null : [.. Career.Lineup().Select(player => player with { Name = Drawable(player.Name) })];

    /// <summary>The item the stick is on.</summary>
    public int Cursor { get; private set; }

    public bool IsMenuOpen => Screen != MatchScreen.Playing;

    /// <summary>The line above the menu.</summary>
    public string Heading => Screen switch
    {
        MatchScreen.Start => Product.Name,
        MatchScreen.Paused => "Paused",
        MatchScreen.FullTime => _result,
        MatchScreen.Career => "Career",
        _ => string.Empty
    };

    /// <summary>Plain text between the heading and the menu, one string a line: only the career screen has any.</summary>
    public IReadOnlyList<string> Lines { get; private set; } = [];

    /// <summary>
    /// The input the match may see. A button that was down while a menu was open stays the menu's until it is
    /// let go, so the press that chose Play or Resume is never also a pass.
    /// </summary>
    public PlayerInput ForMatch(PlayerInput input)
    {
        return _buttonIsMenus ? input with { ActionDown = false } : input;
    }

    /// <summary>Opens the pause menu, if a match is being played.</summary>
    public void Pause(float seconds = 0f)
    {
        if (Screen == MatchScreen.Playing)
        {
            Show(MatchScreen.Paused, seconds);
        }
    }

    /// <summary>
    /// Opens the career: loads its file, or rolls one and saves it at once, so the squad shown is the squad kept. A
    /// file that cannot be read as a career is left as it is, and the screen says so and offers only to leave.
    /// </summary>
    /// <param name="intoMatch">Goes straight into a match when the career opened, for demos and captured frames.</param>
    /// <param name="seconds">The clock <see cref="Update"/> is given.</param>
    public void OpenCareer(bool intoMatch = false, float seconds = 0f)
    {
        _tacticOutsideCareer = Tactic;
        _careerProblem = null;
        Career = null;
        try
        {
            var isNew = !File.Exists(_careerPath);
            Career = Career.LoadOrNew(_careerPath, _careerSeed);
            if (isNew)
            {
                SaveCareer();
            }
        }
        catch (InvalidDataException)
        {
            _careerProblem = "This file is not a career this version can read. It was left as it is:";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _careerProblem = "The career file could not be opened:";
        }

        Show(intoMatch && Career is not null ? MatchScreen.Playing : MatchScreen.Career, seconds);
    }

    /// <summary>
    /// Finishes the career's match: the squad and coach develop from it and the career is saved. Call it once, when
    /// the match ends and before the next <see cref="Update"/>, which shows the career again. Does nothing outside one.
    /// </summary>
    /// <inheritdoc cref="Career.AfterMatch" path="/param"/>
    public void FinishCareerMatch(IReadOnlyList<PlayerSpells> spells, PlayerSpells court, TeamTactic tactic, CareerResult result)
    {
        if (Career is null)
        {
            return;
        }

        Career.AfterMatch(spells, court, tactic, result);
        SaveCareer();
    }

    public void SetTactic(TeamTactic tactic)
    {
        Tactic = tactic;
        SetLabels();
    }

    /// <summary>
    /// Reads one frame. Call it every frame, also during play, because a press or a touch is new only when it was
    /// absent from the read before.
    /// </summary>
    /// <param name="match">The match as it stands.</param>
    /// <param name="input">The stick and button as read on the screen, before any turn for changed ends.</param>
    /// <param name="pausePressed">Whether the pause key was pressed this frame.</param>
    /// <param name="touches">Every touch held this frame.</param>
    /// <param name="screenSize">The screen in pixels.</param>
    /// <param name="seconds">A clock that keeps running while paused.</param>
    /// <param name="remaining">The touches left for the stick and the action button.</param>
    public FlowEvent Update(
        MatchSnapshot match,
        PlayerInput input,
        bool pausePressed,
        IReadOnlyList<TouchPoint> touches,
        Vector2 screenSize,
        float seconds,
        out IReadOnlyList<TouchPoint> remaining)
    {
        ArgumentNullException.ThrowIfNull(match);
        if (match.IsMatchOver && Screen is MatchScreen.Playing or MatchScreen.Paused)
        {
            _result = $"Full time   Home {match.HomeScore} - {match.AwayScore} Away";
            // A career's own screen shows the result along with what the match did to the squad's plans.
            Show(Career is null ? MatchScreen.FullTime : MatchScreen.Career, seconds);
            _heldUntilSeconds = seconds + ResultHoldSeconds;
        }
        else if (pausePressed && Screen is MatchScreen.Playing or MatchScreen.Paused)
        {
            Show(Screen == MatchScreen.Playing ? MatchScreen.Paused : MatchScreen.Playing, seconds);
        }

        var chosen = Menu.Read(touches, screenSize, out remaining);
        if (Screen == MatchScreen.Playing && Menu.IsOpen)
        {
            // The pause button in the corner was touched.
            Show(MatchScreen.Paused, seconds);
        }

        // A held stick moves the cursor once, and a held button chooses once.
        var stick = input.Move.Y > 0.5f ? 1 : input.Move.Y < -0.5f ? -1 : 0;
        var moved = stick != 0 && stick != _stick;
        _stick = stick;
        var pressed = input.ActionDown && !_buttonDown;
        _buttonDown = input.ActionDown;
        _buttonIsMenus = input.ActionDown && (_buttonIsMenus || IsMenuOpen);
        if (!IsMenuOpen)
        {
            return FlowEvent.None;
        }

        if (moved)
        {
            Cursor = Math.Clamp(Cursor + stick, 0, Menu.Labels.Count - 1);
        }

        chosen ??= pressed ? Cursor : null;
        if (chosen is not int item || seconds < _heldUntilSeconds)
        {
            return FlowEvent.None;
        }

        Cursor = item;
        return Choose(item, seconds);
    }

    private FlowEvent Choose(int item, float seconds)
    {
        switch (Screen)
        {
            case MatchScreen.Start when item == 1:
                OpenCareer(seconds: seconds);
                return FlowEvent.None;
            case MatchScreen.Start when item == 2:
                Difficulty = Difficulty.All[(Difficulty.All.ToList().IndexOf(Difficulty) + 1) % Difficulty.All.Count];
                SetLabels();
                return FlowEvent.None;
            case MatchScreen.Paused when item >= 1 && item <= Tactics.Count:
                SetTactic(Tactics[item - 1]);
                return FlowEvent.TacticChanged;
            case MatchScreen.Paused when item == 0:
                Show(MatchScreen.Playing, seconds);
                return FlowEvent.None;
            case MatchScreen.Start or MatchScreen.FullTime when item == 0:
            case MatchScreen.Career when item == 0 && Career is not null:
                Show(MatchScreen.Playing, seconds);
                return FlowEvent.StartMatch;
            case MatchScreen.Paused when Career is not null:
                // A match left early is not played: it counts for nothing in the career.
                Show(MatchScreen.Career, seconds);
                return FlowEvent.LeaveMatch;
            default:
                if (Screen == MatchScreen.Career)
                {
                    // The coach picked the tactic in the career; outside it the person's own choice is back.
                    Career = null;
                    Tactic = _tacticOutsideCareer;
                }

                Show(MatchScreen.Start, seconds);
                return FlowEvent.LeaveMatch;
        }
    }

    private void Show(MatchScreen screen, float seconds)
    {
        Screen = screen;
        Cursor = 0;
        _heldUntilSeconds = 0f;
        SetLabels();
        if (IsMenuOpen)
        {
            Menu.Open();
        }
        else
        {
            Menu.Close();
        }
    }

    private void SetLabels()
    {
        Menu.Labels = Screen switch
        {
            MatchScreen.Start => ["Play", "Career", $"Difficulty: {Difficulty.Name}"],
            MatchScreen.Career => Career is null ? ["Leave"] : ["Play", "Leave"],
            MatchScreen.FullTime => ["New match", "Leave match"],
            _ => ["Resume", .. Tactics.Select(tactic => tactic == Tactic ? $"Tactic: {tactic.Name} (on)" : $"Tactic: {tactic.Name}"), "Leave match"]
        };
        Lines = Screen == MatchScreen.Career ? [.. CareerLines().Select(Drawable)] : [];
    }

    private IEnumerable<string> CareerLines()
    {
        if (Career is not null && Lineup is { } lineup)
        {
            yield return string.Join("   ", lineup.Select((player, slot) => $"{SlotNames[slot]}: {player.Name}"));
            yield return $"Coach's tactic: {Career.Coach.UsualTactic.Name}";
            yield return Career.LastResult is { } last
                ? $"Matches: {Career.MatchesPlayed}   Last result: Home {last.Scored} - {last.Conceded} Away"
                : $"Matches: {Career.MatchesPlayed}";
        }

        if (_careerProblem is not null)
        {
            yield return _careerProblem;
            yield return _careerPath;
        }
    }

    /// <summary>The hosts' font has only printable ASCII and throws on anything else, and a file's names and a path can hold anything.</summary>
    private static string Drawable(string line) => string.Concat(line.Select(character => character is >= ' ' and <= '~' ? character : '?'));

    private void SaveCareer()
    {
        try
        {
            Career!.Save(_careerPath);
            _careerProblem = null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _careerProblem = "The career could not be saved:";
        }
    }
}
