namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>An external process to start. Arguments are separate values, never one shell string.</summary>
    public sealed record ProcessRequest(
        string FileName,
        IReadOnlyList<string> Arguments,
        string WorkingDirectory,
        IReadOnlyDictionary<string, string> EnvironmentVariables);
}
