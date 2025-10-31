namespace CodeCompiler.Application.DTOs
{
    public class ExecutionCodeResponse
    {
        public Guid ExecutionId { get; set; }
        public string? Status { get; set; }
        public string? Message { get; set; }
    }
}
