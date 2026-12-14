using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Applies the search to the Day > Agent > Model tree. A model row is kept when it matches; agents and days
    /// are kept only when at least one of their model rows is kept. The source record is never changed.
    /// </summary>
    public static class SearchTree
    {
        /// <summary>Returns the visible day (or null) and the flat search rows that matched.</summary>
        public static (FilteredDay? Day, IReadOnlyList<UsageSearchRow> Rows) Filter(DailyUsage day, UsageSearchQuery query)
        {
            ArgumentNullException.ThrowIfNull(day);
            ArgumentNullException.ThrowIfNull(query);

            var agents = new List<FilteredAgent>();
            var matchedRows = new List<UsageSearchRow>();

            foreach (var group in DayAgents.Of(day))
            {
                var models = new List<ModelBreakdown>();
                foreach (var model in group.Models)
                {
                    var row = ToRow(day, group.Agent, model);
                    if (UsageSearch.Matches(row, query))
                    {
                        models.Add(model);
                        matchedRows.Add(row);
                    }
                }

                // Hide an agent group only when it had model rows and none of them matched.
                if (models.Count == 0 && group.Models.Count > 0)
                {
                    continue;
                }

                agents.Add(new FilteredAgent(group.Agent, group.Source, models));
            }

            if (agents.Count == 0)
            {
                return (null, matchedRows);
            }

            return (new FilteredDay(day, agents), matchedRows);
        }

        private static UsageSearchRow ToRow(DailyUsage day, string agent, ModelBreakdown model)
            => new(
                Period: day.Period ?? string.Empty,
                Agent: agent,
                ModelName: model.ModelName ?? string.Empty,
                InputTokens: model.InputTokens ?? 0,
                OutputTokens: model.OutputTokens ?? 0,
                CacheCreationTokens: model.CacheCreationTokens ?? 0,
                CacheReadTokens: model.CacheReadTokens ?? 0,
                TotalTokens: model.TotalTokens,
                Cost: model.Cost ?? 0);
    }
}
