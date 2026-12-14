using System.Text.Json.Serialization;

namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>One nested row of "modelBreakdowns": usage of a single model within a day.</summary>
    public sealed record ModelBreakdown
    {
        [JsonPropertyName("modelName")]
        public string? ModelName { get; init; }

        [JsonPropertyName("inputTokens")]
        public long? InputTokens { get; init; }

        [JsonPropertyName("outputTokens")]
        public long? OutputTokens { get; init; }

        [JsonPropertyName("cacheCreationTokens")]
        public long? CacheCreationTokens { get; init; }

        [JsonPropertyName("cacheReadTokens")]
        public long? CacheReadTokens { get; init; }

        [JsonPropertyName("cost")]
        public double? Cost { get; init; }

        /// <summary>Input + output + cache creation + cache read. Matches the totalTokens definition in the sample output.</summary>
        [JsonIgnore]
        public long TotalTokens => (InputTokens ?? 0) + (OutputTokens ?? 0) + (CacheCreationTokens ?? 0) + (CacheReadTokens ?? 0);
    }
}
