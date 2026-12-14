using System.Globalization;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Evaluates the search query against one model row, with its day and agent for context.
    /// Simple text is a "contains" match over every column. Advanced rows are combined left to right with their
    /// AND/OR connector. When both are present the rule is: simple AND (advanced rows).
    /// </summary>
    public static class UsageSearch
    {
        public static bool Matches(UsageSearchRow row, UsageSearchQuery query)
        {
            ArgumentNullException.ThrowIfNull(row);
            ArgumentNullException.ThrowIfNull(query);

            var simple = query.SimpleText.Trim();
            var advanced = query.Advanced;

            var simpleMatch = simple.Length == 0 || AnyColumnContains(row, simple);
            if (advanced.Count == 0)
            {
                return simpleMatch;
            }

            return simpleMatch && EvaluateAdvanced(row, advanced);
        }

        private static bool EvaluateAdvanced(UsageSearchRow row, IReadOnlyList<SearchCriterion> criteria)
        {
            // Evaluate left to right: result = c1; then result = result <connector of c_i> c_i.
            var result = Evaluate(row, criteria[0]);
            for (var i = 1; i < criteria.Count; i++)
            {
                var next = Evaluate(row, criteria[i]);
                result = criteria[i].Connector == SearchConnector.Or ? result || next : result && next;
            }

            return result;
        }

        private static bool AnyColumnContains(UsageSearchRow row, string text)
            => Enum.GetValues<SearchField>().Any(f => ContainsText(row, f, text));

        private static bool ContainsText(UsageSearchRow row, SearchField field, string text)
        {
            var value = FieldText(row, field);
            return value.Contains(text, StringComparison.OrdinalIgnoreCase);
        }

        private static bool Evaluate(UsageSearchRow row, SearchCriterion criterion)
        {
            var value = criterion.Value.Trim();
            if (value.Length == 0)
            {
                // An empty row does not restrict the result.
                return true;
            }

            return criterion.Operator switch
            {
                SearchOperator.Include => ContainsText(row, criterion.Field, value),
                SearchOperator.Exclude => !ContainsText(row, criterion.Field, value),
                _ => CompareNumber(row, criterion, value)
            };
        }

        private static bool CompareNumber(UsageSearchRow row, SearchCriterion criterion, string text)
        {
            var target = ParseNumber(text);
            var actual = NumberValue(row, criterion.Field);
            if (target is null || actual is null)
            {
                // Not comparable: the row does not match.
                return false;
            }

            var a = actual.Value;
            var b = target.Value;
            return criterion.Operator switch
            {
                SearchOperator.LessThan => a < b,
                SearchOperator.LessThanOrEqual => a <= b,
                SearchOperator.GreaterThan => a > b,
                SearchOperator.GreaterThanOrEqual => a >= b,
                SearchOperator.Equal => a == b,
                _ => false
            };
        }

        // Text used for "contains" matching. Numbers use the grouped form shown in the table, and cost uses 2 decimals.
        private static string FieldText(UsageSearchRow row, SearchField field) => field switch
        {
            SearchField.Date => row.Period,
            SearchField.Agent => row.Agent,
            SearchField.Model => row.ModelName,
            SearchField.Input => FormatNumber(row.InputTokens),
            SearchField.Output => FormatNumber(row.OutputTokens),
            SearchField.CacheCreate => FormatNumber(row.CacheCreationTokens),
            SearchField.CacheRead => FormatNumber(row.CacheReadTokens),
            SearchField.TotalTokens => FormatNumber(row.TotalTokens),
            SearchField.Cost => row.Cost.ToString("0.00", CultureInfo.InvariantCulture),
            _ => string.Empty
        };

        private static double? NumberValue(UsageSearchRow row, SearchField field) => field switch
        {
            SearchField.Input => row.InputTokens,
            SearchField.Output => row.OutputTokens,
            SearchField.CacheCreate => row.CacheCreationTokens,
            SearchField.CacheRead => row.CacheReadTokens,
            SearchField.TotalTokens => row.TotalTokens,
            SearchField.Cost => row.Cost,
            _ => null
        };

        private static double? ParseNumber(string text)
            => double.TryParse(text.Replace(",", string.Empty), NumberStyles.Float, CultureInfo.InvariantCulture, out var n) ? n : null;

        private static string FormatNumber(double value) => value.ToString("0", CultureInfo.InvariantCulture);
    }
}
