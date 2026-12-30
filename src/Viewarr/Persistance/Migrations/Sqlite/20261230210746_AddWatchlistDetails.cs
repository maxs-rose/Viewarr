using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.Sqlite;

/// <inheritdoc />
public partial class _20261230210746_AddWatchlistDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DELETE FROM "Watchlists";""");

        migrationBuilder.AddColumn<string>(
            name: "PosterPath",
            schema: "viewarr",
            table: "Watchlists",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ReleaseDate",
            schema: "viewarr",
            table: "Watchlists",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Title",
            schema: "viewarr",
            table: "Watchlists",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PosterPath",
            schema: "viewarr",
            table: "Watchlists");

        migrationBuilder.DropColumn(
            name: "ReleaseDate",
            schema: "viewarr",
            table: "Watchlists");

        migrationBuilder.DropColumn(
            name: "Title",
            schema: "viewarr",
            table: "Watchlists");
    }
}
