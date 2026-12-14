using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class UsageSearchTests
{
    private static readonly UsageSearchRow Claude = new(
        Period: "2026-12-07", Agent: "Claude", ModelName: "claude-opus-5-5",
        InputTokens: 4, OutputTokens: 1579, CacheCreationTokens: 60887, CacheReadTokens: 59706,
        TotalTokens: 122176, Cost: 0.35);

    private static readonly UsageSearchRow Copilot = new(
        Period: "2026-12-07", Agent: "GitHub Copilot CLI", ModelName: "deepseek/deepseek-v4-flash",
        InputTokens: 15032859, OutputTokens: 371869, CacheCreationTokens: 0, CacheReadTokens: 4625664,
        TotalTokens: 20030392, Cost: 4.39);

    private static UsageSearchQuery Simple(string text) => new(text, []);

    private static UsageSearchQuery Advanced(params SearchCriterion[] rows) => new(string.Empty, rows);

    [Fact]
    public void Matches_EmptyQuery_MatchesEveryRow()
    {
        Assert.True(UsageSearch.Matches(Claude, UsageSearchQuery.Empty));
    }

    [Fact]
    public void Matches_SimpleText_MatchesAnyColumnCaseInsensitively()
    {
        Assert.True(UsageSearch.Matches(Copilot, Simple("COPILOT")));
        Assert.True(UsageSearch.Matches(Claude, Simple("1579")));
        Assert.False(UsageSearch.Matches(Claude, Simple("zzz")));
    }

    [Fact]
    public void Matches_SimpleTextOnCost_MatchesTwoDecimalText()
    {
        Assert.True(UsageSearch.Matches(Copilot, Simple("4.39")));
    }

    [Fact]
    public void Matches_AdvancedIncludeAndExclude_FiltersByAgent()
    {
        var include = Advanced(new SearchCriterion(SearchField.Agent, SearchOperator.Include, "copilot", SearchConnector.And));
        var exclude = Advanced(new SearchCriterion(SearchField.Agent, SearchOperator.Exclude, "copilot", SearchConnector.And));

        Assert.False(UsageSearch.Matches(Claude, include));
        Assert.True(UsageSearch.Matches(Copilot, include));
        Assert.True(UsageSearch.Matches(Claude, exclude));
        Assert.False(UsageSearch.Matches(Copilot, exclude));
    }

    [Fact]
    public void Matches_NumericOperators_CompareValues()
    {
        Assert.True(UsageSearch.Matches(Claude, Advanced(new SearchCriterion(SearchField.Output, SearchOperator.LessThan, "2000", SearchConnector.And))));
        Assert.True(UsageSearch.Matches(Claude, Advanced(new SearchCriterion(SearchField.Output, SearchOperator.LessThanOrEqual, "1579", SearchConnector.And))));
        Assert.False(UsageSearch.Matches(Claude, Advanced(new SearchCriterion(SearchField.Output, SearchOperator.GreaterThan, "1579", SearchConnector.And))));
        Assert.True(UsageSearch.Matches(Claude, Advanced(new SearchCriterion(SearchField.Output, SearchOperator.GreaterThanOrEqual, "1579", SearchConnector.And))));
        Assert.True(UsageSearch.Matches(Claude, Advanced(new SearchCriterion(SearchField.Output, SearchOperator.Equal, "1579", SearchConnector.And))));
    }

    [Fact]
    public void Matches_NumericOperatorOnTextField_DoesNotMatch()
    {
        var query = Advanced(new SearchCriterion(SearchField.Agent, SearchOperator.GreaterThan, "5", SearchConnector.And));

        Assert.False(UsageSearch.Matches(Claude, query));
    }

    [Fact]
    public void Matches_AdvancedOrConnector_MatchesEitherRow()
    {
        var query = Advanced(
            new SearchCriterion(SearchField.Agent, SearchOperator.Include, "claude", SearchConnector.And),
            new SearchCriterion(SearchField.Agent, SearchOperator.Include, "copilot", SearchConnector.Or));

        Assert.True(UsageSearch.Matches(Claude, query));
        Assert.True(UsageSearch.Matches(Copilot, query));
    }

    [Fact]
    public void Matches_AdvancedAndConnector_RequiresBothRows()
    {
        var query = Advanced(
            new SearchCriterion(SearchField.Agent, SearchOperator.Include, "claude", SearchConnector.And),
            new SearchCriterion(SearchField.Model, SearchOperator.Include, "opus", SearchConnector.And));

        Assert.True(UsageSearch.Matches(Claude, query));
        Assert.False(UsageSearch.Matches(Copilot, query));
    }

    [Fact]
    public void Matches_SimpleAndAdvanced_RequiresSimpleAndAdvanced()
    {
        var query = new UsageSearchQuery("opus", [new SearchCriterion(SearchField.Agent, SearchOperator.Include, "claude", SearchConnector.And)]);

        Assert.True(UsageSearch.Matches(Claude, query));
        Assert.False(UsageSearch.Matches(Copilot, query));
    }

    [Fact]
    public void Matches_EmptyAdvancedRow_DoesNotRestrictResult()
    {
        var query = Advanced(new SearchCriterion(SearchField.Agent, SearchOperator.Include, " ", SearchConnector.And));

        Assert.True(UsageSearch.Matches(Copilot, query));
    }
}
