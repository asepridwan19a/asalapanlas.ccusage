using System.Text.RegularExpressions;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Checks configuration values before they become command-line tokens. Values are passed through cmd.exe,
    /// so only the characters allowed here can reach the command line.
    /// </summary>
    public static partial class CcUsageSettingsValidator
    {
        private const int MinColumns = 20;
        private const int MaxColumns = 1000;

        // Flags that the app sets itself. Allowing them in extraArguments would create duplicates or override the UI date range.
        private static readonly HashSet<string> ReservedFlags = new(StringComparer.OrdinalIgnoreCase)
        {
            "--since", "--until", "--timezone", "--offline", "--breakdown", "--by-agent", "--json"
        };

        /// <summary>Returns an error message for the first invalid value, or null when every value is valid.</summary>
        public static string? Validate(CcUsageSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            if (settings.Columns is < MinColumns or > MaxColumns)
            {
                return $"columns must be between {MinColumns} and {MaxColumns}.";
            }

            if (!TimezonePattern().IsMatch(settings.Timezone ?? string.Empty))
            {
                return "timezone must be an IANA name such as Asia/Jakarta.";
            }

            foreach (var group in settings.ModelGroups ?? [])
            {
                // A '/' in a group name would make the split ambiguous, so it is rejected.
                if (string.IsNullOrWhiteSpace(group) || group.Contains('/'))
                {
                    return $"modelGroups entry '{group}' must be a non-empty name without '/'.";
                }
            }

            foreach (var argument in settings.ExtraArguments ?? [])
            {
                if (!FlagPattern().IsMatch(argument ?? string.Empty))
                {
                    return $"extraArguments entry '{argument}' must look like --flag or --flag=value.";
                }

                var flag = argument!.Split('=', 2)[0];
                if (ReservedFlags.Contains(flag))
                {
                    return $"extraArguments cannot contain {flag}; it is set by the app.";
                }
            }

            return null;
        }

        [GeneratedRegex("^[A-Za-z][A-Za-z0-9_+-]*(/[A-Za-z][A-Za-z0-9_+-]*)*$")]
        private static partial Regex TimezonePattern();

        [GeneratedRegex("^--[A-Za-z][A-Za-z0-9-]*(=[A-Za-z0-9_.,:/+-]+)?$")]
        private static partial Regex FlagPattern();
    }
}
