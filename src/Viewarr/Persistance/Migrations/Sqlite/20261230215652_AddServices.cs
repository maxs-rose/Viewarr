using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Viewarr.Persistance.Migrations.Sqlite;

/// <inheritdoc />
public partial class _20261230215652_AddServices : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Services",
            schema: "viewarr",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Hostname = table.Column<string>(type: "TEXT", nullable: false),
                ApiKey = table.Column<string>(type: "TEXT", nullable: false),
                Service = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                Version = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Services", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Services_Service_Name",
            schema: "viewarr",
            table: "Services",
            columns: new[] { "Service", "Name" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Services",
            schema: "viewarr");
    }
}
