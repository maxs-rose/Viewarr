using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.SqlServer;

/// <inheritdoc />
public partial class _20261229175058_AddWatchlistAddedDate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "AddedDate",
            schema: "viewarr",
            table: "Watchlists",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AddedDate",
            schema: "viewarr",
            table: "Watchlists");
    }
}
