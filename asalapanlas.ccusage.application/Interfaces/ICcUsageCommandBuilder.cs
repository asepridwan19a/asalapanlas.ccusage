using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Interfaces
{
    /// <summary>Builds the ccusage daily command from the UI date range and the external configuration.</summary>
    public interface ICcUsageCommandBuilder
    {
        ProcessRequest Build(UsageScanRequest request, CcUsageSettings settings, string workingDirectory);
    }
}
