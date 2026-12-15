using System.Collections.ObjectModel;
using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Asalapanlas.CcUsage.Wpf.ViewModels;

/// <summary>Level 1 of the tree: one daily record (period), with its visible agent groups.</summary>
public sealed partial class DayGroupViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    private UsageSummary _summary = UsageSummary.Empty;

    public DayGroupViewModel(DailyUsage source)
    {
        Source = source;
    }

    /// <summary>The unmodified record from the JSON. Filters never change it.</summary>
    public DailyUsage Source { get; }

    public string Period => string.IsNullOrWhiteSpace(Source.Period) ? "(no date)" : Source.Period;

    public string Marker => IsExpanded ? "▼" : "▶";

    public ObservableCollection<AgentGroupViewModel> Agents { get; } = new();

    /// <summary>Raised when IsExpanded changes, so the owner can rebuild the flat row list.</summary>
    public event EventHandler? ExpandedChanged;

    /// <summary>Rebuilds the visible agent groups and the day summary. Agent objects are reused so their expanded state survives.</summary>
    public void Refresh(FilteredDay filtered, IReadOnlyList<string> modelGroups)
    {
        var existing = Agents.ToDictionary(a => a.Agent, StringComparer.Ordinal);
        Agents.Clear();
        foreach (var agent in filtered.Agents)
        {
            if (!existing.TryGetValue(agent.Agent, out var group))
            {
                group = new AgentGroupViewModel(agent.Agent);
                group.ExpandedChanged += (s, e) => ExpandedChanged?.Invoke(s, e);
            }

            group.Refresh(agent, modelGroups);
            Agents.Add(group);
        }

        Summary = UsageSummaryCalculator.ForDay(filtered);
    }

    [RelayCommand]
    private void Toggle() => IsExpanded = !IsExpanded;

    partial void OnIsExpandedChanged(bool value)
    {
        OnPropertyChanged(nameof(Marker));
        ExpandedChanged?.Invoke(this, EventArgs.Empty);
    }
}
