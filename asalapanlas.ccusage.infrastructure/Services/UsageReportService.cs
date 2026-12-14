using System.IO;
using System.Text;
using System.Text.Json;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Infrastructure.Services
{
    /// <summary>Parses, saves, and loads ccusage JSON. The saved file is the raw CLI output, so loading never needs ccusage.</summary>
    public sealed class UsageReportService : IUsageReportService
    {
        private static readonly JsonSerializerOptions ReadOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ScanOutcome Parse(string rawJson)
        {
            if (string.IsNullOrWhiteSpace(rawJson))
            {
                throw new InvalidDataException("ccusage returned no JSON output.");
            }

            UsageReport? report;
            try
            {
                report = JsonSerializer.Deserialize<UsageReport>(rawJson, ReadOptions);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"The output is not valid ccusage JSON. {ex.Message}", ex);
            }

            if (report?.Daily is null)
            {
                throw new InvalidDataException("The JSON does not contain a \"daily\" array.");
            }

            return new ScanOutcome(rawJson, report);
        }

        public string BuildFileName(DateTime timestamp)
            => $"ccusage-daily_{timestamp:yyyyMMdd_HHmmss_fff}.json";

        public string? ValidateOutputFolder(string folder)
        {
            try
            {
                Directory.CreateDirectory(folder);

                // Probe write access; DeleteOnClose removes the probe file when the stream is disposed.
                var probePath = Path.Combine(folder, $".write-test-{Guid.NewGuid():N}.tmp");
                using var probe = new FileStream(probePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
                return null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                return $"Output folder cannot be used: {ex.Message}";
            }
        }

        public async Task SaveAsync(string rawJson, string filePath, CancellationToken cancellationToken)
        {
            var fullPath = Path.GetFullPath(filePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            await File.WriteAllTextAsync(fullPath, rawJson, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), cancellationToken);
        }

        public async Task<ScanOutcome> LoadAsync(string filePath, CancellationToken cancellationToken)
        {
            var text = await File.ReadAllTextAsync(filePath, cancellationToken);
            return Parse(text);
        }
    }
}
