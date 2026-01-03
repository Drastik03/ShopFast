using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopFast.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFieldProductColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_ProductId_Color_Size",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "ProductVariant");

            migrationBuilder.AlterColumn<decimal>(
                name: "ShoeSize",
                table: "ProductVariant",
                type: "decimal(4,1)",
                precision: 4,
                scale: 1,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(4,1)",
                oldPrecision: 4,
                oldScale: 1,
                oldNullable: true,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Material",
                table: "ProductVariant",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ExtraPrice",
                table: "ProductVariant",
                type: "decimal(8,2)",
                precision: 8,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ColorHex",
                table: "ProductVariant",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ColorName",
                table: "ProductVariant",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 17, 8, 38, 157, DateTimeKind.Utc).AddTicks(5984));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 17, 8, 38, 157, DateTimeKind.Utc).AddTicks(7035));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 17, 8, 38, 157, DateTimeKind.Utc).AddTicks(7038));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 17, 8, 38, 157, DateTimeKind.Utc).AddTicks(7041));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 17, 8, 38, 157, DateTimeKind.Utc).AddTicks(7043));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 17, 8, 38, 157, DateTimeKind.Utc).AddTicks(7045));

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_ProductId_ColorName",
                table: "ProductVariant",
                columns: new[] { "ProductId", "ColorName" },
                unique: true,
                filter: "[Size] IS NULL AND [ShoeSize] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_ProductId_ColorName_ShoeSize",
                table: "ProductVariant",
                columns: new[] { "ProductId", "ColorName", "ShoeSize" },
                unique: true,
                filter: "[ShoeSize] IS NOT NULL AND [Size] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_ProductId_ColorName_Size",
                table: "ProductVariant",
                columns: new[] { "ProductId", "ColorName", "Size" },
                unique: true,
                filter: "[Size] IS NOT NULL AND [ShoeSize] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_ProductId_ColorName",
                table: "ProductVariant");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_ProductId_ColorName_ShoeSize",
                table: "ProductVariant");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_ProductId_ColorName_Size",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "ColorHex",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "ColorName",
                table: "ProductVariant");

            migrationBuilder.AlterColumn<decimal>(
                name: "ShoeSize",
                table: "ProductVariant",
                type: "decimal(4,1)",
                precision: 4,
                scale: 1,
                nullable: true,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(4,1)",
                oldPrecision: 4,
                oldScale: 1,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Material",
                table: "ProductVariant",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ExtraPrice",
                table: "ProductVariant",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(8,2)",
                oldPrecision: 8,
                oldScale: 2,
                oldDefaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "ProductVariant",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 16, 30, 13, 216, DateTimeKind.Utc).AddTicks(5414));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 16, 30, 13, 216, DateTimeKind.Utc).AddTicks(6519));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 16, 30, 13, 216, DateTimeKind.Utc).AddTicks(6522));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 16, 30, 13, 216, DateTimeKind.Utc).AddTicks(6524));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 16, 30, 13, 216, DateTimeKind.Utc).AddTicks(6525));

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 1, 1, 16, 30, 13, 216, DateTimeKind.Utc).AddTicks(6527));

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_ProductId_Color_Size",
                table: "ProductVariant",
                columns: new[] { "ProductId", "Color", "Size" },
                unique: true,
                filter: "[Color] IS NOT NULL AND [Size] IS NOT NULL");
        }
    }
}
