# Project

Run `dotnet build ZombieSurvival.csproj`, then `godot --path .`. The debug autopilot (`-- --auto=...`) drives scripted scenarios and writes screenshots, used with `xvfb-run` for headless verification.

`--auto=soak` runs about two minutes of everything the game does (every zone, buildings, searches, campaign, survivors, hostiles, events, routes, illness, hordes, raids, the beacon) and saves to the slot `soak-test`; `--auto=soakload` loads that slot and compares it with what was saved. Each stage prints `SOAK problem:` lines and its frame and script time, and `--stages=a,b` runs only some stages. `--auto=netsmokehost --host --port=N` with `--auto=netsmokeclient --join=127.0.0.1 --port=N` runs two peers and prints `NETHOST2` and `NETCLIENT` states that must match.

Modal panels shrink to fit the interface (at least 640x360 units at 100 percent, see `Docs/Components/Settings.md`) when their content is taller than it. The game menu (`Docs/Components/Menu.md`) fits by logical size and scrolls inside its pages.

`--auto=balance` needs no world: it surveys the loot of sample cities, simulates the campaign, the food and the raids and saves `balance.txt` (see `Docs/Components/Balance.md`).
