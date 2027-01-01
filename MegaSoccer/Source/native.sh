set -e
clang -fobjc-arc -O2 -dynamiclib -framework Foundation -framework GameController GameControllers.m -o libTeamPads.dylib
