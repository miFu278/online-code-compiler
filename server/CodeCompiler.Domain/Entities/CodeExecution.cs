namespace CodeCompiler.Domain
{
    public class CodeExecution
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = default!;
        public string SourceCode { get; set; } = default!;
        public ExecutionStatus Status { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Output { get; set; }
        public string? Error { get; set; }
        public int LinesOfCode { get; set; }
        public TimeSpan ExecutionTime => EndTime.HasValue
            ? EndTime.Value - StartTime
            : DateTime.UtcNow - StartTime;
    }

    public enum ExecutionStatus
    {
        Pending,
        Running,
        Completed,
        Failed,
        Timeout
    }

    public enum SupportedLanguage
    {
        Python,
        Java,
        CSharp,
        JavaScript
    }
}