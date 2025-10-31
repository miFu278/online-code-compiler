namespace CodeCompiler.Application.DTOs
{
    public class ExecutionStatusResponse
    {
        public Guid ExecutionId { get; set; }
        public string? Status { get; set; }
        public DateTime? StartTime { get; set; }
        public TimeSpan TimeRunning { get; set; }
        public int LinesOfCode { get; set; }
        public string? Output { get; set; }
        public string? Error { get; set; }
    }
}
