namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Display names used by the ccusage CLI table, keyed by the raw agent id in the JSON. Ids not listed here are shown as-is.
    /// </summary>
    public static class AgentDisplayNames
    {
        private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
        {
            ["claude"] = "Claude",
            ["copilot"] = "GitHub Copilot CLI"
        };

        public static string For(string? agentId)
        {
            if (string.IsNullOrWhiteSpace(agentId))
            {
                return "(unknown agent)";
            }

            return Names.TryGetValue(agentId, out var name) ? name : agentId;
        }
    }
}
