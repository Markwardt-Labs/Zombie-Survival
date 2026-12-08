# Zombie Survival

A multiplayer, belt-scroll zombie survival game made with Godot 4.7 and C#. Cross a procedurally generated city on foot, scavenge its buildings, shelter from hordes, and reach the gated manor to build a home base.

## Playing

- Menu: Continue, Start, Load, Join, Character, Settings, Quit. Host a game from Start, join with an address from Join. Character (also in the pause menu) edits the survivor with a live preview.
- Move with WASD or arrows, Shift to sprint, Space/J/click to attack, E to interact (also to go through doors, alleys and stairs), Tab or I for inventory, Q to heal, R for secondary actions (barricade, repair), Z to open or close a door without going through, F for the flashlight, Esc to pause.
- Your first goal is the manor at the top right of the city, and nothing points the way. The HUD does not report objectives, messages or threat levels; a scream is the only warning of a horde.

## Running

```
dotnet build ZombieSurvival.csproj
godot --path .
```

Tests: `godot --headless --path . --run-tests --quit-on-finish`.
