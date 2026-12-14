namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Flat view of one model row for searching: its day, agent, and the numbers shown in the table.
    /// Numeric fields are doubles so comparison operators work; text matching uses the same values as the table.
    /// </summary>
    public sealed record UsageSearchRow(
        string Period,
        string Agent,
        string ModelName,
        double InputTokens,
        double OutputTokens,
        double CacheCreationTokens,
        double CacheReadTokens,
        double TotalTokens,
        double Cost);
}
