using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Interfaces
{
    /// <summary>Reads commandcode.ai session logs and returns their usage as daily rows in the ccusage shape.</summary>
    public interface ICommandCodeUsageService
    {
        Task<IReadOnlyList<DailyUsage>> ReadDailyAsync(UsageScanRequest request, CcUsageSettings settings, CancellationToken cancellationToken);
    }
}
