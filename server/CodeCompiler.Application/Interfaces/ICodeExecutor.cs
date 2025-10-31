using CodeCompiler.Domain;

namespace CodeCompiler.Application.Interfaces
{
    public interface ICodeExecutor
    {
        Task<CodeExecution> ExecuteAsync(string code, string language, CancellationToken cancellationToken);
        Task<CodeExecution> GetExecutionStatusAsync(Guid executionid);
    }
}
