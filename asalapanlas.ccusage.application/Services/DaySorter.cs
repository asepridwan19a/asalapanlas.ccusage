using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Orders the visible days. Only the day order changes with a numeric sort. Agents and models inside a day
    /// always stay in alphabetical order. Without a sort, days keep their date order.
    /// </summary>
    public static class DaySorter
    {
        public static IReadOnlyList<FilteredDay> Sort(IEnumerable<FilteredDay> days, SortColumn? column, SortDirection direction)
        {
            ArgumentNullException.ThrowIfNull(days);

            if (column is null || direction == SortDirection.None)
            {
                return days.OrderBy(d => d.Day.Period, StringComparer.Ordinal).Select(SortInside).ToList();
            }

            // Date sorts by the period text (yyyy-MM-dd), which orders correctly as a string.
            if (column == SortColumn.Date)
            {
                var byDate = direction == SortDirection.Asc
                    ? days.OrderBy(d => d.Day.Period, StringComparer.Ordinal)
                    : days.OrderByDescending(d => d.Day.Period, StringComparer.Ordinal);
                return byDate.Select(SortInside).ToList();
            }

            var ordered = direction == SortDirection.Asc
                ? days.OrderBy(d => Value(d, column.Value))
                : days.OrderByDescending(d => Value(d, column.Value));

            return ordered.Select(SortInside).ToList();
        }

        private static double Value(FilteredDay day, SortColumn column)
        {
            var summary = UsageSummaryCalculator.ForDay(day);
            return column switch
            {
                SortColumn.Input => summary.InputTokens,
                SortColumn.Output => summary.OutputTokens,
                SortColumn.CacheCreate => summary.CacheCreationTokens,
                SortColumn.CacheRead => summary.CacheReadTokens,
                SortColumn.TotalTokens => summary.TotalTokens,
                SortColumn.Cost => summary.Cost,
                _ => throw new ArgumentOutOfRangeException(nameof(column), column, null)
            };
        }

        // Agents and models are always alphabetical (asc), inside each day.
        private static FilteredDay SortInside(FilteredDay day)
        {
            var agents = day.Agents
                .OrderBy(a => a.Agent, StringComparer.OrdinalIgnoreCase)
                .Select(a => a with { Models = a.Models.OrderBy(m => m.ModelName ?? string.Empty, StringComparer.OrdinalIgnoreCase).ToList() })
                .ToList();

            return day with { Agents = agents };
        }
    }
}
