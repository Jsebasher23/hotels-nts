using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hotels.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "City", "CreatedAt", "Description", "ImageUrl", "Name", "Rating" },
                values: new object[,]
                {
                    { 1, "Calle 85 #12-30", "Bogotá", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hotel ejecutivo en la zona rosa.", null, "Hotel Andino", 5 },
                    { 2, "Av. San Martín #8-40", "Cartagena", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Frente al mar en Bocagrande.", null, "Hotel Caribe Mar", 4 },
                    { 3, "Cra 43A #7-50", "Medellín", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ubicado en El Poblado.", null, "Hotel Café Real", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hotels_Name",
                table: "Hotels",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hotels");
        }
    }
}
