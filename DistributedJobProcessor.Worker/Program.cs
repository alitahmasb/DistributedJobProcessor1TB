using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyWorkerService.BL;
using MyWorkerService.DAL;
using MyWorkerService.Worker;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole();
    })
    .ConfigureServices((context, services) =>
    {
        // DAL
        services.AddSingleton<IJobRepository, JobRepository>();

        // BL
        services.AddSingleton<IJobProcessor, JobProcessor>();

        // Worker list for Supervisor
        services.AddSingleton(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<Worker>>();
            var processor = provider.GetRequiredService<IJobProcessor>();
            var config = provider.GetRequiredService<IConfiguration>();

            // میخوای چند Worker داشته باشی؟ اینجا 5 تا مثال زده شده
            var workers = new List<Worker>();
            for (int i = 0; i < 5; i++)
            {
                workers.Add(new Worker(logger, processor, config));
            }

            return workers;
        });

        // Supervisor
        services.AddSingleton<WorkerSupervisor>(provider =>
        {
            var workers = provider.GetRequiredService<List<Worker>>();
            var logger = provider.GetRequiredService<ILogger<WorkerSupervisor>>();
            return new WorkerSupervisor(workers, logger);
        });

        // Hosted Service برای Supervisor
        services.AddHostedService<SupervisorHostedService>();
    })
    .Build();

await host.RunAsync();


// ================================
// Hosted Service برای Supervisor
// ================================
public class SupervisorHostedService : IHostedService
{
    private readonly WorkerSupervisor _supervisor;
    private readonly CancellationTokenSource _cts = new();

    public SupervisorHostedService(WorkerSupervisor supervisor)
    {
        _supervisor = supervisor;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        // شروع همه Workerها
        _supervisor.StartAll(_cts.Token);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _cts.Cancel();
        return Task.CompletedTask;
    }
}
