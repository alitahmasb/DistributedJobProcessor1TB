using Microsoft.Extensions.Logging;
using MyWorkerService.DAL;
using MyWorkerService.DAL.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MyWorkerService.BL
{
    public class JobProcessor : IJobProcessor
    {
        private readonly IJobRepository _repo;
        private readonly ILogger<JobProcessor> _logger;

        public JobProcessor(IJobRepository repo, ILogger<JobProcessor> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task ProcessNextJobAsync(Guid workerId, string containerName, CancellationToken token)
        {
            var job = await _repo.GetNextJobForWorkerAsync(workerId, containerName, token);
            if (job == null)
            {
                _logger.LogInformation($"[{workerId}] No job available.");
                return;
            }

            _logger.LogInformation($"[{workerId}] Claimed JobId={job.Id}");

            var delay = new Random().Next(10, 60);
            await Task.Delay(delay, token);

            var finalStatus = (new Random().Next(0, 2) == 0) ? "Completed" : "Error";
            await _repo.UpdateJobStatusAsync(job.Id, finalStatus, token);

            _logger.LogInformation($"[{workerId}] Finished JobId={job.Id} with status={finalStatus}");
        }
    }
}
