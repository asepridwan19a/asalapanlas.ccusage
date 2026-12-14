namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Inclusive date range chosen in the UI. Both values are required and Since must not be later than Until.</summary>
    public sealed record UsageScanRequest(DateOnly Since, DateOnly Until);
}
