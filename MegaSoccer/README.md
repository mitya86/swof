# Mega Soccer

Use [Source](Source/) for new changes. It starts from Mega Soccer 47 and includes its own art, controller support and checks. Its match engine is the repository's `Swof.Engine`, which holds Mega Soccer's powers, moves and cards; `tools/check.sh full` builds the game and runs its checks.

The Archive folder beside Source holds the original game folders, artwork, drawing boards, videos, experiments and builds. Git ignores it, so it exists only on the original computer. Its Mega47 folder is the snapshot Source started from. Some archived scripts edit source files in place. They are historical tools and are unnecessary for building the game.

On the original computer, open Mega Soccer 47.app in the Archive folder to play the archived version. Its launcher uses a computer-specific .NET path. The old session paths are shortcuts to the archive.

## Build the current game on macOS

Install the .NET 10 SDK and Xcode command line tools. From the repository root, run

```sh
cd MegaSoccer/Source
sh native.sh
dotnet build Powers.csproj -c Release
dotnet bin/Release/net10.0/Powers.dll --checks
dotnet bin/Release/net10.0/Powers.dll
```

Build the native controller library before the .NET build so it is copied into the output.

## Backups

Git holds only Source. It ignores the Archive folder and generated files such as native binaries, build folders and logs. For a complete backup, copy the whole MegaSoccer folder. A Git checkout alone has no archive and will require a rebuild.
