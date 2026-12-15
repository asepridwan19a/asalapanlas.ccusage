using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Adds extra daily rows (such as commandcode.ai usage) to ccusage rows. Rows with the same period are combined:
    /// agents, model rows, and totals are added together. Periods missing from the primary rows are appended.
    /// </summary>
    public static class DailyUsageMerger
    {
        public static IReadOnlyList<DailyUsage> Merge(IReadOnlyList<DailyUsage> primary, IReadOnlyList<DailyUsage> extra)
        {
            var result = primary.ToList();
            var index = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = 0; i < result.Count; i++)
            {
                index.TryAdd(result[i].Period ?? string.Empty, i);
            }

            foreach (var day in extra)
            {
                var period = day.Period ?? string.Empty;
                if (index.TryGetValue(period, out var position))
                {
                    result[position] = Combine(result[position], day);
                }
                else
                {
                    index[period] = result.Count;
                    result.Add(day);
                }
            }

            return result.OrderBy(d => d.Period, StringComparer.Ordinal).ToList();
        }

        private static DailyUsage Combine(DailyUsage existing, DailyUsage extra)
        {
            // Without --by-agent the ccusage rows sit at day level. Wrap them as one agent group so the extra agents sit beside them.
            var ccusageAgents = existing.Agents is { Count: > 0 }
                ? existing.Agents
                : new List<AgentBreakdown>
                {
                    new()
                    {
                        Agent = existing.AgentNames.Count == 0 ? "all" : string.Join(", ", existing.AgentNames),
                        InputTokens = existing.InputTokens,
                        OutputTokens = existing.OutputTokens,
                        CacheCreationTokens = existing.CacheCreationTokens,
                        CacheReadTokens = existing.CacheReadTokens,
                        TotalCost = existing.TotalCost,
                        ModelBreakdowns = existing.ModelBreakdowns ?? []
                    }
                };

            return existing with
            {
                Agents = ccusageAgents.Concat(extra.Agents ?? []).ToList(),
                ModelBreakdowns = (existing.ModelBreakdowns ?? []).Concat(extra.ModelBreakdowns ?? []).ToList(),
                ModelsUsed = (existing.ModelsUsed ?? []).Concat(extra.ModelsUsed ?? []).Distinct(StringComparer.Ordinal).ToList(),
                Metadata = new DailyMetadata
                {
                    Agents = (existing.Metadata?.Agents ?? []).Concat(extra.AgentNames).Distinct(StringComparer.Ordinal).ToList()
                },
                InputTokens = Add(existing.InputTokens, extra.InputTokens),
                OutputTokens = Add(existing.OutputTokens, extra.OutputTokens),
                CacheCreationTokens = Add(existing.CacheCreationTokens, extra.CacheCreationTokens),
                CacheReadTokens = Add(existing.CacheReadTokens, extra.CacheReadTokens),
                TotalCost = Add(existing.TotalCost, extra.TotalCost)
            };
        }

        private static long? Add(long? a, long? b) => a is null && b is null ? null : (a ?? 0) + (b ?? 0);

        private static double? Add(double? a, double? b) => a is null && b is null ? null : (a ?? 0) + (b ?? 0);
    }
}
