using CodeCompiler.Application.DTOs;
using CodeCompiler.Application.Interfaces;

namespace CodeCompiler.Application.UseCases
{
    public class GetExecutionStatusUseCase(IExecutionRepository repository)
    {
        private readonly IExecutionRepository _repository = repository;

        public async Task<ExecutionStatusResponse> GetStatusAsync(Guid id)
        {
            var execution = await _repository.GetByIdAsync(id);
            if (execution == null)
                return null!;

            return new ExecutionStatusResponse
            {
                ExecutionId = execution.Id,
                Status = execution.Status.ToString(),
                StartTime = execution.StartTime,
                TimeRunning = execution.ExecutionTime,
                LinesOfCode = execution.LinesOfCode,
                Error = execution.Error,
                Output = execution.Output
            };
        }
    }
}
