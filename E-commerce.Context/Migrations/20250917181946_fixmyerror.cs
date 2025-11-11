using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_commerce.Context.Migrations
{
    /// <inheritdoc />
    public partial class fixmyerror : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 9, 7, 21, 19, 45, 855, DateTimeKind.Local).AddTicks(4114));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 9, 12, 21, 19, 45, 855, DateTimeKind.Local).AddTicks(4168));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "OrderDate",
                value: new DateTime(2025, 9, 15, 21, 19, 45, 855, DateTimeKind.Local).AddTicks(4171));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 9, 7, 6, 49, 59, 378, DateTimeKind.Local).AddTicks(4139));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 9, 12, 6, 49, 59, 378, DateTimeKind.Local).AddTicks(4187));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "OrderDate",
                value: new DateTime(2025, 9, 15, 6, 49, 59, 378, DateTimeKind.Local).AddTicks(4190));
        }
    }
}
