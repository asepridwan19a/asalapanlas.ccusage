using System.Globalization;
using System.Text.Json;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Infrastructure.Services
{
    /// <summary>
    /// Reads commandcode.ai session logs (<c>projects\**\*.jsonl</c>) and sums assistant usage per local day and model.
    /// The output uses the ccusage daily shape, so it can be merged with ccusage rows.
    /// </summary>
    public sealed class CommandCodeUsageService : ICommandCodeUsageService
    {
        /// <summary>Agent name shown in the Day &gt; Agent &gt; Model tree.</summary>
        public const string AgentName = "Command Code";

        private const string CheckpointSuffix = ".checkpoints.jsonl";

        public async Task<IReadOnlyList<DailyUsage>> ReadDailyAsync(UsageScanRequest request, CcUsageSettings settings, CancellationToken cancellationToken)
        {
            var root = ResolveProjectsPath(settings.CommandCode.ProjectsPath);
            if (!Directory.Exists(root))
            {
                return Array.Empty<DailyUsage>();
            }

            var zone = TimeZoneInfo.FindSystemTimeZoneById(settings.Timezone);
            var days = new Dictionary<DateOnly, Dictionary<string, ModelTotals>>();

            foreach (var file in Directory.EnumerateFiles(root, "*.jsonl", SearchOption.AllDirectories))
            {
                if (file.EndsWith(CheckpointSuffix, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                foreach (var line in await File.ReadAllLinesAsync(file, cancellationToken))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    AddLine(line, request, zone, days);
                }
            }

            return days.OrderBy(d => d.Key).Select(d => ToDaily(d.Key, d.Value)).ToList();
        }

        private static string ResolveProjectsPath(string? configured)
            => string.IsNullOrWhiteSpace(configured)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".commandcode", "projects")
                : Path.GetFullPath(configured);

        private static void AddLine(string line, UsageScanRequest request, TimeZoneInfo zone, Dictionary<DateOnly, Dictionary<string, ModelTotals>> days)
        {
            using var document = TryParse(line);
            if (document is null)
            {
                return;
            }

            var root = document.RootElement;
            if (!root.TryGetProperty("usage", out var usage) || usage.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("model", out var model) || model.ValueKind != JsonValueKind.String
                || !root.TryGetProperty("timestamp", out var timestamp) || timestamp.ValueKind != JsonValueKind.String
                || !DateTimeOffset.TryParse(timestamp.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var at))
            {
                return;
            }

            var day = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(at, zone).DateTime);
            if (day < request.Since || day > request.Until)
            {
                return;
            }

            if (!days.TryGetValue(day, out var models))
            {
                models = new Dictionary<string, ModelTotals>(StringComparer.Ordinal);
                days[day] = models;
            }

            var name = model.GetString()!;
            if (!models.TryGetValue(name, out var totals))
            {
                totals = new ModelTotals();
                models[name] = totals;
            }

            totals.Add(usage);
        }

        // A session file may still be written by the CLI, so its last line can be incomplete. Such a line is skipped.
        private static JsonDocument? TryParse(string line)
        {
            try
            {
                return JsonDocument.Parse(line);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static DailyUsage ToDaily(DateOnly day, Dictionary<string, ModelTotals> models)
        {
            var rows = models
                .OrderBy(m => m.Key, StringComparer.Ordinal)
                .Select(m => m.Value.ToBreakdown(m.Key))
                .ToList();

            var agent = new AgentBreakdown
            {
                Agent = AgentName,
                InputTokens = rows.Sum(r => r.InputTokens ?? 0),
                OutputTokens = rows.Sum(r => r.OutputTokens ?? 0),
                CacheCreationTokens = rows.Sum(r => r.CacheCreationTokens ?? 0),
                CacheReadTokens = rows.Sum(r => r.CacheReadTokens ?? 0),
                TotalCost = rows.Sum(r => r.Cost ?? 0),
                ModelBreakdowns = rows
            };

            return new DailyUsage
            {
                Agent = "all",
                Period = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                InputTokens = agent.InputTokens,
                OutputTokens = agent.OutputTokens,
                CacheCreationTokens = agent.CacheCreationTokens,
                CacheReadTokens = agent.CacheReadTokens,
                TotalCost = agent.TotalCost,
                ModelsUsed = rows.Select(r => r.ModelName!).ToList(),
                Metadata = new DailyMetadata { Agents = [AgentName] },
                ModelBreakdowns = rows,
                Agents = [agent]
            };
        }

        /// <summary>Running totals for one model on one day.</summary>
        private sealed class ModelTotals
        {
            private long _input;
            private long _output;
            private long _cacheCreation;
            private long _cacheRead;
            private double _cost;

            public void Add(JsonElement usage)
            {
                _input += ReadLong(usage, "inputTokens");
                _output += ReadLong(usage, "outputTokens");
                _cacheCreation += ReadLong(usage, "cacheWriteTokens");
                _cacheRead += ReadLong(usage, "cacheReadTokens");
                _cost += ReadDouble(usage, "costUsd");
            }

            public ModelBreakdown ToBreakdown(string name) => new()
            {
                ModelName = name,
                InputTokens = _input,
                OutputTokens = _output,
                CacheCreationTokens = _cacheCreation,
                CacheReadTokens = _cacheRead,
                Cost = _cost
            };

            private static long ReadLong(JsonElement element, string name)
                => element.TryGetProperty(name, out var value) && value.TryGetInt64(out var number) ? number : 0;

            private static double ReadDouble(JsonElement element, string name)
                => element.TryGetProperty(name, out var value) && value.TryGetDouble(out var number) ? number : 0;
        }
    }
}
