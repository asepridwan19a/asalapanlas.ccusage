using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Infrastructure.Services
{
    /// <summary>
    /// Installs ccusage into an app-owned folder, not globally, so the user's global npm packages are not changed.
    /// The package is installed only when it is missing.
    /// </summary>
    public sealed class CcUsageInstaller : ICcUsageInstaller
    {
        private const string PackageName = "ccusage";
        private readonly IProcessRunner _runner;

        public CcUsageInstaller(IProcessRunner runner, string installDirectory)
        {
            _runner = runner;
            InstallDirectory = installDirectory;
        }

        /// <summary>Default location: %LOCALAPPDATA%\asalapanlas.ccusage\tools. Delete this folder to force a fresh install.</summary>
        public static string DefaultInstallDirectory
            => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "asalapanlas.ccusage", "tools");

        public string InstallDirectory { get; }

        public bool IsInstalled()
            => File.Exists(Path.Combine(InstallDirectory, "node_modules", PackageName, "package.json"));

        public async Task EnsureInstalledAsync(IProgress<string>? progress, CancellationToken cancellationToken)
        {
            if (IsInstalled())
            {
                return;
            }

            progress?.Report("Checking Node.js and npm...");
            await EnsureNpmAvailableAsync(cancellationToken);

            progress?.Report("Installing ccusage (first run only)...");
            Directory.CreateDirectory(InstallDirectory);

            var request = new ProcessRequest(
                "cmd.exe",
                ["/c", "npm", "install", PackageName, "--prefix", InstallDirectory, "--no-audit", "--no-fund"],
                InstallDirectory,
                new Dictionary<string, string>());

            var result = await _runner.RunAsync(request, cancellationToken);
            if (result.ExitCode != 0)
            {
                throw new CcUsageCommandException(result.ExitCode, $"Failed to install ccusage (exit code {result.ExitCode}). {LastLine(result.StandardError)}");
            }

            if (!IsInstalled())
            {
                throw new CcUsageException("ccusage installation finished, but the package was not found in the install folder.");
            }
        }

        private async Task EnsureNpmAvailableAsync(CancellationToken cancellationToken)
        {
            var request = new ProcessRequest("cmd.exe", ["/c", "npm", "--version"], Path.GetTempPath(), new Dictionary<string, string>());
            var result = await _runner.RunAsync(request, cancellationToken);
            if (result.ExitCode != 0)
            {
                throw new CcUsageException("Node.js and npm were not found. Install Node.js from https://nodejs.org, then restart the app.");
            }
        }

        private static string LastLine(string text)
        {
            var lines = text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
            return lines.Length == 0 ? "No error output was returned." : lines[^1].Trim();
        }
    }
}
