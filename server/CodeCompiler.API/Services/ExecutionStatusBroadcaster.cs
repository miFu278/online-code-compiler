using CodeCompiler.API.Hubs;
using CodeCompiler.Application.Interfaces;
using CodeCompiler.Domain;
using Microsoft.AspNetCore.SignalR;

namespace CodeCompiler.API.Services
{
    public class ExecutionStatusBroadcaster : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHubContext<ExecutionHub> _hubContext;
        private readonly ILogger<ExecutionStatusBroadcaster> _logger;

        public ExecutionStatusBroadcaster(
            IServiceScopeFactory scopeFactory,
            IHubContext<ExecutionHub> hubContext,
            ILogger<ExecutionStatusBroadcaster> logger)
        {
            _scopeFactory = scopeFactory;
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ExecutionStatusBroadcaster started");
            
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var repository = scope.ServiceProvider.GetRequiredService<IExecutionRepository>();
                        
                        var pendingExecutions = await repository.GetByStatusAsync(ExecutionStatus.Pending);
                        var runningExecutions = await repository.GetByStatusAsync(ExecutionStatus.Running);
                        var activeExecutions = pendingExecutions.Concat(runningExecutions).ToList();

                        if (activeExecutions.Any())
                        {
                            _logger.LogDebug("Broadcasting status for {Count} active executions", activeExecutions.Count);
                            
                            foreach (var execution in activeExecutions)
                            {
                                await _hubContext.Clients.Group(execution.Id.ToString())
                                    .SendAsync("ExecutionStatus", new
                                    {
                                        executionId = execution.Id,
                                        status = execution.Status.ToString(),
                                        startTime = execution.StartTime,
                                        timeRunning = execution.ExecutionTime,
                                        linesOfCode = execution.LinesOfCode,
                                        output = execution.Output,
                                        error = execution.Error
                                    }, stoppingToken);
                            }
                        }
                    }

                    await Task.Delay(5000, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error broadcasting execution status");
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }
    }
}
