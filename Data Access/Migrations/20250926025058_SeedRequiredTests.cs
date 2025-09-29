using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedRequiredTests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "5555333d-2b20-42a8-ad10-bc47b79781dd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "589a8459-e2a3-4a98-8fd6-396920a65eab");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "0df51428-afa0-4c63-8458-3cbe0345d4fb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "66e25b60-a158-4b25-9e77-b6df86b73831");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "517886b1-ca40-42a9-b956-a8854cb46dd5");

            migrationBuilder.InsertData(
                table: "RequiredTests",
                columns: new[] { "TestId", "TestName" },
                values: new object[,]
                {
                    { 1, "Density / API Gravity" },
                    { 2, "Viscosity" },
                    { 3, "Flash Point" },
                    { 4, "Pour Point / Cloud Point" },
                    { 5, "Distillation Range (boiling characteristics)" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequiredTests",
                keyColumn: "TestId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RequiredTests",
                keyColumn: "TestId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RequiredTests",
                keyColumn: "TestId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RequiredTests",
                keyColumn: "TestId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RequiredTests",
                keyColumn: "TestId",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a27e5973-d257-4a69-b36c-25e6ccc496b5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7ef2fe54-8d77-4322-99c1-676edbb56ebd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c17493f7-4194-46bd-baa4-3b45343a6a41");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "2eae14cc-6879-446e-8b08-b169aa544485");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7b78328c-f9c2-444e-8850-7d3c3dda751c");
        }
    }
}
