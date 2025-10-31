using CodeCompiler.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace CodeCompiler.API.Hubs
{
    public class ExecutionHub(IExecutionRepository repository, ILogger<ExecutionHub> logger) : Hub
    {
        private readonly IExecutionRepository _repository = repository;
        private readonly ILogger<ExecutionHub> _logger = logger;

        public async Task SubscribeToExecution(string executionId)
        {
            if (Guid.TryParse(executionId, out var guid))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, executionId);
                _logger.LogInformation(
                    "Client {ConnectionId} subscribed to execution {ExecutionId}",
                    Context.ConnectionId,
                    executionId
                );

                // Send initial status
                var execution = await _repository.GetByIdAsync(guid);
                if (execution != null)
                {
                    await Clients.Caller.SendAsync("ExecutionStatus", new
                    {
                        executionId = execution.Id,
                        status = execution.Status.ToString(),
                        startTime = execution.StartTime,
                        timeRunning = execution.ExecutionTime,
                        linesOfCode = execution.LinesOfCode,
                        output = execution.Output,
                        error = execution.Error
                    });
                }
            }
        }

        public async Task UnsubscribeFromExecution(string executionId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, executionId);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (exception != null)
            {
                _logger.LogWarning(
                    exception,
                    "Client {ConnectionId} disconnected with error",
                    Context.ConnectionId
                );
            }
            else
            {
                _logger.LogInformation("Client {ConnectionId} disconnected normally", Context.ConnectionId);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
