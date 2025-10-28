using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReactASPAppGrocery.Server.Migrations
{
    /// <inheritdoc />
    public partial class sqlite_migration_817 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BannerGroceryItemsModelId",
                table: "GroceryItemModel",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BannerGroceryItemsModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BannerTitle = table.Column<string>(type: "TEXT", nullable: false),
                    BannerDescription = table.Column<string>(type: "TEXT", nullable: false),
                    BannerImageUri = table.Column<string>(type: "TEXT", nullable: true),
                    BannerStartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BannerEndDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BannerGroceryItemsModel", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroceryItemModel_BannerGroceryItemsModel_BannerGroceryItemsModelId",
                table: "GroceryItemModel");

            migrationBuilder.DropTable(
                name: "BannerGroceryItemsModel");

            migrationBuilder.DropIndex(
                name: "IX_GroceryItemModel_BannerGroceryItemsModelId",
                table: "GroceryItemModel");

            migrationBuilder.DropColumn(
                name: "BannerGroceryItemsModelId",
                table: "GroceryItemModel");
        }
    }
}
