using System.Numerics;
namespace Swof.Engine;

public sealed partial class MatchEngine
{
    public enum TeamSkill { OneTwo, Switch }
    private sealed record Run(PlayerState Runner, PlayerState Partner, Vector2 Destination, long Deadline, bool Back = false);
    private Run? giveAndGo;
    public bool Returning => giveAndGo is not null;
    public bool RedSkill => Duel && State.Ball.PossessorId == RedId;

    private static bool Available(PlayerState player) =>
        !player.IsGoalkeeper && !player.IsSliding && !player.IsRecoveringFromSlide;

    private bool OpenLane(PlayerState from, PlayerState to, Vector2 destination)
    {
        foreach (var other in State.Players)
        {
            if (other == from || other == to) continue;
            float clearance = other.Team == from.Team ? 0.85f : 1.45f;
            var point = ClosestPointOnSegment(other.Position, from.Position, destination);
            if (Vector2.DistanceSquared(other.Position, point) < clearance * clearance) return false;
        }
        return true;
    }

    private Vector2 RunTo(PlayerState passer, PlayerState partner)
    {
        float forward = passer.Team == TeamSide.Home ? 1 : -1;
        float side = partner.Position.Y > passer.Position.Y ? -1 : 1;
        return passer.Position + new Vector2(1.8f * forward, 1.2f * side);
    }

    public PlayerState? SkillTarget(TeamSkill skill)
    {
        var passer = RedSkill ? RedPlayer : State.ActivePlayer;
        if (IsPractice || Returning || State.IsMatchOver || State.IsBallOutOfPlay ||
            !Available(passer) || !passer.HasPossession || State.Ball.PossessorId != passer.Id ||
            !HumanTeam(passer.Team) || _spotKickTakerId != null || passer.ActionCharge01 > 0 ||
            Kit(passer).Fire != 0 || (_restartWallTicks > 0 && _restartWallKind != RestartKind.Kickoff))
        {
            return null;
        }
        PlayerState? best = null;
        float bestScore = float.NegativeInfinity;
        foreach (var mate in State.Players)
        {
            if (mate.Team != passer.Team || mate == passer || !Available(mate)) continue;
            var delta = mate.Position - passer.Position;
            float distance = delta.Length();
            if (distance < 3 || distance > Math.Min(18, Tuning.PassTargetMaxDistance) ||
                !OpenLane(passer, mate, mate.Position)) continue;
            float score;
            if (skill == TeamSkill.OneTwo)
            {
                var destination = RunTo(passer, mate);
                if (distance > 10 || MathF.Abs(delta.Y) < 1.5f ||
                    MathF.Abs(destination.X) > 19 || MathF.Abs(destination.Y) > 9 ||
                    !OpenLane(mate, passer, destination)) continue;
                score = Vector2.Dot(delta / distance, passer.Facing.ToUnitVector()) - distance * .05f;
            }
            else
            {
                if (mate.Position.Y * passer.Position.Y >= 0 || MathF.Abs(delta.Y) < 7) continue;
                score = MathF.Abs(delta.Y);
            }
            if (score > bestScore)
            {
                best = mate;
                bestScore = score;
            }
        }
        return best;
    }

    public void RequestSkill(TeamSkill skill, bool red)
    {
        if (red != RedSkill || SkillTarget(skill) is not { } target) return;
        _quickPass = target;
        if (skill == TeamSkill.OneTwo)
        {
            var runner = red ? RedPlayer : State.ActivePlayer;
            giveAndGo = new Run(runner, target, RunTo(runner, target), State.Tick + 120);
        }
    }

    internal float MovementScale(PlayerState player) =>
        giveAndGo is { } run && player != run.Runner && player != run.Partner ? .93f : 1f;

    private bool IsExchange(PlayerState from, PlayerState? to) =>
        giveAndGo is { } run && (run.Back
            ? from == run.Partner && to == run.Runner
            : from == run.Runner && to == run.Partner);

    private void CheckExchange()
    {
        if (giveAndGo is not { } run) return;
        var target = run.Back ? run.Runner : run.Partner;
        bool stillInFlight = !State.Ball.IsPossessed && _passReceiverId == target.Id;
        bool readyToReturn = !run.Back && run.Partner.HasPossession;
        if (State.IsBallOutOfPlay || State.IsMatchOver || State.Tick >= run.Deadline ||
            (!stillInFlight && !readyToReturn) || !Available(run.Runner) || !Available(run.Partner))
        {
            giveAndGo = null;
        }
    }

    private void ContinueRun(Dictionary<int, PlayerInput> inputs)
    {
        if (giveAndGo is not { } run) return;
        if (run.Back) return;
        var (runner, partner, destination, deadline, _) = run;
        if (_quickPass == partner && runner.HasPossession) return;
        if (State.IsBallOutOfPlay || State.IsMatchOver || State.Tick >= deadline ||
            !Available(runner) || !Available(partner) || !inputs.TryGetValue(partner.Id, out var control) ||
            control.ActionDown || _quickPass != null || Kit(partner).Fire != 0)
        {
            giveAndGo = null;
            return;
        }
        if (partner.HasPossession)
        {
            if (Vector2.DistanceSquared(runner.Position, partner.Position) > 2.25f &&
                OpenLane(partner, runner, runner.Position))
            {
                _quickPass = runner;
                giveAndGo = run with { Back = true };
                return;
            }
            giveAndGo = null;
            return;
        }
        if (State.Ball.IsPossessed || _passReceiverId != partner.Id)
        {
            giveAndGo = null;
            return;
        }
        var move = destination - runner.Position;
        inputs[runner.Id] = new PlayerInput(move.LengthSquared() > .04f ? move : Vector2.Zero, false);
    }
}
