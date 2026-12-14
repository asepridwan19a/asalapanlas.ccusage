---
name: fix-bug
description: "Fix a bug test-first: locate the cause, reproduce with a failing test, make a minimal fix, verify."
disable-model-invocation: true
---
Bug: the symptom, error, or steps the user gave with the command.

1. **Locate** - find the owning project from the symptom (WPF view or view model, infrastructure service, application logic, shared model). Search by symbol, not by scanning folders.
2. **Root cause** - read the code path end to end and name the exact cause (file + symbol) before editing. If evidence is missing, ask for the one item that decides it.
3. **Reproduce** - add a focused xUnit test in `asalapanlas.ccusage.tests` that fails for the reported reason. Use temp folders, not real user data.
4. **Fix** - smallest change at the root cause. No unrelated refactors.
5. **Verify** - run `dotnet test asalapanlas.ccusage.tests`. Confirm the new test failed before and passes after.

Reply: cause (1-2 lines), files changed, test result.
