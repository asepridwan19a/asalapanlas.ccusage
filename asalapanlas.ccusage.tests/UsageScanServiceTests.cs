using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Infrastructure.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class UsageScanServiceTests
{
    private static readonly UsageScanRequest Range = new(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 14));

    [Fact]
    public async Task RunAsync_ExitZero_ReturnsParsedRawJson()
    {
        var runner = new FakeRunner(new ProcessResult(0, SampleJson.Full, string.Empty));
        var service = Create(runner);

        var outcome = await service.RunAsync(Range, new CcUsageSettings(), null, CancellationToken.None);

        Assert.Equal(2, outcome.Report.Daily!.Count);
        Assert.Equal(SampleJson.Full, outcome.RawJson);
    }

    [Fact]
    public async Task RunAsync_NonZeroExit_ThrowsCommandExceptionWithStderr()
    {
        var runner = new FakeRunner(new ProcessResult(2, string.Empty, "bad option"));
        var service = Create(runner);

        var ex = await Assert.ThrowsAsync<CcUsageCommandException>(() => service.RunAsync(Range, new CcUsageSettings(), null, CancellationToken.None));

        Assert.Equal(2, ex.ExitCode);
        Assert.Contains("bad option", ex.Message);
    }

    [Fact]
    public async Task RunAsync_InvalidJsonOutput_ThrowsInvalidDataException()
    {
        var runner = new FakeRunner(new ProcessResult(0, "not json", string.Empty));
        var service = Create(runner);

        await Assert.ThrowsAsync<InvalidDataException>(() => service.RunAsync(Range, new CcUsageSettings(), null, CancellationToken.None));
    }

    [Fact]
    public async Task RunAsync_CommandCodeEnabled_MergesRowsIntoResult()
    {
        var extra = new DailyUsage
        {
            Period = "2026-12-01",
            Agent = "Command Code",
            Agents = [new AgentBreakdown { Agent = "Command Code", ModelBreakdowns = [new ModelBreakdown { ModelName = "deepseek/deepseek-v4-pro", InputTokens = 10, OutputTokens = 2, Cost = 0.5 }] }],
            ModelBreakdowns = [new ModelBreakdown { ModelName = "deepseek/deepseek-v4-pro", InputTokens = 10, OutputTokens = 2, Cost = 0.5 }],
            InputTokens = 10,
            OutputTokens = 2,
            TotalCost = 0.5
        };
        var service = Create(new FakeRunner(new ProcessResult(0, SampleJson.Full, string.Empty)), new FakeCommandCode([extra]));

        var outcome = await service.RunAsync(Range, new CcUsageSettings(), null, CancellationToken.None);

        Assert.Equal(2, outcome.Report.Daily!.Count);
        var first = outcome.Report.Daily![0];
        Assert.Equal(2, first.Agents!.Count);
        Assert.Equal(2.18381447 + 0.5, first.TotalCost!.Value, 6);
    }

    [Fact]
    public async Task RunAsync_CommandCodeDisabled_DoesNotReadLogs()
    {
        var service = Create(new FakeRunner(new ProcessResult(0, SampleJson.Full, string.Empty)), new ThrowingCommandCode());
        var settings = new CcUsageSettings { CommandCode = new CommandCodeSettings { Enabled = false } };

        var outcome = await service.RunAsync(Range, settings, null, CancellationToken.None);

        Assert.Equal(2, outcome.Report.Daily!.Count);
    }

    private sealed class ThrowingCommandCode : ICommandCodeUsageService
    {
        public Task<IReadOnlyList<DailyUsage>> ReadDailyAsync(UsageScanRequest request, CcUsageSettings settings, CancellationToken cancellationToken)
            => throw new InvalidOperationException("CommandCode must not be read when disabled.");
    }

    private static UsageScanService Create(FakeRunner runner, ICommandCodeUsageService? commandCode = null)
        => new(new FakeInstaller(), new CcUsageCommandBuilder(), runner, new UsageReportService(), commandCode ?? new FakeCommandCode([]));

    private sealed class FakeCommandCode(IReadOnlyList<DailyUsage> rows) : ICommandCodeUsageService
    {
        public Task<IReadOnlyList<DailyUsage>> ReadDailyAsync(UsageScanRequest request, CcUsageSettings settings, CancellationToken cancellationToken)
            => Task.FromResult(rows);
    }

    private sealed class FakeRunner(ProcessResult result) : IProcessRunner
    {
        public Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken)
            => Task.FromResult(result);
    }

    // Lets the scan tests run without Node.js or a real install.
    private sealed class FakeInstaller : ICcUsageInstaller
    {
        public string InstallDirectory => Path.GetTempPath();

        public Task EnsureInstalledAsync(IProgress<string>? progress, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
