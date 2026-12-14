using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class UsageSummaryCalculatorTests
{
    [Fact]
    public void Calculate_EmptyDataset_ReturnsZeroTotals()
    {
        var summary = UsageSummaryCalculator.Calculate([]);

        Assert.Equal(0, summary.Days);
        Assert.Equal(0, summary.TotalTokens);
        Assert.Equal(0, summary.Cost);
    }

    [Fact]
    public void ForDay_WithBreakdown_SumsVisibleRowsNotDayTotals()
    {
        var day = new DailyUsage
        {
            InputTokens = 999,
            TotalCost = 99,
            ModelBreakdowns =
            [
                new ModelBreakdown { InputTokens = 10, OutputTokens = 1, CacheCreationTokens = 2, CacheReadTokens = 3, Cost = 0.5 }
            ]
        };

        var agent = new FilteredAgent("all", null, day.ModelBreakdowns!);
        var summary = UsageSummaryCalculator.ForDay(new FilteredDay(day, [agent]));

        Assert.Equal(10, summary.InputTokens);
        Assert.Equal(16, summary.TotalTokens);
        Assert.Equal(0.5, summary.Cost);
    }

    [Fact]
    public void ForDay_WithoutBreakdown_UsesDayTotals()
    {
        var day = new DailyUsage { InputTokens = 100, OutputTokens = 20, TotalCost = 1.25 };

        var agent = new FilteredAgent("all", null, []);
        var summary = UsageSummaryCalculator.ForDay(new FilteredDay(day, [agent]));

        Assert.Equal(100, summary.InputTokens);
        Assert.Equal(1.25, summary.Cost);
    }

    [Fact]
    public void ForDay_NullNumbers_CountAsZero()
    {
        var day = new DailyUsage { ModelBreakdowns = [new ModelBreakdown { ModelName = "x" }] };

        var agent = new FilteredAgent("all", null, day.ModelBreakdowns!);
        var summary = UsageSummaryCalculator.ForDay(new FilteredDay(day, [agent]));

        Assert.Equal(0, summary.TotalTokens);
        Assert.Equal(0, summary.Cost);
    }

    [Fact]
    public void Calculate_MultipleDays_AddsEveryVisibleDay()
    {
        var first = new FilteredDay(new DailyUsage { InputTokens = 1 }, [new FilteredAgent("all", null, [])]);
        var second = new FilteredDay(new DailyUsage { InputTokens = 2 }, [new FilteredAgent("all", null, [])]);

        var summary = UsageSummaryCalculator.Calculate([first, second]);

        Assert.Equal(2, summary.Days);
        Assert.Equal(3, summary.InputTokens);
    }
}
