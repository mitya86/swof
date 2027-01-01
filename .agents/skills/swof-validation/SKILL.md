---
name: swof-validation
description: Use when choosing, running, or interpreting validation for changes in the SWOF .NET/MonoGame repository, including the executable behavior scenarios, formatting, diff checks, Mega Soccer's own checks, persisted-tuning checks, and environment-failure triage. Trigger before completing implementation or when checks fail. Do not treat automated validation as proof of subjective game feel.
---

# SWOF Validation

Run the smallest credible gate set for the change, then separate source failures, environment failures, startup integration, and hands-on acceptance.

## Choose A Gate Set

Read [quality-gates.md](references/quality-gates.md), then run a gate from the repository root.

On any OS (this is what CI runs):

```bash
tools/check.sh                # fast: behavior scenarios + git diff --check
tools/check.sh fast "tackle"  # only scenarios whose name contains the filter
tools/check.sh full           # fast + format verification + Mega Soccer build and checks (macOS)
tools/check.sh matches        # 100 unattended computer-versus-computer matches (liveness, plus the match-shape pass marks in MatchRunner.FailedMarks)
tools/check.sh matches 100 1 equal   # identical squads: adds the balance pass marks
tools/check.sh diff           # the same 100 matches on main and on this working tree; any difference fails
```

- Use `fast` while iterating on engine behavior and `full` before handing off code.
- After a change under `MegaSoccer/Source`, `full` on macOS is the gate: it builds the game and runs `Powers.dll --checks`.
- For skills, agent configuration, or documentation-only changes, validate those artifacts directly and run `git diff --check`; do not spend time rebuilding unrelated game code.

## Interpret Results

- `Swof.Engine.Tests` is a dependency-free executable scenario runner. `dotnet test` alone can build it without executing its scenarios, so always run the project explicitly for behavior coverage.
- A deterministic scenario failure is a product regression until evidence shows the scenario is invalid.
- `NU1301` usually means NuGet access failed. Retry with approved network access before blaming source.
- `NU1900` can be unreachable vulnerability metadata; report it, but distinguish a warning from a compiler failure.
- No automated check can prove that motion is smooth, tempo is readable, or touch feels good. Mark those as awaiting play confirmation.
- If changed defaults appear ignored, inspect the loaded profile, `SWOF/physics-tuning.json` under the OS local application-data folder (`%LOCALAPPDATA%` on Windows), and `PhysicsTuning.CurrentProfileVersion`.

## Handoff Evidence

Report commands, scenario count, errors/warnings, and any unverified perceptual criterion. Preserve unrelated worktree changes and do not commit or push without authority.
