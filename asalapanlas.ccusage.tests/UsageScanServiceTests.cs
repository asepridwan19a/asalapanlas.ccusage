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

    private static UsageScanService Create(FakeRunner runner)
        => new(new FakeInstaller(), new CcUsageCommandBuilder(), runner, new UsageReportService());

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
