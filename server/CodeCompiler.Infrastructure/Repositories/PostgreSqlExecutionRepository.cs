using CodeCompiler.Application.Interfaces;
using CodeCompiler.Domain;
using CodeCompiler.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CodeCompiler.Infrastructure.Repositories
{
    public class PostgreSqlExecutionRepository(ApplicationDbContext context, ILogger<PostgreSqlExecutionRepository> logger) : IExecutionRepository
    {
        private readonly ApplicationDbContext _context = context;
        private readonly ILogger<PostgreSqlExecutionRepository> _logger = logger;

        public async Task<CodeExecution> CreateAsync(CodeExecution execution)
        {
            try
            {
                await _context.Executions.AddAsync(execution);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created execution {ExecutionId}", execution.Id);
                return execution;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating execution {ExecutionId}", execution.Id);
                throw;
            }
        }

        public async Task<CodeExecution> UpdateAsync(CodeExecution execution)
        {
            try
            {
                _context.Executions.Update(execution);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated execution {ExecutionId}", execution.Id);
                return execution;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating execution {ExecutionId}", execution.Id);
                throw;
            }
        }

        public async Task<CodeExecution> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Executions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == id)
                    ?? throw new KeyNotFoundException($"Execution with Id {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting execution {ExecutionId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<CodeExecution>> GetAllAsync()
        {
            try
            {
                return await _context.Executions
                    .AsNoTracking()
                    .OrderByDescending(e => e.StartTime)
                    .Take(100) // Limit to recent 100 executions
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all executions");
                throw;
            }
        }

        // Additional useful methods
        public async Task<IEnumerable<CodeExecution>> GetByStatusAsync(ExecutionStatus status)
        {
            return await _context.Executions
                .AsNoTracking()
                .Where(e => e.Status == status)
                .OrderByDescending(e => e.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<CodeExecution>> GetByLanguageAsync(string language)
        {
            return await _context.Executions
                .AsNoTracking()
                .Where(e => e.Language == language)
                .OrderByDescending(e => e.StartTime)
                .Take(50)
                .ToListAsync();
        }

        public async Task<int> GetExecutionCountAsync()
        {
            return await _context.Executions.CountAsync();
        }

        public async Task<Dictionary<string, int>> GetExecutionStatsByLanguageAsync()
        {
            return await _context.Executions
                .GroupBy(e => e.Language)
                .Select(g => new { Language = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Language, x => x.Count);
        }

        public async Task DeleteOldExecutionsAsync(DateTime olderThan)
        {
            var oldExecutions = await _context.Executions
                .Where(e => e.StartTime < olderThan)
                .ToListAsync();

            _context.Executions.RemoveRange(oldExecutions);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted {Count} old executions", oldExecutions.Count);
        }
    }
}
