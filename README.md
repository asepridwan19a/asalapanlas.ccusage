# ASalapanlas CcUsage

A Windows WPF app that runs `ccusage daily` for a date range, shows the daily usage as summary cards and an expandable Day > Model tree, and saves or reloads the raw JSON result.

## Features

- Start Date and End Date pickers. Defaults to the first day of the current month through today.
- View runs `npx ccusage daily --since --until --timezone --offline --breakdown --json` with `COLUMNS` set.
- Installs `ccusage` into an app-owned folder on the first run only. It does not change global npm packages.
- Cancel stops the install or view and its process tree.
- Summary cards: Days, Total Tokens, Input Tokens, Output Tokens, Total Cost (USD).
- Expandable Day > Model tree that keeps the JSON hierarchy. Expand All and Collapse All.
- Independent Agent and Model filters, each in Include or Exclude mode.
- Load Previous Result reads a saved JSON file without running ccusage.
- Light and dark themes.

## Technology stack

- .NET 10, WPF, CommunityToolkit.Mvvm
- xUnit for tests
- Node.js and npm, which provide `npx` and the `ccusage` package

## Project structure

| Project | Responsibility |
|---------|----------------|
| `asalapanlas.ccusage.shared` | Models and DTOs for the JSON, configuration, filters, and process requests |
| `asalapanlas.ccusage.application` | Interfaces, errors, and pure filter and summary logic |
| `asalapanlas.ccusage.infrastructure` | Process runner, ccusage installer, config loader, command builder, JSON file I/O |
| `asalapanlas.ccusage.wpf` | WPF app: MVVM view models, views, theme and dialog services |
| `asalapanlas.ccusage.tests` | xUnit tests |

Dependencies point inward: Shared <- Application <- Infrastructure <- WPF.

## Prerequisites

- Windows 10 or later
- .NET 10 SDK
- Node.js (includes npm and npx). Verify with `node -v` and `npm -v`.

## Installation

```powershell
git clone https://github.com/asepridwan19a/asalapanlas.ccusage.git
cd asalapanlas.ccusage
dotnet restore asalapanlas.ccusage.slnx
dotnet build asalapanlas.ccusage.slnx --configuration Release
```

## Configuration

Settings are in `ccusage.config.json`, copied next to the app executable. Edit the file in the output folder, then click View. No rebuild is needed.

```json
{
  "columns": 300,
  "timezone": "Asia/Jakarta",
  "offline": true,
  "breakdown": true,
  "extraArguments": [],
  "commandCode": {
    "enabled": true,
    "projectsPath": ""
  }
}
```

| Key | Default | Meaning |
|-----|---------|---------|
| `columns` | 300 | Sets the `COLUMNS` environment variable (20 to 1000). |
| `timezone` | `Asia/Jakarta` | IANA time zone name passed as `--timezone`. |
| `offline` | `true` | Adds `--offline` when true. |
| `breakdown` | `true` | Adds `--breakdown` when true. |
| `byAgent` | `true` | Adds `--by-agent` so each day lists its agents and their models. |
| `extraArguments` | `[]` | Extra ccusage options, one token each, such as `"--mode=calculate"`. |
| `commandCode.enabled` | `true` | When true, commandcode.ai logs are read and merged into the result under the `Command Code` agent. When false, they are not read. |
| `commandCode.projectsPath` | `""` | Folder with the commandcode.ai project logs. Empty uses `%USERPROFILE%\.commandcode\projects`. |

Rules:

- A missing file uses the defaults. A warning is shown in the status bar, and the view then replaces that status text.
- Malformed JSON or an invalid value stops the view with a message. The command is not run.
- `--since`, `--until`, `--timezone`, `--offline`, `--breakdown`, and `--json` cannot appear in `extraArguments`. The app sets them.
- The date range is never read from this file. It comes from the UI.

Example: add a flag for a future ccusage version.

```json
{
  "columns": 300,
  "timezone": "UTC",
  "offline": true,
  "breakdown": true,
  "extraArguments": ["--mode=calculate"]
}
```

## Running the app

From Visual Studio or the command line:

```powershell
dotnet run --project asalapanlas.ccusage.wpf
```

## Selecting the date range

1. Choose **Start Date** and **End Date** in the View panel.
2. Start Date must not be later than End Date. The View button stays disabled until the range is valid.
3. Changing the dates does not require a restart.

## Viewing usage data

1. Select the date range.
2. To save the result, tick **Save Result** and check the **Output JSON File** path. Click **Browse...** to change it. The default is `ccusage-daily_<timestamp>.json` in Documents. The output row is hidden when **Save Result** is off, and nothing is written.
3. Click **View**. The status bar shows install and run progress.
4. If **Save Result** is on, the raw JSON is saved to the output file. Then the cards and tree are filled.
5. Click **Cancel** to stop an install or view. The process tree is terminated.
6. **Reset** restores the default dates, output path, and filters, clears the sort and search, then clears the results.

Only one view runs at a time. View, Cancel, Reset, and Load Previous are disabled while a view is running, except Cancel.

## Loading a previous result

Click **Load Previous Result** and select a saved JSON file. ccusage is not run. The file must contain a `daily` array. An invalid file shows an error and the current view is left as is.

## Summary cards

All cards use the **visible** rows, after the filters. Each card is the sum of the visible model rows for each day. A day without model rows uses its own day totals. Missing numbers count as zero.

| Card | Calculation |
|------|-------------|
| Days | Number of visible day rows. |
| Total Tokens | Sum of `inputTokens + outputTokens + cacheCreationTokens + cacheReadTokens` over visible rows. |
| Input Tokens | Sum of `inputTokens` only. Cache tokens are included in Total Tokens, not here. |
| Output Tokens | Sum of `outputTokens`. |
| Total Cost (USD) | Sum of `cost` over visible model rows. |

## Expandable table

The table follows the JSON hierarchy: **Date > Agent > Model**. Columns: Input, Output, Cache Create, Cache Read, Total Tokens, and Cost (USD).

- **Day** (`daily[]`, shown by `period`). Shows the day's visible token and cost totals.
- **Agent** (`agents[]` from `--by-agent`) under each day. Shown with the CLI name, for example "Claude" or "GitHub Copilot CLI". Expand it to see only that agent's models.
- **Model** (`modelBreakdowns[]`, shown by `modelName`) under each agent. The full model name is shown without trimming.

Click a row to expand or collapse it. **Expand All** and **Collapse All** change every day and agent at once. Collapsing a day hides its agents.

Day rows use the header color of the theme. Agent and model rows use the normal text color.

If the JSON has no per-agent data, the model rows sit under one agent group that lists the day's agents, because the app cannot split them.

## Search and advanced search

Search has two parts. They can be used alone or together.

**Simple search** is the single text box in the results toolbar. It matches the text, case-insensitive, against every column: date, agent, model, input, output, cache create, cache read, total tokens, and cost. Cost matches its two-decimal form, for example `4.39`.

**Advanced search** opens with the **Advanced Search** button. The panel starts with one row. Each row has:

- a field: date, agent, model, input, output, cache create, cache read, total tokens, or cost
- an operator: include, exclude, less than, less than or equal, greater than, greater than or equal, or equal
- a value
- an AND or OR connector, shown from the second row on

Use **+** to add a row and **-** to remove the last row. One row always stays.

Operator rules:

- Include and Exclude match text in the field, case-insensitive.
- The comparison operators compare numbers. On a text field (date, agent, model) they never match.
- An empty value does not restrict the result.

How the rows combine:

| Used | Rule |
|------|------|
| Simple text only | `like "text"` in any column |
| Advanced rows only | `row1 and/or row2 and/or row3` evaluated left to right |
| Both | `like "text" and (row1 and/or row2 and/or row3)` |

Evaluation is left to right with no operator precedence, so `a or b and c` means `(a or b) and c`.

A day and an agent are shown only when at least one of their model rows matches. Search never changes the raw JSON or the saved file. Reset clears both search parts.

## Sorting

Click a column header (Date, Input, Output, Cache Create, Cache Read, Total Tokens, Cost) to sort. Each header has an up and a down arrow. The active arrow is highlighted.

- Click once: ascending. Click again: descending. Click a third time: no sort.
- Only one column is sorted at a time. Clicking another column replaces the previous sort.
- **Date** sorts the days by date.
- A numeric column sorts the **days** by that column's total for the day.
- Agents and models inside each day are always alphabetical, ascending.
- With no sort, days keep their date order.
- Sorting applies after search, so both work on the same result. Reset clears the sort.

## JSON output

The saved file is the raw output of `ccusage daily --json --breakdown`, unchanged. The top-level shape is:

```json
{
  "daily": [
    {
      "agent": "all",
      "period": "2026-12-01",
      "inputTokens": 4207336,
      "outputTokens": 31546,
      "cacheCreationTokens": 8774,
      "cacheReadTokens": 51552,
      "totalTokens": 4299208,
      "totalCost": 2.18381447,
      "metadata": { "agents": ["claude", "copilot"] },
      "modelsUsed": ["..."],
      "modelBreakdowns": [
        {
          "modelName": "...",
          "inputTokens": 4207334,
          "outputTokens": 31381,
          "cacheCreationTokens": 0,
          "cacheReadTokens": 0,
          "cost": 2.1821195
        }
      ]
    }
  ],
  "totals": { "totalCost": 104.23, "totalTokens": 258514188 }
}
```

The app reads `daily` and ignores `totals`. The summary cards are recalculated from the rows, so they match the table.

## Troubleshooting

| Symptom | Fix |
|---------|-----|
| "Node.js and npm were not found" | Install Node.js from https://nodejs.org and restart the app. |
| "Failed to install ccusage" | Check the network connection, then view again. The install is retried. |
| "Config file is not valid JSON" | Fix the JSON syntax in the `ccusage.config.json` next to the executable. |
| "Invalid config ... timezone" | Use an IANA name such as `Asia/Jakarta`. |
| "extraArguments cannot contain ..." | Remove the reserved flag. The app sets it. |
| "Output folder cannot be used" | Choose a folder you can write to. |
| "The file is not a valid ccusage report" | Load a JSON file saved by this app or by `ccusage daily --json`. |

To force a fresh ccusage install, delete `%LOCALAPPDATA%\asalapanlas.ccusage\tools`.

## Running tests

```powershell
dotnet test asalapanlas.ccusage.tests --configuration Release
```

The tests use fakes and temp folders. They do not need ccusage or Node.js installed. The process runner tests start `cmd.exe` and a short `ping`, so they need Windows.

## Agent limitations

The app shows what `ccusage daily` reports, plus the Command Code logs that the app reads itself. It cannot show usage from other tools.

**Supported by ccusage.** ccusage detects a fixed list of coding agents from their local log files. Its help output lists these agents: `claude`, `codex`, `opencode`, `amp`, `droid`, `codebuff`, `hermes`, `pi`, `goose`, `kilo`, `copilot`, `gemini`, `antigravity`, `kimi`, `qwen`, `openclaw`, `grok`, `zcode`, `cline`, and `dsh`.

**Verified in this app.** Only these two were checked against real output:

| Agent id | Shown as | Verified |
|----------|----------|----------|
| `claude` | Claude | Yes, with real data for 2026-12-07 |
| `copilot` | GitHub Copilot CLI | Yes, with real data for 2026-12-07 |

Other agents from the list above are not verified here. They appear with their raw id, such as `opencode`, unless a display name is added to `AgentDisplayNames`.

**Read by the app, not by ccusage.** Command Code is read by the app itself. When `commandCode.enabled` is true, the app reads the `.jsonl` session files in `commandCode.projectsPath` (default `%USERPROFILE%\.commandcode\projects`). It sums the assistant usage per local day and model, using the configured timezone and the UI date range, and shows the rows under the agent **Command Code**. Checkpoint files (`*.checkpoints.jsonl`) and incomplete lines are skipped. Cost comes from `costUsd` in the logs. Command Code is not in the table above, and its output is not checked against ccusage.

**Not supported.** These tools do not appear, because ccusage has no reader for their logs:

- **LM Studio.** Its conversation files in `%USERPROFILE%\.lmstudio\conversations` do not store token usage, so there is nothing to read.

Adding a source outside ccusage would need a separate parser that writes the same JSON shape. That is not implemented.

**Agent detection depends on ccusage.** A ccusage agent is shown only when ccusage finds its logs on this machine. If an agent is used on another machine, its usage is not included. Command Code rows come only from the folder set by `commandCode.projectsPath`.

## Known limitations

- Windows only (WPF).
- The app needs Node.js and npm on the PATH. It does not manage Node.js itself.
- The ccusage package is installed into the app's local tools folder. The version is not pinned; the first install uses the latest `ccusage`.
- The per-agent tree needs `--by-agent`. It is enabled by default with `byAgent: true`. Without it, the model rows sit under one group.
- Model names come from ccusage, or from the Command Code logs for that agent. Two models with the same name in one day are shown as separate rows.
- The Load Previous file must have been produced by ccusage with the `daily` array. Other JSON is rejected.
- Real-data end-to-end testing depends on the machine having `npx ccusage` working. The sample JSON in the tests is a trimmed copy of real output.
