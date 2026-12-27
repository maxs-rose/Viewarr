using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.Sqlite;

/// <inheritdoc />
public partial class _20261227190759_AddJobStorage : Migration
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
                TrackingID = table.Column<Guid>(type: "TEXT", nullable: false),
                CommandJson = table.Column<string>(type: "TEXT", nullable: false),
                ResultJson = table.Column<string>(type: "TEXT", nullable: true),
                IsCancelled = table.Column<bool>(type: "INTEGER", nullable: false),
                CommandType = table.Column<string>(type: "TEXT", nullable: false),
                QueueID = table.Column<string>(type: "TEXT", nullable: false),
                ExecuteAfter = table.Column<DateTime>(type: "TEXT", nullable: false),
                ExpireOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                IsComplete = table.Column<bool>(type: "INTEGER", nullable: false)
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
