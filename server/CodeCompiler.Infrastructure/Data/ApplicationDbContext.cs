using CodeCompiler.Domain;
using Microsoft.EntityFrameworkCore;

namespace CodeCompiler.Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<CodeExecution> Executions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CodeExecution>(entity =>
            {
                entity.ToTable("code_executions");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedNever(); // We generate Guid in application

                entity.Property(e => e.Language)
                    .HasColumnName("language")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.SourceCode)
                    .HasColumnName("source_code")
                    .HasColumnType("text")
                    .IsRequired();

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasConversion<string>() // Store enum as string
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.StartTime)
                    .HasColumnName("start_time")
                    .HasColumnType("timestamp with time zone")
                    .IsRequired();

                entity.Property(e => e.EndTime)
                    .HasColumnName("end_time")
                    .HasColumnType("timestamp with time zone");

                entity.Property(e => e.Output)
                    .HasColumnName("output")
                    .HasColumnType("text");

                entity.Property(e => e.Error)
                    .HasColumnName("error")
                    .HasColumnType("text");

                entity.Property(e => e.LinesOfCode)
                    .HasColumnName("lines_of_code")
                    .IsRequired();

                // Create indexes for better query performance
                entity.HasIndex(e => e.Status)
                    .HasDatabaseName("ix_code_executions_status");

                entity.HasIndex(e => e.StartTime)
                    .HasDatabaseName("ix_code_executions_start_time");

                entity.HasIndex(e => e.Language)
                    .HasDatabaseName("ix_code_executions_language");
            });
        }
    }
}
