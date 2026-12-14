using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Wpf.ViewModels;

/// <summary>Level 3 of the tree: one model row under a day. Leaf node, no expand state.</summary>
public sealed class ModelRowViewModel
{
    public ModelRowViewModel(ModelBreakdown model)
    {
        Model = model;
    }

    public ModelBreakdown Model { get; }

    public string ModelName => string.IsNullOrWhiteSpace(Model.ModelName) ? "(unknown model)" : Model.ModelName;

    public long InputTokens => Model.InputTokens ?? 0;

    public long OutputTokens => Model.OutputTokens ?? 0;

    public long CacheCreationTokens => Model.CacheCreationTokens ?? 0;

    public long CacheReadTokens => Model.CacheReadTokens ?? 0;

    public long TotalTokens => Model.TotalTokens;

    public double Cost => Model.Cost ?? 0;
}
