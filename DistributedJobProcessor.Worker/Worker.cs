using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyWorkerService.BL;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace MyWorkerService.Worker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IJobProcessor _jobProcessor;
        private readonly string _connectionString;

        public Guid WorkerId { get; } = Guid.NewGuid();
        public string ContainerName { get; } = Environment.MachineName;
        public bool IsRunning { get; private set; } = false;

        public Worker(ILogger<Worker> logger, IJobProcessor jobProcessor, IConfiguration config)
        {
            _logger = logger;
            _jobProcessor = jobProcessor;
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public void StartWorker(CancellationToken token)
        {
            if (!IsRunning)
            {
                IsRunning = true;
                _ = ExecuteAsync(token);
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            IsRunning = true;
            _logger.LogInformation("Worker {WorkerId} started in container {Container}", WorkerId, ContainerName);

            _ = Task.Run(() => HeartbeatLoop(stoppingToken), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await _jobProcessor.ProcessNextJobAsync(WorkerId, ContainerName, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in worker {WorkerId}", WorkerId);
                    await Task.Delay(2, stoppingToken);
                }
            }

            IsRunning = false;
        }

        private async Task HeartbeatLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    using var conn = new SqlConnection(_connectionString);
                    using var cmd = new SqlCommand("UpdateWorkerHeartbeat", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@WorkerId", WorkerId);
                    cmd.Parameters.AddWithValue("@ContainerName", ContainerName);

                    await conn.OpenAsync(token);
                    await cmd.ExecuteNonQueryAsync(token);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Heartbeat error");
                }

              //  await Task.Delay(TimeSpan.FromSeconds(30), token);
            }
        }
    }
}
