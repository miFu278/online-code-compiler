using CodeCompiler.Application.DTOs;
using CodeCompiler.Application.UseCases;
using CodeCompiler.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CodeCompiler.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeExecutionController(
        ExecuteCodeUseCase executeUseCase,
        GetExecutionStatusUseCase statusUseCase,
        ILogger<CodeExecutionController> logger
        ) : ControllerBase
    {
        private readonly ExecuteCodeUseCase _executeUseCase = executeUseCase;
        private readonly GetExecutionStatusUseCase _statusUseCase = statusUseCase;
        private readonly ILogger<CodeExecutionController> _logger = logger;

        [HttpPost("execute")]
        public async Task<ActionResult<ExecutionCodeResponse>> ExecuteCode(
            [FromBody] ExecutionCodeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SourceCode))
                return BadRequest("Source code cannot by empty");

            if (string.IsNullOrWhiteSpace(request.Language))
                return BadRequest("Language must be specified");

            var response = await _executeUseCase.ExecuteAsync(request);

            if (response.Status == "Error")
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("status/{executionId}")]
        public async Task<ActionResult<ExecutionStatusResponse>> GetStatus(Guid executionId)
        {
            var status = await _statusUseCase.GetStatusAsync(executionId);

            if (status == null)
                return NotFound($"Execution {executionId} not found");

            return Ok(status);
        }

        [HttpGet("languages")]
        public ActionResult<IEnumerable<string>> GetSupportedLanguages()
        {
            var languages = Enum.GetNames(typeof(SupportedLanguage));
            return Ok(languages);
        }

    }
}
