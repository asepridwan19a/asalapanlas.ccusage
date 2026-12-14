# Project Rules - ccusage Viewer

WPF app (.NET 10, Windows) that runs `ccusage daily --json --breakdown` for a date range and shows the usage as cards and an expandable Day > Model tree. It loads and saves the raw JSON.

## Structure

| Project | Role |
|---------|------|
| `asalapanlas.ccusage.shared` | Models and DTOs (`Models/`). No logic. |
| `asalapanlas.ccusage.application` | Interfaces, errors, and pure filter and summary logic (`Interfaces/`, `Services/`). |
| `asalapanlas.ccusage.infrastructure` | Process runner, ccusage installer, config loader, command builder, JSON file I/O (`Services/`). |
| `asalapanlas.ccusage.wpf` | WPF app (MVVM: `ViewModels/`, `Views/`, `Services/`, `Themes/`). |
| `asalapanlas.ccusage.tests` | xUnit tests. |

Dependencies point inward: Shared <- Application <- Infrastructure <- WPF.

## Code Quality

- Follow the rules in `.github/instructions/csharp.instructions.md`.
- Reuse existing services and models; do not duplicate helpers.
- Keep changes small and focused. No dead code or TODO stubs.
- Add or update xUnit tests for changed logic and run them.

## Rules

- Do not put file I/O, process execution, or UI code in `Shared` or `Application`.
- Build command arguments only in `CcUsageCommandBuilder`. Never concatenate a shell string.
- The date range comes from the UI only, never from `ccusage.config.json`.
- Filters never modify the raw JSON or the saved file.
- Do not commit `bin/`, `obj/`, `.vs/`, `TestResults/`, or a machine-specific `ccusage.config.json` with personal values.

## Workflows (skills)

- `/fix-bug`: fix a bug test-first.
- `/review`: review uncommitted changes.
- `/commit`: commit changes with the project message format.

## Meta

- Be brief: show the change, skip restating the task.
