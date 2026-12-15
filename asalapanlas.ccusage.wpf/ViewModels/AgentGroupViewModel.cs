using System.Collections.ObjectModel;
using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Asalapanlas.CcUsage.Wpf.ViewModels;

/// <summary>Level 2 of the tree: one agent under a day, with its visible model rows. Expandable.</summary>
public sealed partial class AgentGroupViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    private UsageSummary _summary = UsageSummary.Empty;

    public AgentGroupViewModel(string agent)
    {
        Agent = agent;
    }

    public string Agent { get; }

    public string Marker => IsExpanded ? "▼" : "▶";

    public ObservableCollection<ModelRowViewModel> Models { get; } = new();

    /// <summary>Raised when IsExpanded changes, so the owner can rebuild the flat row list.</summary>
    public event EventHandler? ExpandedChanged;

    /// <summary>Replaces the visible model rows and the summary with the result of the current filters.</summary>
    public void Refresh(FilteredAgent filtered, IReadOnlyList<string> modelGroups)
    {
        Models.Clear();
        foreach (var model in filtered.Models)
        {
            Models.Add(new ModelRowViewModel(model, modelGroups));
        }

        Summary = UsageSummaryCalculator.ForAgent(filtered);
    }

    [RelayCommand]
    private void Toggle() => IsExpanded = !IsExpanded;

    partial void OnIsExpandedChanged(bool value)
    {
        OnPropertyChanged(nameof(Marker));
        ExpandedChanged?.Invoke(this, EventArgs.Empty);
    }
}
