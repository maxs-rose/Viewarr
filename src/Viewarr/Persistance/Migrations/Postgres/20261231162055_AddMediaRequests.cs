using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.Postgres;

/// <inheritdoc />
public partial class _20261231162055_AddMediaRequests : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MediaRequests",
            schema: "viewarr",
            columns: table => new
            {
                Type = table.Column<int>(type: "integer", nullable: false),
                TmdbId = table.Column<int>(type: "integer", nullable: false),
                ServiceId = table.Column<int>(type: "integer", nullable: false),
                TvdbId = table.Column<int>(type: "integer", nullable: false),
                SonarrId = table.Column<int>(type: "integer", nullable: false),
                QualityProfile = table.Column<int>(type: "integer", nullable: false),
                FolderPath = table.Column<string>(type: "text", nullable: false),
                Seasons = table.Column<int[]>(type: "integer[]", nullable: false),
                AddedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                ReleaseDate = table.Column<string>(type: "text", nullable: true),
                PosterPath = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MediaRequests", x => new { x.TmdbId, x.Type, x.ServiceId });
                table.ForeignKey(
                    name: "FK_MediaRequests_Services_ServiceId",
                    column: x => x.ServiceId,
                    principalSchema: "viewarr",
                    principalTable: "Services",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MediaRequests_ServiceId",
            schema: "viewarr",
            table: "MediaRequests",
            column: "ServiceId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MediaRequests",
            schema: "viewarr");
    }
}
