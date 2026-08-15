# Spec: Playlist choreography

How the product turns a `.cbs` playlist into a recorded browser run. Present tense describes
shipped behaviour; **`[not-yet-implemented]`** marks a planned target the prototype does not
yet meet.

## Playlists (`.cbs`)

A **playlist** is a plain-text file of one command per line. A command is a dotted verb
optionally followed by indented argument lines:

```
Grafana.DataSources.Add
Grafana.DataSource.SetUrl http://localhost:9090
Grafana.DataSource.SaveAndTest
```

- A non-indented line begins a new command; its trailing text is an inline argument.
- An indented line supplies a further argument to the command above it.
- A line beginning with `//` is a comment and is ignored.

The parser turns these lines into an ordered list of commands, each with a name and its
arguments.

## Command providers

Each command is resolved by a **provider** that knows a family of verbs:

| Provider | Namespace | Handles |
|---|---|---|
| Browser | `page.*` | Generic Playwright actions — `page.goto`, `page.click`, `page.fill` |
| Grafana | `Grafana.*` | Grafana workflows — menus, data sources, dashboards, visualizations |

The processor walks the command list in order and dispatches each command to the first
provider that recognises its name. A command no provider recognises is a run-time error that
stops the playlist. *(Providers are matched in registration order.)*

## Execution and recording

Running a playlist opens a Chromium browser via Playwright, executes each command against a
single page, and records the session to a video file.

- The run is **headed** (a visible browser), so it can be watched and captured.
- The browser viewport and the recording share one resolution.
- On completion the video is finalized and named for the run.

## Running a playlist from a file — `[not-yet-implemented]`

The target entry point is `choreo-browser run <playlist.cbs>`, which reads the named file,
parses it, and executes it. The prototype instead runs scenarios hardcoded in `Program.cs`;
the file-driven runner is the next milestone.

## Configurable output — `[not-yet-implemented]`

The video output directory is a run option and defaults to a per-user location. The prototype
currently hardcodes an absolute path.

## Version identity

`choreo-browser version` prints the running build's identity — version, commit subject,
commit SHA, and build time — read from the `ProductionVersion.json` that ships beside the
tool. This command never launches a browser.
