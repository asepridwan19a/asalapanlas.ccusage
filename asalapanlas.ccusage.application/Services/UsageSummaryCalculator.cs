using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Aggregates the visible model rows, so the cards always match the table. A day group with no model rows
    /// uses its own totals instead. Null values count as zero.
    /// </summary>
    public static class UsageSummaryCalculator
    {
        public static UsageSummary Calculate(IEnumerable<FilteredDay> days)
        {
            ArgumentNullException.ThrowIfNull(days);

            var total = UsageSummary.Empty;
            foreach (var day in days)
            {
                total = Add(total, ForDay(day));
            }

            return total;
        }

        /// <summary>Sums the visible agents of one day. Days are counted once, not once per agent.</summary>
        public static UsageSummary ForDay(FilteredDay filtered)
        {
            ArgumentNullException.ThrowIfNull(filtered);

            // A day with no model rows at all (no breakdown in the JSON) uses its own totals, since nothing can be summed.
            if (filtered.Day.ModelBreakdowns is not { Count: > 0 } && filtered.Day.Agents is not { Count: > 0 })
            {
                var day = filtered.Day;
                return Create(day.InputTokens ?? 0, day.OutputTokens ?? 0, day.CacheCreationTokens ?? 0, day.CacheReadTokens ?? 0, day.TotalCost ?? 0)
                    with { Days = filtered.Agents.Count > 0 ? 1 : 0 };
            }

            var total = UsageSummary.Empty;
            foreach (var agent in filtered.Agents)
            {
                total = Add(total, ForAgent(agent));
            }

            return total with { Days = filtered.Agents.Count > 0 ? 1 : 0 };
        }

        public static UsageSummary ForAgent(FilteredAgent agent)
        {
            ArgumentNullException.ThrowIfNull(agent);

            if (agent.Models.Count > 0)
            {
                return Create(
                    input: agent.Models.Sum(m => m.InputTokens ?? 0),
                    output: agent.Models.Sum(m => m.OutputTokens ?? 0),
                    cacheCreation: agent.Models.Sum(m => m.CacheCreationTokens ?? 0),
                    cacheRead: agent.Models.Sum(m => m.CacheReadTokens ?? 0),
                    cost: agent.Models.Sum(m => m.Cost ?? 0));
            }

            // Source is null for the fallback group, so the day-level totals are used. The Agent is taken from the day record.
            return agent.Source is { } s
                ? Create(s.InputTokens ?? 0, s.OutputTokens ?? 0, s.CacheCreationTokens ?? 0, s.CacheReadTokens ?? 0, s.TotalCost ?? 0)
                : UsageSummary.Empty;
        }

        private static UsageSummary Create(long input, long output, long cacheCreation, long cacheRead, double cost)
            => new()
            {
                Days = 0,
                InputTokens = input,
                OutputTokens = output,
                CacheCreationTokens = cacheCreation,
                CacheReadTokens = cacheRead,
                TotalTokens = input + output + cacheCreation + cacheRead,
                Cost = cost
            };

        private static UsageSummary Add(UsageSummary a, UsageSummary b)
            => new()
            {
                Days = a.Days + b.Days,
                InputTokens = a.InputTokens + b.InputTokens,
                OutputTokens = a.OutputTokens + b.OutputTokens,
                CacheCreationTokens = a.CacheCreationTokens + b.CacheCreationTokens,
                CacheReadTokens = a.CacheReadTokens + b.CacheReadTokens,
                TotalTokens = a.TotalTokens + b.TotalTokens,
                Cost = a.Cost + b.Cost
            };
    }
}
