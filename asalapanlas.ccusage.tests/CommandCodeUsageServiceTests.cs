using Asalapanlas.CcUsage.Infrastructure.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class CommandCodeUsageServiceTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "commandcode-" + Guid.NewGuid().ToString("N"));
    private readonly CommandCodeUsageService _service = new();

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public async Task ReadDailyAsync_UsageInRange_SumsPerDayAndModel()
    {
        Directory.CreateDirectory(Path.Combine(_folder, "project-a"));
        // 2026-12-01 10:00 UTC is 17:00 in Asia/Jakarta, so it falls on 2026-12-01.
        await File.WriteAllTextAsync(Path.Combine(_folder, "project-a", "s1.jsonl"), string.Join('\n',
            """{"type":"message","timestamp":"2026-12-01T10:00:00Z","usage":{"inputTokens":100,"outputTokens":10,"cacheReadTokens":5,"cacheWriteTokens":2,"costUsd":0.25},"model":"deepseek/deepseek-v4-pro"}""",
            """{"type":"message","timestamp":"2026-12-01T11:00:00Z","usage":{"inputTokens":50,"outputTokens":5,"costUsd":0.1},"model":"deepseek/deepseek-v4-pro"}""",
            """{"type":"message","timestamp":"2026-11-30T10:00:00Z","usage":{"inputTokens":999,"costUsd":9},"model":"deepseek/deepseek-v4-pro"}"""));

        var rows = await _service.ReadDailyAsync(new UsageScanRequest(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 14)), SettingsFor(_folder), CancellationToken.None);

        var day = Assert.Single(rows);
        Assert.Equal("2026-12-01", day.Period);
        var model = Assert.Single(day.Agents![0].ModelBreakdowns!);
        Assert.Equal("deepseek/deepseek-v4-pro", model.ModelName);
        Assert.Equal(150, model.InputTokens);
        Assert.Equal(15, model.OutputTokens);
        Assert.Equal(0.35, model.Cost!.Value, 6);
    }

    [Fact]
    public async Task ReadDailyAsync_CheckpointFile_IsIgnored()
    {
        Directory.CreateDirectory(_folder);
        await File.WriteAllTextAsync(Path.Combine(_folder, "s1.checkpoints.jsonl"),
            """{"type":"message","timestamp":"2026-12-01T10:00:00Z","usage":{"inputTokens":1},"model":"m"}""");

        var rows = await _service.ReadDailyAsync(new UsageScanRequest(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 14)), SettingsFor(_folder), CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task ReadDailyAsync_IncompleteLastLine_IsSkipped()
    {
        Directory.CreateDirectory(_folder);
        await File.WriteAllTextAsync(Path.Combine(_folder, "s1.jsonl"), string.Join('\n',
            """{"type":"message","timestamp":"2026-12-01T10:00:00Z","usage":{"inputTokens":7,"costUsd":0.1},"model":"m"}""",
            """{"type":"message","timest"""));

        var rows = await _service.ReadDailyAsync(new UsageScanRequest(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 14)), SettingsFor(_folder), CancellationToken.None);

        Assert.Equal(7, rows.Single().Agents![0].InputTokens);
    }

    private static CcUsageSettings SettingsFor(string folder) => new()
    {
        CommandCode = new CommandCodeSettings { ProjectsPath = folder }
    };
}
