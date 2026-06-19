# SASD Biblical Research Notebook

Local-first Windows desktop application for personal biblical research and spiritual development.

## Build

```powershell
dotnet restore .\Sasd.BiblicalResearchNotebook.sln
dotnet build .\Sasd.BiblicalResearchNotebook.sln --configuration Debug --no-restore
dotnet test .\Sasd.BiblicalResearchNotebook.sln --configuration Debug
.\scripts\run-app.ps1
```

## Architecture v0.3

This codebase follows the architecture v0.3 direction:

- Domain first: spiritual goals, biblical principles, applications and reflections.
- Study references and sources are connected through explicit connection classes.
- Local-first JSON workspace storage under `%LocalAppData%\SASD-GmbH\BiblicalResearchNotebook`.
- No cloud sync, telemetry or copied protected WOL/JW Library content.
- WPF uses ViewModels and a small manual composition root.

## Safe data handling

The application stores user-entered content locally. Seed data contains only own placeholder notes and links, not copied protected publication content.

## Existing repository cleanup

If you apply this over an existing local repository, run `scripts/apply-architecture-v0.3-clean.ps1`. It removes stale `src` and `tests` directories before copying the v0.3 architecture code.
