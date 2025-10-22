 
using MyWorkerService.DAL.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MyWorkerService.DAL
{
    public interface IJobRepository
    {
        Task<Job?> GetNextJobForWorkerAsync(Guid workerId, string containerName, CancellationToken token);
        Task UpdateJobStatusAsync(long jobId, string newStatus, CancellationToken token);
        Task UpdateHeartbeatAsync(Guid workerId, string containerName, CancellationToken token);
        Task<int> CountActiveWorkersAsync(TimeSpan activeWindow, CancellationToken token);
    }
}
