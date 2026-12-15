namespace Asalapanlas.CcUsage.Application.Services
{
    /// <summary>
    /// Formats a raw model name such as "Local AI/google/gemma-4-e4b" as "google/gemma-4-e4b (Local AI)". The part before
    /// the first '/' is split off only when it is a configured model group, so "deepseek/deepseek-v4-flash" stays as is.
    /// </summary>
    public static class ModelDisplayNames
    {
        public static string For(string? modelName, IReadOnlyList<string> groups)
        {
            if (string.IsNullOrWhiteSpace(modelName))
            {
                return "(unknown model)";
            }

            var separator = modelName.IndexOf('/');
            if (separator <= 0 || separator == modelName.Length - 1)
            {
                return modelName;
            }

            var group = modelName[..separator];
            if (!groups.Any(g => string.Equals(g, group, StringComparison.OrdinalIgnoreCase)))
            {
                return modelName;
            }

            var model = modelName[(separator + 1)..];
            return $"{model} ({group})";
        }
    }
}
