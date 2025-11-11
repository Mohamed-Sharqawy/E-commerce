using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_commerce.Context.Migrations
{
    /// <inheritdoc />
    public partial class fixtotalamount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "unitPrice",
                table: "Orders",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "OrderDate", "Quantity", "unitPrice" },
                values: new object[] { new DateTime(2025, 9, 5, 2, 9, 47, 129, DateTimeKind.Local).AddTicks(9206), 0, 0m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "OrderDate", "Quantity", "unitPrice" },
                values: new object[] { new DateTime(2025, 9, 10, 2, 9, 47, 129, DateTimeKind.Local).AddTicks(9254), 0, 0m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "OrderDate", "Quantity", "unitPrice" },
                values: new object[] { new DateTime(2025, 9, 13, 2, 9, 47, 129, DateTimeKind.Local).AddTicks(9258), 0, 0m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "unitPrice",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "OrderDate",
                value: new DateTime(2025, 9, 4, 18, 2, 42, 174, DateTimeKind.Local).AddTicks(8410));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "OrderDate",
                value: new DateTime(2025, 9, 9, 18, 2, 42, 174, DateTimeKind.Local).AddTicks(8459));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "OrderDate",
                value: new DateTime(2025, 9, 12, 18, 2, 42, 174, DateTimeKind.Local).AddTicks(8461));
        }
    }
}
