using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.Postgres;

/// <inheritdoc />
public partial class _20261230210755_AddWatchlistDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DELETE FROM viewarr."Watchlists";""");

        migrationBuilder.AddColumn<string>(
            name: "PosterPath",
            schema: "viewarr",
            table: "Watchlists",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ReleaseDate",
            schema: "viewarr",
            table: "Watchlists",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Title",
            schema: "viewarr",
            table: "Watchlists",
            type: "text",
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
