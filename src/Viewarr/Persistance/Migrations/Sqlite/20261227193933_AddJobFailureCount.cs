using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.Sqlite;

/// <inheritdoc />
public partial class _20261227193933_AddJobFailureCount : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "FailureCount",
            schema: "viewarr",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FailureCount",
            schema: "viewarr",
            table: "Jobs");
    }
}
