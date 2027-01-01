# Mega Soccer on the SWOF engine

A 5v5 arcade futsal game and the deterministic engine it runs on.

## Projects

- `MegaSoccer`: the game (powers, a shop, one-two and switch moves, pass guides, cards). macOS only. See [MegaSoccer/README.md](MegaSoccer/README.md) for how to build and play it.
- `Swof.Engine`: portable match simulation, rules, physics, and state. It advances in fixed 60 Hz ticks with `MatchEngine.StepTick(input)`; a host calls `MatchEngine.Step(deltaSeconds, input)` and draws `MatchEngine.GetRenderSnapshot()`, which interpolates between immutable snapshots.
- `Swof.Engine.Tests`: dependency-free behavior scenarios and the unattended match runner.

The earlier hosts (`Swof.Game` on MonoGame for desktop, `Swof.Droid` for Android, `Swof.Windows` on WPF) were removed in January 2027. The last commit with them is `b3404db`.

## Research Notes

- [SWOS-inspired physics contract](docs/research/swos-physics-contract.md)
- [SWOS local file inventory](docs/research/swos-file-inventory.md)
- [SWOS player facing notes](docs/research/swos-player-facing.md)
- [SWOS dribbling and ball control notes](docs/research/swos-dribbling-and-ball-control.md)
- [SWOS one-button action and aftertouch notes](docs/research/swos-one-button-action.md)
- [SWOS goalkeeper control and match-person model](docs/research/swos-goalkeeper-control.md)
- [Player connection, responsiveness, and game-feel research](docs/research/player-connection-and-game-feel.md)
- [SWOS movement measurement setup](docs/research/swos-movement-measurement-setup.md)

## Useful Commands

```bash
tools/check.sh          # behavior scenarios + whitespace check
tools/check.sh full     # also format verification and, on macOS, Mega Soccer's build and checks
tools/check.sh matches  # 100 unattended computer-versus-computer matches
```

The repository uses the .NET 10 SDK. `CLAUDE.md` lists every mode of `tools/check.sh`.
