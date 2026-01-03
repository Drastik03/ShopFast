using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopFast.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_ProductId_Color_Size",
                table: "ProductVariant");

            migrationBuilder.AlterColumn<string>(
                name: "Size",
                table: "ProductVariant",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "ProductVariant",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 3, 12, 660, DateTimeKind.Utc).AddTicks(1131));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 3, 12, 660, DateTimeKind.Utc).AddTicks(2072));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 3, 12, 660, DateTimeKind.Utc).AddTicks(2076));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 3, 12, 660, DateTimeKind.Utc).AddTicks(2078));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 3, 12, 660, DateTimeKind.Utc).AddTicks(2080));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 0, 3, 12, 660, DateTimeKind.Utc).AddTicks(2081));

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_ProductId_Color_Size",
                table: "ProductVariant",
                columns: new[] { "ProductId", "Color", "Size" },
                unique: true,
                filter: "[Color] IS NOT NULL AND [Size] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_ProductId_Color_Size",
                table: "ProductVariant");

            migrationBuilder.AlterColumn<string>(
                name: "Size",
                table: "ProductVariant",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "ProductVariant",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 31, 23, 56, 38, 291, DateTimeKind.Utc).AddTicks(9562));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 31, 23, 56, 38, 292, DateTimeKind.Utc).AddTicks(508));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 31, 23, 56, 38, 292, DateTimeKind.Utc).AddTicks(511));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 31, 23, 56, 38, 292, DateTimeKind.Utc).AddTicks(512));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 31, 23, 56, 38, 292, DateTimeKind.Utc).AddTicks(514));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 31, 23, 56, 38, 292, DateTimeKind.Utc).AddTicks(516));

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_ProductId_Color_Size",
                table: "ProductVariant",
                columns: new[] { "ProductId", "Color", "Size" },
                unique: true);
        }
    }
}
