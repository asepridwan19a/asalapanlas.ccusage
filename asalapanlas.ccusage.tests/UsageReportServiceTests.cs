using Asalapanlas.CcUsage.Infrastructure.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Tests;

public sealed class UsageReportServiceTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "ccusage-report-" + Guid.NewGuid().ToString("N"));
    private readonly UsageReportService _service = new();

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public void Parse_ValidDailyJson_ReturnsRowsAndKeepsRawText()
    {
        var outcome = _service.Parse(SampleJson.Full);

        Assert.Equal(SampleJson.Full, outcome.RawJson);
        Assert.Equal(2, outcome.Report.Daily!.Count);
        Assert.Equal("2026-12-01", outcome.Report.Daily[0].Period);
        Assert.Equal(2, outcome.Report.Daily[0].ModelBreakdowns!.Count);
    }

    [Fact]
    public void Parse_MissingOptionalProperties_LeavesThemNull()
    {
        var outcome = _service.Parse("{\"daily\":[{\"period\":\"2026-12-02\"}]}");

        var day = Assert.Single(outcome.Report.Daily!);
        Assert.Null(day.TotalCost);
        Assert.Null(day.ModelBreakdowns);
        Assert.Empty(day.AgentNames);
    }

    [Fact]
    public void Parse_EmptyDailyArray_ReturnsNoRows()
    {
        var outcome = _service.Parse("{\"daily\":[]}");

        Assert.Empty(outcome.Report.Daily!);
    }

    [Fact]
    public void Parse_MalformedJson_ThrowsInvalidDataException()
    {
        Assert.Throws<InvalidDataException>(() => _service.Parse("{ not json"));
    }

    [Fact]
    public void Parse_MissingDailyArray_ThrowsInvalidDataException()
    {
        Assert.Throws<InvalidDataException>(() => _service.Parse("{\"totals\":{}}"));
    }

    [Fact]
    public void Parse_BlankText_ThrowsInvalidDataException()
    {
        Assert.Throws<InvalidDataException>(() => _service.Parse("   "));
    }

    [Fact]
    public async Task SaveAsync_ThenLoadAsync_RoundTripsRawJsonExactly()
    {
        var path = Path.Combine(_folder, "result.json");

        await _service.SaveAsync(SampleJson.Full, path, CancellationToken.None);
        var loaded = await _service.LoadAsync(path, CancellationToken.None);

        Assert.Equal(SampleJson.Full, loaded.RawJson);
        Assert.Equal(2, loaded.Report.Daily!.Count);
    }

    [Fact]
    public async Task LoadAsync_InvalidFile_ThrowsInvalidDataException()
    {
        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, "broken.json");
        await File.WriteAllTextAsync(path, "{\"summary\": null}");

        await Assert.ThrowsAsync<InvalidDataException>(() => _service.LoadAsync(path, CancellationToken.None));
    }
}
