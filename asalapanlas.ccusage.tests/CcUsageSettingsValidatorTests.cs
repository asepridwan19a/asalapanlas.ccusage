using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class CcUsageSettingsValidatorTests
{
    [Fact]
    public void Validate_DefaultSettings_ReturnsNull()
    {
        Assert.Null(CcUsageSettingsValidator.Validate(new CcUsageSettings()));
    }

    [Fact]
    public void Validate_ReservedFlagInExtraArguments_ReturnsError()
    {
        var settings = new CcUsageSettings { ExtraArguments = ["--since=2026-01-01"] };

        Assert.NotNull(CcUsageSettingsValidator.Validate(settings));
    }

    [Fact]
    public void Validate_ShellMetacharacterInExtraArguments_ReturnsError()
    {
        var settings = new CcUsageSettings { ExtraArguments = ["--mode=calc&del"] };

        Assert.NotNull(CcUsageSettingsValidator.Validate(settings));
    }

    [Fact]
    public void Validate_ColumnsOutOfRange_ReturnsError()
    {
        Assert.NotNull(CcUsageSettingsValidator.Validate(new CcUsageSettings { Columns = 0 }));
    }

    [Theory]
    [InlineData("Local AI/gateway")]
    [InlineData(" ")]
    public void Validate_InvalidModelGroup_ReturnsError(string group)
    {
        var settings = new CcUsageSettings { ModelGroups = [group] };

        Assert.NotNull(CcUsageSettingsValidator.Validate(settings));
    }
}
