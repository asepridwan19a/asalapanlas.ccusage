using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Infrastructure.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class ProcessRunnerTests
{
    private readonly ProcessRunner _runner = new();

    [Fact]
    public async Task RunAsync_SuccessfulProcess_CapturesStdoutWithZeroExit()
    {
        var result = await _runner.RunAsync(Cmd("echo hello"), CancellationToken.None);

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("hello", result.StandardOutput);
    }

    [Fact]
    public async Task RunAsync_NonZeroExit_ReturnsCodeAndStderrSeparately()
    {
        var result = await _runner.RunAsync(Cmd("echo boom 1>&2 & exit /b 3"), CancellationToken.None);

        Assert.Equal(3, result.ExitCode);
        Assert.Contains("boom", result.StandardError);
        Assert.DoesNotContain("boom", result.StandardOutput);
    }

    [Fact]
    public async Task RunAsync_MissingExecutable_ThrowsCcUsageException()
    {
        var request = new ProcessRequest("does-not-exist-" + Guid.NewGuid().ToString("N") + ".exe", [], Path.GetTempPath(), new Dictionary<string, string>());

        await Assert.ThrowsAsync<CcUsageException>(() => _runner.RunAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task RunAsync_Cancelled_StopsProcessAndThrows()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _runner.RunAsync(Cmd("ping -n 30 127.0.0.1 >nul"), cts.Token));
    }

    [Fact]
    public async Task RunAsync_AlreadyCancelled_ThrowsWithoutStartingProcess()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _runner.RunAsync(Cmd("echo never"), cts.Token));
    }

    private static ProcessRequest Cmd(string command)
        => new("cmd.exe", ["/c", command], Path.GetTempPath(), new Dictionary<string, string>());
}
