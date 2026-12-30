using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Viewarr.Persistance.Migrations.Postgres;

/// <inheritdoc />
public partial class _20261230215659_AddServices : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Services",
            schema: "viewarr",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Hostname = table.Column<string>(type: "text", nullable: false),
                ApiKey = table.Column<string>(type: "text", nullable: false),
                Service = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                Version = table.Column<string>(type: "text", nullable: true)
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
