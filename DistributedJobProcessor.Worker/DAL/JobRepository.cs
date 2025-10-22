using Dapper;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MyWorkerService.DAL.Models;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace MyWorkerService.DAL
{
    public class JobRepository : IJobRepository
    {
        private readonly string _conn;

        public JobRepository(IConfiguration cfg)
        {
            _conn = cfg.GetConnectionString("DefaultConnection")
                    ?? throw new ArgumentNullException("DefaultConnection");
        }

        public async Task<Job?> GetNextJobForWorkerAsync(Guid workerId, string containerName, CancellationToken token)
        {
            await using var c = new SqlConnection(_conn);
            await c.OpenAsync(token);

            var job = await c.QueryFirstOrDefaultAsync<Job>(
                new CommandDefinition(
                    "GetNextJobForWorker",
                    new { WorkerId = workerId, ContainerName = containerName },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: token
                ));
            return job;
        }

        public async Task UpdateJobStatusAsync(long jobId, string newStatus, CancellationToken token)
        {
            const string sql = @"
UPDATE Jobs
SET Status=@Status,
    CompletedAt = CASE WHEN @Status IN ('Completed','Error') THEN SYSUTCDATETIME() ELSE CompletedAt END
WHERE Id=@Id;";
            await using var c = new SqlConnection(_conn);
            await c.OpenAsync(token);
            await c.ExecuteAsync(new CommandDefinition(sql, new { Status = newStatus, Id = jobId }, cancellationToken: token));
        }

        public async Task UpdateHeartbeatAsync(Guid workerId, string containerName, CancellationToken token)
        {
            const string sql = @"
MERGE WorkerHeartbeat AS target
USING (SELECT @WorkerId AS WorkerId, @ContainerName AS ContainerName) AS source
ON target.WorkerId = source.WorkerId
WHEN MATCHED THEN
    UPDATE SET LastBeat = SYSUTCDATETIME(), ContainerName = source.ContainerName
WHEN NOT MATCHED THEN
    INSERT (WorkerId, ContainerName, LastBeat)
    VALUES (source.WorkerId, source.ContainerName, SYSUTCDATETIME());";
            await using var c = new SqlConnection(_conn);
            await c.OpenAsync(token);
            await c.ExecuteAsync(new CommandDefinition(sql, new { WorkerId = workerId, ContainerName = containerName }, cancellationToken: token));
        }

        public async Task<int> CountActiveWorkersAsync(TimeSpan activeWindow, CancellationToken token)
        {
            const string sql = @"
SELECT COUNT(*) FROM WorkerHeartbeat
WHERE LastBeat > DATEADD(SECOND, -@Seconds, SYSUTCDATETIME());";
            await using var c = new SqlConnection(_conn);
            await c.OpenAsync(token);
            var cnt = await c.ExecuteScalarAsync<int>(new CommandDefinition(sql, new { Seconds = (int)activeWindow.TotalSeconds }, cancellationToken: token));
            return cnt;
        }
    }
}
