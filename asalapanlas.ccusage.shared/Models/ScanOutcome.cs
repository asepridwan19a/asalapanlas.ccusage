namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>The raw JSON text as produced by ccusage (or read from a saved file), plus its parsed form.</summary>
    public sealed record ScanOutcome(string RawJson, UsageReport Report);
}
