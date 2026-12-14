namespace Asalapanlas.CcUsage.Application.Interfaces
{
    /// <summary>Makes sure the ccusage package is available in an app-owned folder.</summary>
    public interface ICcUsageInstaller
    {
        /// <summary>Folder that holds the local ccusage install. Commands run with this folder as their working directory.</summary>
        string InstallDirectory { get; }

        /// <summary>Installs ccusage only when it is missing. Throws a CcUsageException when Node.js or npm is unavailable.</summary>
        Task EnsureInstalledAsync(IProgress<string>? progress, CancellationToken cancellationToken);
    }
}
