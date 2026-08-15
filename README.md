# choreo-browser-cli

Choreographs browser actions with [Playwright](https://playwright.dev/dotnet/) from simple,
line-based **`.cbs` playlist scripts** — a sequence of high-level commands (e.g.
`Grafana.MainMenu.SelectDataSources`) that drive a real browser and record the run to video.

It began as a tool for producing repeatable Grafana walkthroughs (adding data sources,
building dashboards) without hand-driving the UI each time.

> Status: **early prototype.** The command surface and `.cbs` format are still taking shape.

## Install

```powershell
dotnet tool install --global grdev.choreo-browser-cli
```

## Usage

```powershell
choreo-browser version     # print the running build's identity
```

Running a `.cbs` playlist is the next milestone — see [`specs/`](specs/) for the intended
behaviour and [`BRIEF.md`](BRIEF.md) for how to build and author playlists.
