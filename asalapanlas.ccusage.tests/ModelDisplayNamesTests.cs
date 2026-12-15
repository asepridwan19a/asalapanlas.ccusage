using Asalapanlas.CcUsage.Application.Services;

namespace Asalapanlas.CcUsage.Tests;

public sealed class ModelDisplayNamesTests
{
    private static readonly string[] Groups = ["Local AI", "Mitrais IPS Gateway"];

    [Theory]
    [InlineData("Mitrais IPS Gateway/claude-haiku-5-5", "claude-haiku-5-5 (Mitrais IPS Gateway)")]
    [InlineData("Local AI/google/gemma-4-e4b", "google/gemma-4-e4b (Local AI)")]
    public void For_ConfiguredGroup_MovesGroupAfterModel(string raw, string expected)
    {
        Assert.Equal(expected, ModelDisplayNames.For(raw, Groups));
    }

    [Fact]
    public void For_SlashNotConfiguredAsGroup_ReturnsNameUnchanged()
    {
        Assert.Equal("deepseek/deepseek-v4-flash", ModelDisplayNames.For("deepseek/deepseek-v4-flash", Groups));
    }

    [Fact]
    public void For_NoGroupsConfigured_ReturnsNameUnchanged()
    {
        Assert.Equal("Local AI/google/gemma-4-e4b", ModelDisplayNames.For("Local AI/google/gemma-4-e4b", []));
    }

    [Fact]
    public void For_NameWithoutSlash_ReturnsNameUnchanged()
    {
        Assert.Equal("claude-opus-5-5", ModelDisplayNames.For("claude-opus-5-5", Groups));
    }

    [Fact]
    public void For_BlankName_ReturnsUnknownLabel()
    {
        Assert.Equal("(unknown model)", ModelDisplayNames.For(" ", Groups));
    }
}
