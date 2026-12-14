using System.Globalization;
using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Infrastructure.Services
{
    /// <summary>
    /// Single place that builds the ccusage command. Config values become tokens here, and the date range comes from the UI.
    /// COLUMNS is set as an environment variable, which is equivalent to the "set COLUMNS=300 &amp;&amp;" prefix.
    /// </summary>
    public sealed class CcUsageCommandBuilder : ICcUsageCommandBuilder
    {
        public ProcessRequest Build(UsageScanRequest request, CcUsageSettings settings, string workingDirectory)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(settings);

            if (request.Since > request.Until)
            {
                throw new CcUsageException("Start Date cannot be later than End Date.");
            }

            var validationError = CcUsageSettingsValidator.Validate(settings);
            if (validationError is not null)
            {
                throw new CcUsageException($"Invalid configuration: {validationError}");
            }

            var arguments = new List<string>
            {
                "/c", "npx", "--no-install", "ccusage", "daily",
                "--since", request.Since.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                "--until", request.Until.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                "--timezone", settings.Timezone
            };

            if (settings.Offline)
            {
                arguments.Add("--offline");
            }

            if (settings.Breakdown)
            {
                arguments.Add("--breakdown");
            }

            if (settings.ByAgent)
            {
                arguments.Add("--by-agent");
            }

            // The app needs JSON to parse, so --json is always added and is not configurable.
            arguments.Add("--json");
            arguments.AddRange(settings.ExtraArguments);

            var environment = new Dictionary<string, string>
            {
                ["COLUMNS"] = settings.Columns.ToString(CultureInfo.InvariantCulture)
            };

            return new ProcessRequest("cmd.exe", arguments, workingDirectory, environment);
        }
    }
}
