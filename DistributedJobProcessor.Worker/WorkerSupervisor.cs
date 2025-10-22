using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MyWorkerService.Worker
{
    public class WorkerSupervisor
    {
        private readonly List<Worker> _workers;
        private readonly ILogger<WorkerSupervisor> _logger;

        public WorkerSupervisor(List<Worker> workers, ILogger<WorkerSupervisor> logger)
        {
            _workers = workers;
            _logger = logger;
        }

        public void StartAll(CancellationToken token)
        {
            foreach (var worker in _workers)
            {
                if (!worker.IsRunning)
                    worker.StartWorker(token);
            }
        }
    }
}
