using System.Text.Json.Serialization;

namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>One entry of a day's "agents" array (from --by-agent). Holds the model rows used by that agent.</summary>
    public sealed record AgentBreakdown
    {
        [JsonPropertyName("agent")]
        public string? Agent { get; init; }

        [JsonPropertyName("inputTokens")]
        public long? InputTokens { get; init; }

        [JsonPropertyName("outputTokens")]
        public long? OutputTokens { get; init; }

        [JsonPropertyName("cacheCreationTokens")]
        public long? CacheCreationTokens { get; init; }

        [JsonPropertyName("cacheReadTokens")]
        public long? CacheReadTokens { get; init; }

        [JsonPropertyName("totalCost")]
        public double? TotalCost { get; init; }

        [JsonPropertyName("modelBreakdowns")]
        public IReadOnlyList<ModelBreakdown>? ModelBreakdowns { get; init; }
    }
}
