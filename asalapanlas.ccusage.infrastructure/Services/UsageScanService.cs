using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Infrastructure.Services
{
    /// <summary>Installs ccusage when needed, runs the daily command, and parses its JSON output.</summary>
    public sealed class UsageScanService : IUsageScanService
    {
        private readonly ICcUsageInstaller _installer;
        private readonly ICcUsageCommandBuilder _commandBuilder;
        private readonly IProcessRunner _runner;
        private readonly IUsageReportService _reports;

        public UsageScanService(ICcUsageInstaller installer, ICcUsageCommandBuilder commandBuilder, IProcessRunner runner, IUsageReportService reports)
        {
            _installer = installer;
            _commandBuilder = commandBuilder;
            _runner = runner;
            _reports = reports;
        }

        public async Task<ScanOutcome> RunAsync(UsageScanRequest request, CcUsageSettings settings, IProgress<string>? progress, CancellationToken cancellationToken)
        {
            await _installer.EnsureInstalledAsync(progress, cancellationToken);

            progress?.Report("Running ccusage...");
            var command = _commandBuilder.Build(request, settings, _installer.InstallDirectory);
            var result = await _runner.RunAsync(command, cancellationToken);

            if (result.ExitCode != 0)
            {
                var detail = string.IsNullOrWhiteSpace(result.StandardError) ? "No error output was returned." : result.StandardError.Trim();
                throw new CcUsageCommandException(result.ExitCode, $"ccusage failed (exit code {result.ExitCode}). {detail}");
            }

            return _reports.Parse(result.StandardOutput);
        }
    }
}
