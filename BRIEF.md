# BRIEF.md — choreo-browser-cli

Project-specific ground truth. The general conventions live in [AGENTS.md](AGENTS.md) (synced
from the grdev standard, never edited here); everything that makes *this* project different
lives below.

## Overview

`choreo-browser-cli` choreographs a real browser with Playwright from line-based **`.cbs`
playlist scripts**. A playlist is a sequence of high-level commands, resolved by
command *providers*, executed against a Playwright `Page`, and recorded to video. The
original purpose is producing repeatable Grafana walkthroughs (add a data source, build a
dashboard) for demos and documentation.

It is an **early prototype**: `Program.cs` still drives hardcoded scenarios, and the `.cbs`
runner is not yet wired to a file argument.

## Build & run

```powershell
dotnet build .\choreo-browser-cli.slnx
dotnet run --project .\src\ChoreoBrowser\ChoreoBrowser.csproj -- version
```

Playwright needs its browsers installed once (downloads Chromium et al.):

```powershell
pwsh .\src\ChoreoBrowser\bin\Debug\net9.0\playwright.ps1 install
```

There is no test suite yet.

### Authoring playlists — recording with Playwright codegen

Capture selectors and actions against a live target, emitting C#, then distil the result into
`.cbs` commands:

```powershell
playwright codegen http://localhost:3000/dashboards --target=csharp
```

*(This note was previously the entire contents of `src/ChoreoBrowser/README.md`.)*

## Layout

Standard grdev layout. Project-specific folders under `src/ChoreoBrowser`:

| Path | Holds |
|---|---|
| `Commands/` | The command model, parser, processor, and the `ICommandProvider` contract |
| `Commands/Providers/` | Command providers — `BrowserCommandProvider` (generic `page.*`) and `GrafanaCommandProvider` (Grafana verbs) |
| `drivers/` | Higher-level page drivers (e.g. `GrafanaDriver`) |
| `playlists/` | Built-in scripted playlists |
| `*.cbs` | Choreo Browser Script files — the line-based playlists |

## Stack

| Choice | Detail |
|---|---|
| Runtime | .NET 9, console `Exe` |
| Browser automation | `Microsoft.Playwright` |
| Distribution | .NET global tool — `PackAsTool`, command `choreo-browser` |

## Never

- **Never commit `D:\...` absolute paths as runtime defaults.** The prototype currently
  hardcodes `D:\grdev\playwright\videos` for video output — this must become configurable
  before it ships.
- **Never let the `version` command depend on the browser stack.** It must read
  `ProductionVersion.json` and return without touching Playwright.

## Decisions

- **2026-08-14** — Adopted the grdev standard: renamed repo `ChoreoBrowser` →
  `choreo-browser-cli`, `PackageId` `grdev.choreo-browser-cli`, tool command `choreo-browser`.
- **2026-08-14** — Version is computed by Nerdbank.GitVersioning from `version.json`; a
  build-time MSBuild target writes `ProductionVersion.json` beside the assembly, and the
  `version` command reads it.
- **2026-08-14** — `dotnet pack` embeds `ProductionVersion.json` at
  `tools/net9.0/any/` beside the assembly, so the packed global tool's `version` command
  resolves it (verified).
- **2026-08-14** — GitHub repository still named `ChoreoBrowser`; rename to
  `choreo-browser-cli` pending (see AGENTS.md → Naming).
