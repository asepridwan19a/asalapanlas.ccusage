---
name: review
description: "Review uncommitted changes for bugs, security, and missing tests."
disable-model-invocation: true
---
Review `git --no-pager diff` and `git --no-pager diff --staged`. Report only real issues, highest severity first:

1. Data safety: writes that overwrite the saved JSON without warning; command injection through config or dates.
2. Logic bugs: null/empty input, wrong totals or filter results, cancellation not honored, stale process left running.
3. Performance: blocking calls on the UI thread, unnecessary re-parsing of large JSON.
4. Rule violations in `.github/copilot-instructions.md` and `.github/instructions/csharp.instructions.md`.
5. Missing tests for changed logic.

Format: `severity | file:line | issue | fix`. Then offer to apply fixes. No praise, no restating code.
