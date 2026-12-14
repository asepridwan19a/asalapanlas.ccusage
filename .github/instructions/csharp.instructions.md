---
description: "C# coding rules for the ccusage projects."
applyTo: "**/*.cs,**/*.xaml"
---
# C# Rules

- Use block-scoped namespaces matching the project name: `Asalapanlas.CcUsage.<Project>.<Folder>`.
- Use `async` and the `Async` suffix for async methods. Pass `CancellationToken` through.
- Do not use `.Result`, `.Wait()`, or `async void` (except event handlers).
- Use `private readonly _camelCase` for private fields.
- Use `sealed` for classes that are not designed for inheritance.
- Use records for DTOs and models in `Shared/Models`. Keep JSON names with `[JsonPropertyName]`.
- Add XML `<summary>` to public types and services. Other comments only for non-obvious "why".
- Do not swallow exceptions silently. Record them as scan errors where the design expects it.
- Use explicit `StringComparer` for name comparisons (names are case-insensitive, hashes are ordinal).
- WPF: use CommunityToolkit.Mvvm (`[ObservableProperty]`, `[RelayCommand]`) and keep code-behind minimal.
- Tests: name them `<Method>_<Condition>_<Expected>`. Use temp folders and clean them up in `Dispose`.
