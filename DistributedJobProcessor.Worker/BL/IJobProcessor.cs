using System;
using System.Threading;
using System.Threading.Tasks;

namespace MyWorkerService.BL
{
    public interface IJobProcessor
    {
        Task ProcessNextJobAsync(Guid workerId, string containerName, CancellationToken token);
    }
}
