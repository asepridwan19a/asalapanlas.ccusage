using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Infrastructure.Services;

namespace Asalapanlas.CcUsage.Tests;

public sealed class CcUsageConfigLoaderTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "ccusage-config-" + Guid.NewGuid().ToString("N"));
    private readonly CcUsageConfigLoader _loader = new();

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public async Task LoadAsync_ValidFile_ReturnsConfiguredValues()
    {
        var path = await WriteAsync("""{ "columns": 200, "timezone": "UTC", "offline": false, "breakdown": true, "extraArguments": ["--mode=display"] }""");

        var result = await _loader.LoadAsync(path, CancellationToken.None);

        Assert.Null(result.Warning);
        Assert.Equal(200, result.Settings.Columns);
        Assert.Equal("UTC", result.Settings.Timezone);
        Assert.False(result.Settings.Offline);
        Assert.Equal(["--mode=display"], result.Settings.ExtraArguments);
    }

    [Fact]
    public async Task LoadAsync_MissingFile_ReturnsDefaultsWithWarning()
    {
        var result = await _loader.LoadAsync(Path.Combine(_folder, "missing.json"), CancellationToken.None);

        Assert.Equal(300, result.Settings.Columns);
        Assert.Equal("Asia/Jakarta", result.Settings.Timezone);
        Assert.NotNull(result.Warning);
    }

    [Fact]
    public async Task LoadAsync_MalformedJson_ThrowsCcUsageException()
    {
        var path = await WriteAsync("{ not json");

        await Assert.ThrowsAsync<CcUsageException>(() => _loader.LoadAsync(path, CancellationToken.None));
    }

    [Fact]
    public async Task LoadAsync_InvalidValue_ThrowsCcUsageException()
    {
        var path = await WriteAsync("""{ "columns": 5 }""");

        await Assert.ThrowsAsync<CcUsageException>(() => _loader.LoadAsync(path, CancellationToken.None));
    }

    [Fact]
    public async Task LoadAsync_OmittedKeys_KeepDefaults()
    {
        var path = await WriteAsync("""{ "offline": false }""");

        var result = await _loader.LoadAsync(path, CancellationToken.None);

        Assert.False(result.Settings.Offline);
        Assert.Equal(300, result.Settings.Columns);
        Assert.True(result.Settings.Breakdown);
    }

    private async Task<string> WriteAsync(string json)
    {
        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, "ccusage.config.json");
        await File.WriteAllTextAsync(path, json);
        return path;
    }
}
