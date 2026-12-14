namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Settings plus an optional warning, for example when the config file is missing or malformed and defaults were used.</summary>
    public sealed record ConfigLoadResult(CcUsageSettings Settings, string? Warning);
}
