using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Wpf.ViewModels;

/// <summary>One sortable numeric column in the results header. Direction is None unless this column is active.</summary>
public sealed record SortHeaderItem(string Label, SortColumn Column, SortDirection Direction);
