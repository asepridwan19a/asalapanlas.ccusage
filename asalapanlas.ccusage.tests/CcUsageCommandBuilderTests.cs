using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Infrastructure.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class CcUsageCommandBuilderTests
{
    private static readonly UsageScanRequest Range = new(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 14));
    private readonly CcUsageCommandBuilder _builder = new();

    [Fact]
    public void Build_DefaultSettings_IncludesDatesTimezoneOfflineBreakdownAndJson()
    {
        var request = _builder.Build(Range, new CcUsageSettings(), @"C:\tools");

        Assert.Equal("cmd.exe", request.FileName);
        Assert.Equal(
            new[] { "/c", "npx", "--no-install", "ccusage", "daily", "--since", "2026-12-01", "--until", "2026-12-14", "--timezone", "Asia/Jakarta", "--offline", "--breakdown", "--by-agent", "--json" },
            request.Arguments);
    }

    [Fact]
    public void Build_SetsColumnsEnvironmentVariable()
    {
        var request = _builder.Build(Range, new CcUsageSettings { Columns = 180 }, @"C:\tools");

        Assert.Equal("180", request.EnvironmentVariables["COLUMNS"]);
    }

    [Fact]
    public void Build_OfflineAndBreakdownFalse_OmitsThoseFlags()
    {
        var request = _builder.Build(Range, new CcUsageSettings { Offline = false, Breakdown = false }, @"C:\tools");

        Assert.DoesNotContain("--offline", request.Arguments);
        Assert.DoesNotContain("--breakdown", request.Arguments);
    }

    [Fact]
    public void Build_ExtraArguments_AppendedAsSeparateTokens()
    {
        var settings = new CcUsageSettings { ExtraArguments = ["--mode=calculate"] };

        var request = _builder.Build(Range, settings, @"C:\tools");

        Assert.Equal("--json", request.Arguments[^2]);
        Assert.Equal("--mode=calculate", request.Arguments[^1]);
    }

    [Fact]
    public void Build_StartAfterEnd_ThrowsCcUsageException()
    {
        var reversed = new UsageScanRequest(new DateOnly(2026, 12, 14), new DateOnly(2026, 12, 1));

        Assert.Throws<CcUsageException>(() => _builder.Build(reversed, new CcUsageSettings(), @"C:\tools"));
    }

    [Fact]
    public void Build_InvalidTimezone_ThrowsCcUsageException()
    {
        var settings = new CcUsageSettings { Timezone = "Asia/Jakarta && del *" };

        Assert.Throws<CcUsageException>(() => _builder.Build(Range, settings, @"C:\tools"));
    }
}
