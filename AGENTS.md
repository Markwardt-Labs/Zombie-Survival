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
- Tests use Chickensoft GoDotTest and Shouldly, compiled in Debug only and wrapped in `#if DEBUG`. Run with `godot --headless --path . --run-tests --quit-on-finish`. Every suite must report a passed count above zero.
- `dotnet build -c ExportRelease` must succeed, since Godot's export build only logs failures.
- For UI-affecting changes run the game under `xvfb-run` on a virtual display, never the real one. Never play sound on a real audio device while testing: pass `--audio-driver Dummy` to every `godot` run (`AudioBuses.SilenceForAutomation` also mutes Master for `--auto` and test runs). `-- --auto=<street|interior|combat|horde|manor|menu|host|client>` runs a scripted scenario and writes screenshots (`--out=<dir>`).

## Verification

- After every change, from the repository root and in order: `dotnet format`; `dotnet build ZombieSurvival.csproj`; `godot --headless --import`; the GoDotTest run above; `dotnet build -c ExportRelease`. Fix whatever fails and leave formatting changes for the user to review.
- Never run git commands that change history or branches. Staging-only actions are fine.
