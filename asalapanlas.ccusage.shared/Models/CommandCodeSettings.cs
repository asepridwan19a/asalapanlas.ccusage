using System.Text.Json.Serialization;

namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Values under "commandCode" in <c>ccusage.config.json</c>. Controls whether commandcode.ai logs are merged into the scan result.</summary>
    public sealed record CommandCodeSettings
    {
        /// <summary>When false, the CommandCode logs are not read at all.</summary>
        [JsonPropertyName("enabled")]
        public bool Enabled { get; init; } = true;

        /// <summary>Folder with the CommandCode project logs. Empty uses %USERPROFILE%\.commandcode\projects.</summary>
        [JsonPropertyName("projectsPath")]
        public string? ProjectsPath { get; init; }
    }
}
