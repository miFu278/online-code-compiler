using CodeCompiler.Application.DTOs;
using CodeCompiler.Application.Interfaces;
using CodeCompiler.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CodeCompiler.Application.UseCases
{
    public class ExecuteCodeUseCase(
        ICodeExecutor executor, 
        IExecutionRepository repository, 
        IServiceScopeFactory scopeFactory,
        ILogger<ExecuteCodeUseCase> logger)
    {
        private readonly ICodeExecutor _executor = executor;
        private readonly IExecutionRepository _repository = repository;
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly ILogger _logger = logger;

        public async Task<ExecutionCodeResponse> ExecuteAsync(ExecutionCodeRequest request)
        {
            try
            {
                // validate language
                if (!IsLanguageSupported(request.Language))
                {
                    return new ExecutionCodeResponse
                    {
                        Status = "Error",
                        Message = $"Language '{request.Language}' is not supported"
                    };
                }

                // count lines of code
                var linesOfCode = request.SourceCode!.Split('\n').Length;

                // create execution record
                var execution = new CodeExecution
                {
                    Id = Guid.NewGuid(),
                    Language = request.Language!,
                    SourceCode = request.SourceCode,
                    Status = ExecutionStatus.Pending,
                    StartTime = DateTime.UtcNow,
                    LinesOfCode = linesOfCode
                };

                await _repository.CreateAsync(execution);

                var executionId = execution.Id;
                var sourceCode = request.SourceCode;
                var language = request.Language!;

                _ = Task.Run(async () =>
                {
                    // Create a new scope for background task to avoid DbContext disposal issues
                    using var scope = _scopeFactory.CreateScope();
                    var scopedRepository = scope.ServiceProvider.GetRequiredService<IExecutionRepository>();
                    var scopedExecutor = scope.ServiceProvider.GetRequiredService<ICodeExecutor>();

                    try
                    {
                        // Execute code directly - DockerCodeExecutor will set status to Running
                        var result = await scopedExecutor.ExecuteAsync(
                             sourceCode,
                             language,
                             new CancellationTokenSource(TimeSpan.FromSeconds(30)).Token
                         );

                        // Set the execution ID and update once
                        result.Id = executionId;
                        await scopedRepository.UpdateAsync(result);
                        
                        _logger.LogInformation("Code execution completed for {ExecutionId} with status {Status}", 
                            executionId, result.Status);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error executing code for execution {ExecutionId}", executionId);
                        try
                        {
                            var failedExecution = await scopedRepository.GetByIdAsync(executionId);
                            failedExecution.Status = ExecutionStatus.Failed;
                            failedExecution.Error = ex.Message;
                            failedExecution.EndTime = DateTime.UtcNow;
                            await scopedRepository.UpdateAsync(failedExecution);
                        }
                        catch (Exception updateEx)
                        {
                            _logger.LogError(updateEx, "Failed to update execution status for {ExecutionId}", executionId);
                        }
                    }
                });

                return new ExecutionCodeResponse
                {
                    ExecutionId = execution.Id,
                    Status = "Accepted",
                    Message = "Code execution started"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ExecutionCodeUseCase");
                return new ExecutionCodeResponse
                {
                    Status = "Error",
                    Message = ex.Message
                };
            }
        }

        private bool IsLanguageSupported(string? language)
            => Enum.TryParse<SupportedLanguage>(language, true, out _);
    }
}
