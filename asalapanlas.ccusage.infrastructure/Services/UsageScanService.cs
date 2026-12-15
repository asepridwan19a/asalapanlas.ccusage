using System.Text.Json;
using System.Text.Json.Serialization;
using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Infrastructure.Services
{
    /// <summary>
    /// Installs ccusage when needed, runs the daily command, and parses its JSON output.
    /// When CommandCode is enabled, its daily rows are merged into the result.
    /// </summary>
    public sealed class UsageScanService : IUsageScanService
    {
        private static readonly JsonSerializerOptions ReportJson = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly ICcUsageInstaller _installer;
        private readonly ICcUsageCommandBuilder _commandBuilder;
        private readonly IProcessRunner _runner;
        private readonly IUsageReportService _reports;
        private readonly ICommandCodeUsageService _commandCode;

        public UsageScanService(ICcUsageInstaller installer, ICcUsageCommandBuilder commandBuilder, IProcessRunner runner, IUsageReportService reports, ICommandCodeUsageService commandCode)
        {
            _installer = installer;
            _commandBuilder = commandBuilder;
            _runner = runner;
            _reports = reports;
            _commandCode = commandCode;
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

            var outcome = _reports.Parse(result.StandardOutput);
            if (!settings.CommandCode.Enabled)
            {
                return outcome;
            }

            progress?.Report("Reading CommandCode logs...");
            var extra = await _commandCode.ReadDailyAsync(request, settings, cancellationToken);
            if (extra.Count == 0)
            {
                return outcome;
            }

            var merged = DailyUsageMerger.Merge(outcome.Report.Daily ?? [], extra);
            var mergedJson = JsonSerializer.Serialize(new UsageReport { Daily = merged }, ReportJson);
            return _reports.Parse(mergedJson);
        }
    }
}
