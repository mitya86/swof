namespace Swof.Engine;

public sealed record RefereeCard(long Tick, TeamSide Team, byte Shirt, bool Red);

public sealed partial class MatchEngine
{
    private readonly HashSet<int> cautioned = new();
    public RefereeCard? LastCard { get; private set; }
    public bool OnYellow(int id) => cautioned.Contains(id);

    private void Book(PlayerState player)
    {
        bool red = cautioned.Remove(player.Id);
        LastCard = new(State.Tick, player.Team, player.ShirtNumber, red);
        if (!red)
        {
            cautioned.Add(player.Id);
            return;
        }

        // Keep the control slot and formation, but bring on a fresh substitute.
        var shirt = (byte)(player.ShirtNumber < 12 ? 12 : player.ShirtNumber + 1);
        while (State.Players.Any(p => p.Team == player.Team && p.ShirtNumber == shirt))
            shirt = shirt == byte.MaxValue ? (byte)12 : (byte)(shirt + 1);
        var substitute = CreatePlayer(player.Id, $"Sub {shirt}", shirt, player.Team,
            player.FutsalRole, player.KickoffPosition, Tuning, player.Facing, PlayerAttributes.DefaultOutfield);
        substitute.Position = player.Position;
        State.ReplacePlayer(substitute);
    }
}
