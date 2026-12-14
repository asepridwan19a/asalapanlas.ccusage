using System.Text.Json.Serialization;

namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Root object of <c>ccusage daily --json</c>. The "totals" object is not used: totals are recalculated from the rows.</summary>
    public sealed record UsageReport
    {
        [JsonPropertyName("daily")]
        public IReadOnlyList<DailyUsage>? Daily { get; init; }
    }
}
