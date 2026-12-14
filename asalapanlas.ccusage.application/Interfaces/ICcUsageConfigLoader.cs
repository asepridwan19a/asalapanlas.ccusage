using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Interfaces
{
    /// <summary>Loads ccusage.config.json. Called on every scan, so edits apply without rebuilding.</summary>
    public interface ICcUsageConfigLoader
    {
        Task<ConfigLoadResult> LoadAsync(string path, CancellationToken cancellationToken);
    }
}
