using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.SqlServer;

/// <inheritdoc />
public partial class _20261227191350_AddJobStorage : Migration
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
                TrackingID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CommandJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ResultJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsCancelled = table.Column<bool>(type: "bit", nullable: false),
                CommandType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                QueueID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ExecuteAfter = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpireOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsComplete = table.Column<bool>(type: "bit", nullable: false)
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
