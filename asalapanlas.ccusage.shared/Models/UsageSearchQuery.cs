namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>The simple search text (matched against every column) and the advanced search rows.</summary>
    public sealed record UsageSearchQuery(string SimpleText, IReadOnlyList<SearchCriterion> Advanced)
    {
        public static UsageSearchQuery Empty { get; } = new(string.Empty, []);
    }
}
