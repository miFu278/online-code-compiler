// Infrastructure/Execution/DockerCodeExecutor.cs
using CodeCompiler.Application.Interfaces;
using CodeCompiler.Domain;
using Docker.DotNet;
using Docker.DotNet.Models;
using Microsoft.Extensions.Logging;
using System.Text;

namespace CodeCompiler.Infrastructure.Execution
{
    public class DockerCodeExecutor : ICodeExecutor
    {
        private readonly DockerClient _dockerClient;
        private readonly ILogger<DockerCodeExecutor> _logger;
        private readonly Dictionary<string, string> _languageImages = new()
        {
            { "Python", "python:3.11-alpine" },
            { "JavaScript", "node:18-alpine" },
            { "CSharp", "mcr.microsoft.com/dotnet/sdk:8.0-alpine" },
            { "Java", "openjdk:17-alpine" }
        };

        public DockerCodeExecutor(ILogger<DockerCodeExecutor> logger)
        {
            _dockerClient = new DockerClientConfiguration().CreateClient();
            _logger = logger;
        }

        public async Task<CodeExecution> ExecuteAsync(
            string code,
            string language,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting code execution for language: {Language}", language);
            
            var execution = new CodeExecution
            {
                Language = language,
                SourceCode = code,
                Status = ExecutionStatus.Running,
                StartTime = DateTime.UtcNow,
                LinesOfCode = code.Split('\n').Length
            };

            try
            {
                _logger.LogInformation("Executing code in Docker container...");
                var output = await ExecuteInDockerAsync(code, language, cancellationToken);

                _logger.LogInformation("Docker execution completed. Output length: {OutputLength}, Error length: {ErrorLength}", 
                    output.StandardOutput?.Length ?? 0, output.StandardError?.Length ?? 0);

                execution.Output = output.StandardOutput;
                execution.Error = output.StandardError;
                execution.Status = string.IsNullOrEmpty(output.StandardError)
                    ? ExecutionStatus.Completed
                    : ExecutionStatus.Failed;
                execution.EndTime = DateTime.UtcNow;
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Code execution timeout");
                execution.Status = ExecutionStatus.Timeout;
                execution.Error = "Execution timeout (30 seconds limit)";
                execution.EndTime = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing code in Docker");
                execution.Status = ExecutionStatus.Failed;
                execution.Error = ex.Message;
                execution.EndTime = DateTime.UtcNow;
            }

            return execution;
        }

        private async Task<(string StandardOutput, string StandardError)> ExecuteInDockerAsync(
            string code,
            string language,
            CancellationToken cancellationToken)
        {
            if (!_languageImages.TryGetValue(language, out var image))
                throw new NotSupportedException($"Language {language} is not supported");

            _logger.LogInformation("Using Docker image: {Image}", image);

            // Pull image if not exists
            await EnsureImageExistsAsync(image);

            // Prepare command based on language
            var (fileName, command) = PrepareExecutionCommand(code, language);
            _logger.LogInformation("Command prepared: {Command}", string.Join(" ", command));

            // Create container with security restrictions
            _logger.LogInformation("Creating Docker container...");
            var createResponse = await _dockerClient.Containers.CreateContainerAsync(
                new CreateContainerParameters
                {
                    Image = image,
                    Cmd = command,
                    HostConfig = new HostConfig
                    {
                        Memory = 128 * 1024 * 1024, // 128MB limit
                        MemorySwap = 128 * 1024 * 1024,
                        NanoCPUs = 1_000_000_000, // 1 CPU core
                        NetworkMode = "none", // No network access
                        ReadonlyRootfs = false,
                        SecurityOpt = new List<string> { "no-new-privileges" },
                        PidsLimit = 50
                    },
                    NetworkingConfig = new NetworkingConfig
                    {
                        EndpointsConfig = new Dictionary<string, EndpointSettings>()
                    }
                },
                cancellationToken
            );

            var containerId = createResponse.ID;
            _logger.LogInformation("Container created with ID: {ContainerId}", containerId);

            try
            {
                // Start container
                _logger.LogInformation("Starting container {ContainerId}...", containerId);
                await _dockerClient.Containers.StartContainerAsync(
                    containerId,
                    new ContainerStartParameters(),
                    cancellationToken
                );

                _logger.LogInformation("Container started, waiting for completion...");
                // Wait for completion
                var waitResponse = await _dockerClient.Containers.WaitContainerAsync(
                    containerId,
                    cancellationToken
                );

                _logger.LogInformation("Container completed with status code: {StatusCode}", waitResponse.StatusCode);

                // Get logs (new API with tty flag)
                _logger.LogInformation("Fetching container logs...");
                var logs = await _dockerClient.Containers.GetContainerLogsAsync(
                    containerId,
                    tty: false,
                    new ContainerLogsParameters
                    {
                        ShowStdout = true,
                        ShowStderr = true
                    },
                    cancellationToken
                );

                // Read and demultiplex logs properly
                var (stdout, stderr) = await ReadLogsAsync(logs);
                _logger.LogInformation("Logs retrieved successfully");

                return (stdout, stderr);
            }
            finally
            {
                // Cleanup container
                try
                {
                    await _dockerClient.Containers.RemoveContainerAsync(
                        containerId,
                        new ContainerRemoveParameters { Force = true },
                        CancellationToken.None
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to remove container {ContainerId}", containerId);
                }
            }
        }

        private async Task EnsureImageExistsAsync(string image)
        {
            var images = await _dockerClient.Images.ListImagesAsync(
                new ImagesListParameters
                {
                    Filters = new Dictionary<string, IDictionary<string, bool>>
                    {
                        ["reference"] = new Dictionary<string, bool> { [image] = true }
                    }
                }
            );

            if (!images.Any())
            {
                await _dockerClient.Images.CreateImageAsync(
                    new ImagesCreateParameters { FromImage = image },
                    null,
                    new Progress<JSONMessage>()
                );
            }
        }

        private (string fileName, List<string> command) PrepareExecutionCommand(string code, string language)
        {
            // Use base64 encoding to safely pass code to container
            var base64Code = Convert.ToBase64String(Encoding.UTF8.GetBytes(code));
            
            return language switch
            {
                "Python" => ("script.py", new List<string>
                {
                    "/bin/sh", "-c",
                    $"echo '{base64Code}' | base64 -d > /tmp/script.py && python /tmp/script.py"
                }),
                "JavaScript" => ("script.js", new List<string>
                {
                    "/bin/sh", "-c",
                    $"echo '{base64Code}' | base64 -d > /tmp/script.js && node /tmp/script.js"
                }),
                "CSharp" => ("Program.cs", new List<string>
                {
                    "/bin/sh", "-c",
                    $"echo '{base64Code}' | base64 -d > /tmp/Program.cs && dotnet script /tmp/Program.cs"
                }),
                "Java" => ("Main.java", new List<string>
                {
                    "/bin/sh", "-c",
                    $"echo '{base64Code}' | base64 -d > /tmp/Main.java && cd /tmp && javac Main.java && java Main"
                }),
                _ => throw new NotSupportedException($"Language {language} is not supported")
            };
        }

        private async Task<(string stdout, string stderr)> ReadLogsAsync(MultiplexedStream? logStream)
        {
            var stdout = new StringBuilder();
            var stderr = new StringBuilder();

            if (logStream == null)
            {
                _logger.LogWarning("Log stream is null");
                return (string.Empty, string.Empty);
            }

            using var stdoutStream = new MemoryStream();
            using var stderrStream = new MemoryStream();

            try
            {
                // Proper demultiplexing of Docker logs (with stdin = null)
                // Note: Docker.DotNet has stdout and stderr swapped in some versions
                await logStream.CopyOutputToAsync(null, stdoutStream, stderrStream, CancellationToken.None);

                stdoutStream.Seek(0, SeekOrigin.Begin);
                stderrStream.Seek(0, SeekOrigin.Begin);

                using (var reader = new StreamReader(stdoutStream))
                    stdout.Append(await reader.ReadToEndAsync());

                using (var reader = new StreamReader(stderrStream))
                    stderr.Append(await reader.ReadToEndAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading logs from stream");
            }

            return (stdout.ToString(), stderr.ToString());
        }


        public Task<CodeExecution> GetExecutionStatusAsync(Guid executionId)
        {
            throw new NotImplementedException("Use repository to get status");
        }
    }
}
