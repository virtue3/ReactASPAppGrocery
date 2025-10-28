using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReactASPAppGrocery.Server.Migrations
{
    /// <inheritdoc />
    public partial class sqlite_migration_266 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUri",
                table: "GroceryItemModel",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SaleItemModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GroceryItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    SalePrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SaleDescription = table.Column<string>(type: "TEXT", nullable: false),
                    Store = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleItemModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleItemModel_GroceryItemModel_GroceryItemId",
                        column: x => x.GroceryItemId,
                        principalTable: "GroceryItemModel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemModel_GroceryItemId",
                table: "SaleItemModel",
                column: "GroceryItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleItemModel");

            migrationBuilder.DropColumn(
                name: "ImageUri",
                table: "GroceryItemModel");
        }
    }
}
