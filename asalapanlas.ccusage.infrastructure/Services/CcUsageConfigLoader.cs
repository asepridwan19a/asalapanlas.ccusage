using System.Text.Json;
using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Infrastructure.Services
{
    /// <summary>
    /// Reads ccusage.config.json on every call. A missing file falls back to defaults with a warning.
    /// A malformed or invalid file stops the scan with a message, so a bad value never reaches the command line.
    /// </summary>
    public sealed class CcUsageConfigLoader : ICcUsageConfigLoader
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public async Task<ConfigLoadResult> LoadAsync(string path, CancellationToken cancellationToken)
        {
            var fullPath = Path.GetFullPath(path);
            if (!File.Exists(fullPath))
            {
                return new ConfigLoadResult(new CcUsageSettings(), $"Config file not found, using defaults: {fullPath}");
            }

            var text = await File.ReadAllTextAsync(fullPath, cancellationToken);

            CcUsageSettings? settings;
            try
            {
                settings = JsonSerializer.Deserialize<CcUsageSettings>(text, Options);
            }
            catch (JsonException ex)
            {
                throw new CcUsageException($"Config file is not valid JSON ({fullPath}). {ex.Message}", ex);
            }

            if (settings is null)
            {
                throw new CcUsageException($"Config file is empty ({fullPath}).");
            }

            var validationError = CcUsageSettingsValidator.Validate(settings);
            if (validationError is not null)
            {
                throw new CcUsageException($"Invalid config ({fullPath}): {validationError}");
            }

            return new ConfigLoadResult(settings, null);
        }
    }
}
