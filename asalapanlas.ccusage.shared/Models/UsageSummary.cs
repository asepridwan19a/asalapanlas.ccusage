namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Aggregate values for the visible rows. Cost is in USD.</summary>
    public sealed record UsageSummary
    {
        public static UsageSummary Empty { get; } = new();

        public int Days { get; init; }

        public long InputTokens { get; init; }

        public long OutputTokens { get; init; }

        public long CacheCreationTokens { get; init; }

        public long CacheReadTokens { get; init; }

        public long TotalTokens { get; init; }

        public double Cost { get; init; }
    }
}
