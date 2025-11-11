using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_commerce.Context.Migrations
{
    /// <inheritdoc />
    public partial class removeunitepricefromorderclass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "unitPrice",
                table: "Orders");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                columns: new[] { "OrderDate", "unitPrice" },
                values: new object[] { new DateTime(2025, 9, 7, 6, 34, 14, 310, DateTimeKind.Local).AddTicks(4321), 0m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "OrderDate", "unitPrice" },
                values: new object[] { new DateTime(2025, 9, 12, 6, 34, 14, 310, DateTimeKind.Local).AddTicks(4392), 0m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "OrderDate", "unitPrice" },
                values: new object[] { new DateTime(2025, 9, 15, 6, 34, 14, 310, DateTimeKind.Local).AddTicks(4397), 0m });
        }
    }
}
