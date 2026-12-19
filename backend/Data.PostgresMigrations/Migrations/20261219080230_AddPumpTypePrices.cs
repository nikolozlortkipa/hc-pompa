using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data.PostgresMigrations.Migrations
{
    /// <inheritdoc />
    public partial class AddPumpTypePrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "PumpOperations",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PumpTypePrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsStationary = table.Column<bool>(type: "boolean", nullable: false),
                    DismantleAssemblePrice = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    AdditionalStandingPrice = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    IdlePrice = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PumpTypePrices", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "PumpTypePrices",
                columns: new[] { "Id", "AdditionalStandingPrice", "DismantleAssemblePrice", "IdlePrice", "IsStationary" },
                values: new object[,]
                {
                    { 1, 29.80m, 81.68m, 81.68m, true },
                    { 2, 55m, null, 110m, false }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PumpTypePrices_IsStationary",
                table: "PumpTypePrices",
                column: "IsStationary",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PumpTypePrices");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "PumpOperations");
        }
    }
}
