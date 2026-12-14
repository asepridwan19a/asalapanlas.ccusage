using System.Text.Json.Serialization;

namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>One entry of the "daily" array from <c>ccusage daily --json</c>. Numbers are nullable because the CLI may omit them.</summary>
    public sealed record DailyUsage
    {
        [JsonPropertyName("agent")]
        public string? Agent { get; init; }

        [JsonPropertyName("period")]
        public string? Period { get; init; }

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

        [JsonPropertyName("modelsUsed")]
        public IReadOnlyList<string>? ModelsUsed { get; init; }

        [JsonPropertyName("metadata")]
        public DailyMetadata? Metadata { get; init; }

        [JsonPropertyName("modelBreakdowns")]
        public IReadOnlyList<ModelBreakdown>? ModelBreakdowns { get; init; }

        /// <summary>Per-agent breakdown, present only when ccusage runs with --by-agent. Each agent has its own model rows.</summary>
        [JsonPropertyName("agents")]
        public IReadOnlyList<AgentBreakdown>? Agents { get; init; }

        /// <summary>Agent names of the day: metadata.agents when present, otherwise the top-level agent value.</summary>
        [JsonIgnore]
        public IReadOnlyList<string> AgentNames
        {
            get
            {
                if (Metadata?.Agents is { Count: > 0 } agents)
                {
                    return agents;
                }

                return Agent is null ? [] : [Agent];
            }
        }
    }
}
