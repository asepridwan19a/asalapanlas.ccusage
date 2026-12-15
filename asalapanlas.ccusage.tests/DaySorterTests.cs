using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class DaySorterTests
{
    [Fact]
    public void Sort_NoSort_KeepsDateOrder()
    {
        var days = new[] { Day("2026-12-03", 300), Day("2026-12-01", 100), Day("2026-12-02", 200) };

        var sorted = DaySorter.Sort(days, null, SortDirection.None);

        Assert.Equal(["2026-12-01", "2026-12-02", "2026-12-03"], sorted.Select(d => d.Day.Period));
    }

    [Fact]
    public void Sort_NumericDesc_OrdersDaysByValue()
    {
        var days = new[] { Day("2026-12-01", 100), Day("2026-12-02", 300), Day("2026-12-03", 200) };

        var sorted = DaySorter.Sort(days, SortColumn.Input, SortDirection.Desc);

        Assert.Equal(["2026-12-02", "2026-12-03", "2026-12-01"], sorted.Select(d => d.Day.Period));
    }

    [Fact]
    public void Sort_DateDesc_OrdersDaysNewestFirst()
    {
        var days = new[] { Day("2026-12-01", 100), Day("2026-12-03", 300), Day("2026-12-02", 200) };

        var sorted = DaySorter.Sort(days, SortColumn.Date, SortDirection.Desc);

        Assert.Equal(["2026-12-03", "2026-12-02", "2026-12-01"], sorted.Select(d => d.Day.Period));
    }

    [Fact]
    public void Sort_AgentsAndModels_AreAlphabeticalInsideEachDay()
    {
        var days = new[] { Day("2026-12-01", 100) };

        var sorted = DaySorter.Sort(days, SortColumn.Input, SortDirection.Desc);

        var day = Assert.Single(sorted);
        Assert.Equal(["claude", "copilot"], day.Agents.Select(a => a.Agent));
        Assert.Equal(["a-model", "z-model"], day.Agents[1].Models.Select(m => m.ModelName));
    }

    private static FilteredDay Day(string period, long input)
    {
        var model = new ModelBreakdown { ModelName = "z-model", InputTokens = input };
        var otherModel = new ModelBreakdown { ModelName = "a-model", InputTokens = 0 };
        var source = new DailyUsage { Period = period, ModelBreakdowns = [model] };
        return new FilteredDay(source,
        [
            new FilteredAgent("copilot", null, [model, otherModel]),
            new FilteredAgent("claude", null, []),
        ]);
    }
}
