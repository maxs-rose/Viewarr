using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.Postgres;

/// <inheritdoc />
public partial class _20261227191354_AddJobStorage : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "viewarr");

        migrationBuilder.CreateTable(
            name: "Jobs",
            schema: "viewarr",
            columns: table => new
            {
                TrackingID = table.Column<Guid>(type: "uuid", nullable: false),
                CommandJson = table.Column<string>(type: "text", nullable: false),
                ResultJson = table.Column<string>(type: "text", nullable: true),
                IsCancelled = table.Column<bool>(type: "boolean", nullable: false),
                CommandType = table.Column<string>(type: "text", nullable: false),
                QueueID = table.Column<string>(type: "text", nullable: false),
                ExecuteAfter = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExpireOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                IsComplete = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Jobs", x => x.TrackingID);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Jobs",
            schema: "viewarr");
    }
}
