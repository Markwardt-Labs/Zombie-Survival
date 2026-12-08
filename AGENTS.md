# AGENTS.md

## Documentation

- Keep this file condensed: when a rule changes, re-review the whole file and merge overlapping bullets.
- Keep `Docs/` in sync with code. Docs describe current behavior only, briefly, with no "See also" sections and no tables of types. Component design docs live in `Docs/Components/`, one per component.

## Coding

- C# only, latest language features. File-scoped namespaces, a single `Source/Using.cs` with all global usings, no `using` in individual files.
- No `var`; use explicit types and target-typed `new()`. Always use braces. `sealed` on classes not built for inheritance. No `const` (use `static readonly`) except where C# requires it.
- No underscore field prefix. PascalCase members and types, camelCase locals, parameters and private fields. `.editorconfig` enforces this.
- Do not use the em dash character anywhere.
- Comments only for non-obvious why. XML summaries on public types and members.
- `packages.lock.json` is committed; run `dotnet restore` after changing a package and update `THIRD-PARTY-NOTICES.txt`.

## Godot

- Godot 4.7 mono, GL Compatibility renderer, 640x360 canvas. All art is generated at run time through `PixelCanvas`, so there are no binary art assets.
- Generate `.uid` sidecars with `godot --headless -e --quit`, and move or delete them with their file. `Scripts/` is excluded by `Scripts/.gdignore`.
- `.godot/` is gitignored; a headless launch needs `godot --headless --import` first.
- Tests use Chickensoft GoDotTest and Shouldly, compiled in Debug only (the csproj drops `Tests/` and the test packages from other configurations, so test files have no `#if DEBUG`). Run with `godot --headless --path . --run-tests --quit-on-finish`; `--run-tests=A,B` runs several suites in one process. Every suite must report a passed count above zero.
- `dotnet build -c ExportRelease` must succeed, since Godot's export build only logs failures.
- For UI-affecting changes run the game under `xvfb-run` on a virtual display, never the real one. Never play sound on a real audio device while testing: pass `--audio-driver Dummy` to every `godot` run (`AudioBuses.SilenceForAutomation` also mutes Master for `--auto` and test runs). `-- --auto=<name>` runs a scripted scenario (every case of `AutoPilot.Run` in `Source/Debug/AutoPilot.cs`; common ones: `screens` (`--part=load|fade|character|keys`, frame by frame loading, door fade, character form, key list), `startup`, `menu`, `street`, `interior`, `combat`, `horde`, `manor`, `doors`, `uiscale`, `host`, `client`, `colliders`, `bodywalk`, `moveinto`, `roofs`, `streetends`, `roomsight`, `prompts`, `talk`, `places`, `visualtour`, `streetsweep` (every street at `--per=N` x positions, `--hour`, `--district=Name`, `--first`, `--every`; prints facades above the building line and frame time per shot), `fifth` (round 5 content with assertions: prowler and sludge, dog commands, the five new job kinds with markers, street finds, events, skills, forge and loom recipes, arrow recovery; prints `fifth: ok` or `fifth: FAIL` lines and a total), `wounds` (bare zombie figures at falling health, every clip, both facings), `bugsfigures` (every zombie build in every clip with wounds), `bugs` (`--part=critters|styles|scrolls`: street animals by day and night, one building per facade style at street level (`--type=Name` for a building type), journal scroll areas), `coop` (debug remote players with name plates, day and night), `varietygallery`, which takes `--part=street|interior|zombies|people|walls|ground|places|hostiles|roofs`) and writes screenshots (`--out=<dir>`); `--uiscale=100|125|150` sets the interface size for any scenario; `--debug-blockers` draws blockers over the zone views. `visualtour` teleports to streets, tunnels, the manor, every room type, partitions, stairs, roofs, actors and lighting for a visual audit (`--only=streets,tunnels,yard,rooms,partitions,stairs,actors,light,facades,ui,lists,marker,aspect,dialogue,night,effects,weather,seams,animations,weapons`, interiors lit bright unless `--dim`; the opt in groups `loops` (every ambient loop kind: animates, pace, hidden when far, with checks), `skysmoke`, `nightfigures` (23:00 player, zombies, remote players), `buildings` (ground and top floor of every building type and facade style on contact sheets `sheet_NN.png`), `dogs` (each command) and `places` (outside and inside every special place) only run when named, `varietygallery --part=lookclips|zombieclips` shows every clip of looks and zombies; the clock is frozen, `--resolution WxH` tries other window shapes, and `TOUR FAIL` lines report panels or cameras outside the window and facades taller than the zone shows). `--dump` on `basepanel` and `gamemenu` prints the size and minimum size of every box and scroll under the interface, to find what widens a panel.

## Verification

- Keep verification light. After a change run only `dotnet run --file Scripts/Check.cs` (builds, imports, runs just the test classes covering the changed files per `Scripts/TestMap.txt`; `--tests A,B` overrides, `--slow` lists slow tests; it puts `packages.lock.json` back as it was, since the Debug and ExportRelease builds rewrite it with and without the test packages), and look at one scenario screenshot (`dotnet run --file Scripts/Shoot.cs -- <scenario>`) only when the change is visual. Do not run all scenarios, repeated test passes or soak and two-peer runs unless asked.
- The full run (`dotnet run --file Scripts/Check.cs -- --full`: format, every test, ExportRelease) only when the user asks for it. Helper agents never run it and never run `dotnet format`.
- Keep tests fast (under 3 s each): share cities through `TestCities.Get(seed)` with the seeds 4, 15 and 12345 instead of `CityMap.Generate`, generating directly only for tests that change the city or check that generation repeats.
- Never run git commands that change history or branches. Staging-only actions are fine.
