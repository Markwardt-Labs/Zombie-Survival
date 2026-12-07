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
- Tests use Chickensoft GoDotTest and Shouldly, compiled in Debug only and wrapped in `#if DEBUG`. Run with `godot --headless --path . --run-tests --quit-on-finish`; `--run-tests=A,B` runs several suites in one process. Every suite must report a passed count above zero.
- `dotnet build -c ExportRelease` must succeed, since Godot's export build only logs failures.
- For UI-affecting changes run the game under `xvfb-run` on a virtual display, never the real one. Never play sound on a real audio device while testing: pass `--audio-driver Dummy` to every `godot` run (`AudioBuses.SilenceForAutomation` also mutes Master for `--auto` and test runs). `-- --auto=<street|interior|combat|horde|manor|menu|host|client>` runs a scripted scenario and writes screenshots (`--out=<dir>`).

## Verification

- Fast loop after every change: `dotnet run --file Scripts/Check.cs`. It builds, imports, runs only the test classes that cover the changed files (`Scripts/TestMap.txt`; `--tests A,B` overrides, `--slow` lists the slowest tests, `--format` also formats the changed files) and checks for em dashes. Run only the AutoPilot scenario of the area you changed with `dotnet run --file Scripts/Shoot.cs -- <scenario>` (virtual display, no real audio, 10 to 60 s each), never a batch of all scenarios.
- Full verification once, when handing a task back or after changes to `Source/World`, `Source/Core` or `Source/Game`: `dotnet run --file Scripts/Check.cs -- --full` (dotnet format, build, import, every test, ExportRelease). Fix whatever fails and leave formatting changes for the user to review. Helper agents use the fast loop only and never run the full suite or `dotnet format`.
- Keep the suite fast (about 2.5 minutes in total, under 3 s per test): share cities through `TestCities.Get(seed)` with the seeds 4, 15 and 12345 instead of `CityMap.Generate` (a new seed costs about 1.6 s), generating directly only for tests that change the city or check that generation repeats. Cut or sample any test that needs more.
- Never run git commands that change history or branches. Staging-only actions are fine.
