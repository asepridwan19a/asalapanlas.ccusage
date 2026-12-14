using Asalapanlas.CcUsage.Application.Services;

namespace Asalapanlas.CcUsage.Tests;

public sealed class AgentDisplayNamesTests
{
    [Theory]
    [InlineData("claude", "Claude")]
    [InlineData("copilot", "GitHub Copilot CLI")]
    [InlineData("COPILOT", "GitHub Copilot CLI")]
    public void For_KnownAgent_ReturnsCliDisplayName(string id, string expected)
    {
        Assert.Equal(expected, AgentDisplayNames.For(id));
    }

    [Fact]
    public void For_UnknownAgent_ReturnsIdUnchanged()
    {
        Assert.Equal("opencode-x", AgentDisplayNames.For("opencode-x"));
    }

    [Fact]
    public void For_BlankAgent_ReturnsUnknownLabel()
    {
        Assert.Equal("(unknown agent)", AgentDisplayNames.For(" "));
    }
}
