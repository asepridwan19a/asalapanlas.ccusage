using System.Text.Json.Serialization;

namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>The "metadata" object of a daily record. In breakdown mode the "agent" value is "all" and the real agents are listed here.</summary>
    public sealed record DailyMetadata
    {
        [JsonPropertyName("agents")]
        public IReadOnlyList<string>? Agents { get; init; }
    }
}
