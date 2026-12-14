namespace Asalapanlas.CcUsage.Application.Errors
{
    /// <summary>Expected failure whose message can be shown to the user.</summary>
    public class CcUsageException : Exception
    {
        public CcUsageException(string message)
            : base(message)
        {
        }

        public CcUsageException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    /// <summary>The ccusage command finished with a non-zero exit code.</summary>
    public sealed class CcUsageCommandException : CcUsageException
    {
        public CcUsageCommandException(int exitCode, string message)
            : base(message)
        {
            ExitCode = exitCode;
        }

        public int ExitCode { get; }
    }
}
