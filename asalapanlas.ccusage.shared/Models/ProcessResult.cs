namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Exit code plus stdout and stderr captured separately.</summary>
    public sealed record ProcessResult(int ExitCode, string StandardOutput, string StandardError);
}
