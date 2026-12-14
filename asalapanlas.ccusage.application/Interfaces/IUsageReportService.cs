using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Interfaces
{
    /// <summary>Parses, saves, and loads ccusage JSON results.</summary>
    public interface IUsageReportService
    {
        /// <summary>Parses ccusage JSON. Throws InvalidDataException when the text is not a valid daily report.</summary>
        ScanOutcome Parse(string rawJson);

        string BuildFileName(DateTime timestamp);

        /// <summary>Returns an error message when the folder cannot be written to, or null when it is usable.</summary>
        string? ValidateOutputFolder(string folder);

        Task SaveAsync(string rawJson, string filePath, CancellationToken cancellationToken);

        Task<ScanOutcome> LoadAsync(string filePath, CancellationToken cancellationToken);
    }
}
