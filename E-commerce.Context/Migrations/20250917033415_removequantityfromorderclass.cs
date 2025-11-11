using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_commerce.Context.Migrations
{
    /// <inheritdoc />
    public partial class removequantityfromorderclass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 9, 7, 6, 34, 14, 310, DateTimeKind.Local).AddTicks(4321));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 9, 12, 6, 34, 14, 310, DateTimeKind.Local).AddTicks(4392));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "OrderDate",
                value: new DateTime(2025, 9, 15, 6, 34, 14, 310, DateTimeKind.Local).AddTicks(4397));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "OrderDate", "Quantity" },
                values: new object[] { new DateTime(2025, 9, 7, 3, 29, 52, 88, DateTimeKind.Local).AddTicks(7809), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "OrderDate", "Quantity" },
                values: new object[] { new DateTime(2025, 9, 12, 3, 29, 52, 88, DateTimeKind.Local).AddTicks(7854), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "OrderDate", "Quantity" },
                values: new object[] { new DateTime(2025, 9, 15, 3, 29, 52, 88, DateTimeKind.Local).AddTicks(7857), 0 });
        }
    }
}
