using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReactASPAppGrocery.Server.Migrations
{
    /// <inheritdoc />
    public partial class sqlite_migration_771 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OriginalPrice",
                table: "SaleItemModel");

            migrationBuilder.DropColumn(
                name: "SalePrice",
                table: "SaleItemModel");

            migrationBuilder.DropColumn(
                name: "Store",
                table: "SaleItemModel");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "GroceryItemModel",
                type: "TEXT",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "GroceryItemModel");

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalPrice",
                table: "SaleItemModel",
                type: "TEXT",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SalePrice",
                table: "SaleItemModel",
                type: "TEXT",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Store",
                table: "SaleItemModel",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
