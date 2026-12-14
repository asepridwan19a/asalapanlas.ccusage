using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>One agent group of a day, before filtering. Source is null for the fallback group built from day-level rows.</summary>
    public sealed record AgentGroup(string Agent, AgentBreakdown? Source, IReadOnlyList<ModelBreakdown> Models);

    /// <summary>
    /// Builds agent groups for a day. With --by-agent output, each entry of "agents" is one group. Without it, the
    /// day-level model rows go into one group named after the day's agent value ("all" when missing).
    /// </summary>
    public static class DayAgents
    {
        public static IReadOnlyList<AgentGroup> Of(DailyUsage day)
        {
            if (day.Agents is { Count: > 0 } agents)
            {
                return agents
                    .Select(a => new AgentGroup(
                        AgentDisplayNames.For(a.Agent),
                        a,
                        a.ModelBreakdowns ?? []))
                    .ToList();
            }

            // Without --by-agent the rows cannot be split per agent, so they sit under one group that lists the day's agents.
            var names = day.AgentNames.Count == 0 ? "All" : string.Join(", ", day.AgentNames.Select(AgentDisplayNames.For));
            return [new AgentGroup(names, null, day.ModelBreakdowns ?? [])];
        }
    }
}
