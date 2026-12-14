using Asalapanlas.CcUsage.Shared.Models;

namespace Asalapanlas.CcUsage.Application.Interfaces
{
    /// <summary>Runs an external process and captures stdout and stderr. Cancelling stops the process tree.</summary>
    public interface IProcessRunner
    {
        Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken);
    }
}
