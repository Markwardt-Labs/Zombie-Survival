# Zombie Survival

A multiplayer, belt-scroll zombie survival game made with Godot 4.7 and C#. Cross a procedurally generated city on foot, scavenge its buildings, shelter from hordes, and reach the gated manor to build a home base.

## Playing

- Menu: Continue, Start, Load, Join, Character, Settings, Quit. Host a game from Start, join with an address from Join. Character (also in the pause menu) edits the survivor with a live preview.
- Move with WASD or arrows, Shift to sprint, Space/J/click to attack, E to interact, Tab or I for inventory, Q to heal, R for secondary actions, Esc to pause.
- Your first goal is the manor at the top right of the city. A SHELTER arrow points to the nearest defensible building when a scream warns of a horde.

## Running

```
dotnet build ZombieSurvival.csproj
godot --path .
```

Tests: `godot --headless --path . --run-tests --quit-on-finish`.
