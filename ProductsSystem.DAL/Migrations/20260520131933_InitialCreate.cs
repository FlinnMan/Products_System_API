using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductsSystem.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Electronics", null },
                    { 2, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Accessories", null },
                    { 3, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Wearables", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Count", "CreatedAt", "Description", "Price", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 2, 120, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Ergonomic wireless mouse", 15.99m, "Wireless Mouse", null },
                    { 2, 2, 75, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "RGB backlit mechanical keyboard", 49.99m, "Mechanical Keyboard", null },
                    { 3, 1, 200, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fast charging adapter", 29.99m, "USB-C Charger", null },
                    { 4, 1, 50, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Over-ear noise cancellation", 89.99m, "Headphones", null },
                    { 5, 3, 30, new DateTime(2026, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fitness tracking smartwatch", 129.99m, "Smartwatch", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
