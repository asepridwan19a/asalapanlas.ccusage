using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Interfaces
{
    /// <summary>Runs ccusage for a date range and returns the parsed result with its raw JSON.</summary>
    public interface IUsageScanService
    {
        Task<ScanOutcome> RunAsync(UsageScanRequest request, CcUsageSettings settings, IProgress<string>? progress, CancellationToken cancellationToken);
    }
}
