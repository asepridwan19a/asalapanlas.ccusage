using System.Text.Json.Serialization;

namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Values from <c>ccusage.config.json</c>. The date range is never read from this file. Missing keys keep their defaults.</summary>
    public sealed record CcUsageSettings
    {
        /// <summary>Passed to the child process as the COLUMNS environment variable.</summary>
        [JsonPropertyName("columns")]
        public int Columns { get; init; } = 300;

        [JsonPropertyName("timezone")]
        public string Timezone { get; init; } = "Asia/Jakarta";

        [JsonPropertyName("offline")]
        public bool Offline { get; init; } = true;

        [JsonPropertyName("breakdown")]
        public bool Breakdown { get; init; } = true;

        /// <summary>Adds --by-agent so the JSON has a per-agent breakdown, which the Day &gt; Agent &gt; Model tree needs.</summary>
        [JsonPropertyName("byAgent")]
        public bool ByAgent { get; init; } = true;

        /// <summary>Extra CLI options for future ccusage flags, for example <c>--mode=calculate</c>. Each entry is one token.</summary>
        [JsonPropertyName("extraArguments")]
        public IReadOnlyList<string> ExtraArguments { get; init; } = [];

        /// <summary>Settings for merging commandcode.ai logs into the scan result. Enabled by default.</summary>
        [JsonPropertyName("commandCode")]
        public CommandCodeSettings CommandCode { get; init; } = new();

        /// <summary>Names of model groups, such as "Local AI". Only a model name whose text before the first '/' is listed here is split into group and model for display.</summary>
        [JsonPropertyName("modelGroups")]
        public IReadOnlyList<string> ModelGroups { get; init; } = [];
    }
}
