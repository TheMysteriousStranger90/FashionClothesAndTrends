using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FashionClothesAndTrends.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LinkOrderHistoryAndStoreOrderPicture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ItemOrdered_MainPictureUrl",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrderId",
                table: "OrderHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderHistories_OrderId",
                table: "OrderHistories",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderHistories_Orders_OrderId",
                table: "OrderHistories",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");

            // Existing rows. EXEC, because an idempotent script compiles the whole batch before the columns exist.
            // An entry was always written with the order's exact timestamp, so buyer + timestamp identify the order.
            migrationBuilder.Sql("""
                EXEC(N'UPDATE h SET h.OrderId = o.Id
                FROM OrderHistories h
                JOIN AspNetUsers u ON u.Id = h.UserId
                JOIN Orders o ON o.BuyerEmail = u.Email AND CAST(o.OrderDate AS datetime2) = h.OrderDate;');
                """);

            // The picture at purchase time was never stored; the product's current one is the closest there is.
            migrationBuilder.Sql("""
                EXEC(N'UPDATE i SET i.ItemOrdered_MainPictureUrl =
                    (SELECT TOP (1) p.Url FROM ClothingItemPhotos p
                     WHERE p.ClothingItemId = i.ItemOrdered_ClothingItemId
                     ORDER BY p.IsMain DESC, p.Id)
                FROM OrderItems i;');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderHistories_Orders_OrderId",
                table: "OrderHistories");

            migrationBuilder.DropIndex(
                name: "IX_OrderHistories_OrderId",
                table: "OrderHistories");

            migrationBuilder.DropColumn(
                name: "ItemOrdered_MainPictureUrl",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "OrderHistories");
        }
    }
}
