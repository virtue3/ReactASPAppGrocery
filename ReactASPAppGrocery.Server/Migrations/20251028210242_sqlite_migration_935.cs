using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReactASPAppGrocery.Server.Migrations
{
    /// <inheritdoc />
    public partial class sqlite_migration_935 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroceryItemModel_BannerGroceryItemsModel_BannerGroceryItemsModelId",
                table: "GroceryItemModel");

            migrationBuilder.DropIndex(
                name: "IX_GroceryItemModel_BannerGroceryItemsModelId",
                table: "GroceryItemModel");

            migrationBuilder.DropColumn(
                name: "BannerGroceryItemsModelId",
                table: "GroceryItemModel");

            migrationBuilder.AddColumn<string>(
                name: "GroceryItemIds",
                table: "BannerGroceryItemsModel",
                type: "TEXT",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroceryItemIds",
                table: "BannerGroceryItemsModel");

            migrationBuilder.AddColumn<int>(
                name: "BannerGroceryItemsModelId",
                table: "GroceryItemModel",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroceryItemModel_BannerGroceryItemsModelId",
                table: "GroceryItemModel",
                column: "BannerGroceryItemsModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroceryItemModel_BannerGroceryItemsModel_BannerGroceryItemsModelId",
                table: "GroceryItemModel",
                column: "BannerGroceryItemsModelId",
                principalTable: "BannerGroceryItemsModel",
                principalColumn: "Id");
        }
    }
}
