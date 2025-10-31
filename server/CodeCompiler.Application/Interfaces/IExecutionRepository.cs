using CodeCompiler.Domain;

namespace CodeCompiler.Application.Interfaces
{
    public interface IExecutionRepository
    {
        Task<CodeExecution> CreateAsync(CodeExecution execution);
        Task<CodeExecution> UpdateAsync(CodeExecution execution);
        Task<CodeExecution> GetByIdAsync(Guid id);
        Task<IEnumerable<CodeExecution>> GetAllAsync();
        Task<IEnumerable<CodeExecution>> GetByStatusAsync(ExecutionStatus status);
    }
}
