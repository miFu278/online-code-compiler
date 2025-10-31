using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeCompiler.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "code_executions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    language = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    source_code = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    start_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    end_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    output = table.Column<string>(type: "text", nullable: true),
                    error = table.Column<string>(type: "text", nullable: true),
                    lines_of_code = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_code_executions", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_code_executions_language",
                table: "code_executions",
                column: "language");

            migrationBuilder.CreateIndex(
                name: "ix_code_executions_start_time",
                table: "code_executions",
                column: "start_time");

            migrationBuilder.CreateIndex(
                name: "ix_code_executions_status",
                table: "code_executions",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "code_executions");
        }
    }
}
