using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopFast.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVariantFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_ProductVariant_VariantId",
                table: "CartItems");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 30, 20, 311, DateTimeKind.Utc).AddTicks(52));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 30, 20, 311, DateTimeKind.Utc).AddTicks(941));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 30, 20, 311, DateTimeKind.Utc).AddTicks(944));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 30, 20, 311, DateTimeKind.Utc).AddTicks(946));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 30, 20, 311, DateTimeKind.Utc).AddTicks(948));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 30, 20, 311, DateTimeKind.Utc).AddTicks(949));

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_ProductVariant_VariantId",
                table: "CartItems",
                column: "VariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_ProductVariant_VariantId",
                table: "CartItems");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 18, 21, 800, DateTimeKind.Utc).AddTicks(5333));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 18, 21, 800, DateTimeKind.Utc).AddTicks(6209));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 18, 21, 800, DateTimeKind.Utc).AddTicks(6212));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 18, 21, 800, DateTimeKind.Utc).AddTicks(6214));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 18, 21, 800, DateTimeKind.Utc).AddTicks(6216));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 13, 3, 18, 21, 800, DateTimeKind.Utc).AddTicks(6217));

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_ProductVariant_VariantId",
                table: "CartItems",
                column: "VariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
