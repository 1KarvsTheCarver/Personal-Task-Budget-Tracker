using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSearchTasksProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Stored procedures must be created with Sql() — EF has no fluent API for them.
            // We use CREATE OR ALTER so this is safe to re-run.
            //
            // Why a stored procedure instead of LINQ for search?
            // 1. Pre-compiled and cached by SQL Server — faster for complex filters
            // 2. Filtering logic lives in the DB, DBAs can tune the execution plan
            //    without touching C# code
            // 3. Demonstrates a real enterprise pattern
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE usp_SearchTasks
                    @SearchTerm  NVARCHAR(200) = NULL,
                    @Priority    INT           = NULL,
                    @IsCompleted BIT           = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT
                        t.Id,
                        t.Title,
                        t.Description,
                        t.DueDate,
                        t.Priority,
                        t.IsCompleted,
                        t.CreatedAt,
                        t.UpdatedAt
                    FROM TaskItems t
                    WHERE
                        -- If @SearchTerm is NULL, the filter is skipped (show all titles).
                        -- LIKE '%x%' does a contains search.
                        (@SearchTerm  IS NULL OR t.Title       LIKE '%' + @SearchTerm + '%')
                        AND (@Priority    IS NULL OR t.Priority    = @Priority)
                        AND (@IsCompleted IS NULL OR t.IsCompleted = @IsCompleted)

                    ORDER BY t.CreatedAt DESC;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Down() is the rollback — runs when migrations are removed or downgraded.
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS usp_SearchTasks");
        }
    }
}
