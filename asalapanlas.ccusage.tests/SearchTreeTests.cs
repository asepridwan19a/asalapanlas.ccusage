using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class SearchTreeTests
{
    private static readonly DailyUsage Day = new()
    {
        Period = "2026-12-07",
        Agents =
        [
            new AgentBreakdown
            {
                Agent = "claude",
                ModelBreakdowns = [new ModelBreakdown { ModelName = "claude-opus-5-5", OutputTokens = 1579, Cost = 0.35 }]
            },
            new AgentBreakdown
            {
                Agent = "copilot",
                ModelBreakdowns =
                [
                    new ModelBreakdown { ModelName = "Mitrais IPS Gateway/claude-haiku-5-5", OutputTokens = 27871, Cost = 1.49 },
                    new ModelBreakdown { ModelName = "deepseek/deepseek-v4-pro", OutputTokens = 11326, Cost = 0.08 }
                ]
            }
        ]
    };

    [Fact]
    public void Filter_ModelSearch_KeepsOnlyAgentsWithMatchingModels()
    {
        var (day, rows) = SearchTree.Filter(Day, new UsageSearchQuery("deepseek", []));

        var agent = Assert.Single(day!.Agents);
        Assert.Equal("GitHub Copilot CLI", agent.Agent);
        Assert.Single(agent.Models);
        Assert.Single(rows);
    }

    [Fact]
    public void Filter_NoMatch_HidesDay()
    {
        var (day, rows) = SearchTree.Filter(Day, new UsageSearchQuery("zzz", []));

        Assert.Null(day);
        Assert.Empty(rows);
    }

    [Fact]
    public void Filter_EmptyQuery_KeepsEveryAgentAndModel()
    {
        var (day, _) = SearchTree.Filter(Day, UsageSearchQuery.Empty);

        Assert.Equal(2, day!.Agents.Count);
        Assert.Equal(3, day.Agents.Sum(a => a.Models.Count));
    }

    [Fact]
    public void Filter_DoesNotChangeSourceRecord()
    {
        SearchTree.Filter(Day, new UsageSearchQuery("claude", []));

        Assert.Equal(2, Day.Agents!.Count);
        Assert.Equal(2, Day.Agents[1].ModelBreakdowns!.Count);
    }
}
