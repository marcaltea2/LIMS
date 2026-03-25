using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestMethods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f762c8bb-ffaf-45f9-8093-e03252869042");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "ad96ad5e-d76b-4cba-92b5-03285970512b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "3ef457a4-96e2-482e-a58d-b6ffca09e1e5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8bf619d2-e929-4a7a-bf1e-2ddd57a66716");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "9acf97a4-f00a-4eeb-b6e0-df3d5d603a65");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "1aa76470-ac2e-4a7d-b552-3892f66d6efb");

            migrationBuilder.InsertData(
                table: "TestPropertyMethods",
                columns: new[] { "TestPropertyMethodId", "IsActive", "TestPropertyMethodName" },
                values: new object[,]
                {
                    { 1, true, "Visual" },
                    { 2, true, "ASTM D92" },
                    { 3, true, "ASTM D445" },
                    { 4, true, "ASTM D893" },
                    { 5, true, "ASTM D2896" },
                    { 6, true, "ASTM D95" },
                    { 7, true, "ASTM D974" },
                    { 8, true, "ASTM D1500" },
                    { 9, true, "ASTM D1298" },
                    { 10, true, "ASTM D2270" },
                    { 11, true, "ASTM D5185" },
                    { 12, true, "ASTM D4927" },
                    { 13, true, "ASTM D6443" },
                    { 14, true, "Crackle Test" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 14);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "24e2aaf0-1be8-4b5b-9298-a972cc450b1a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "0994fe53-2a55-4656-8e03-8811d87e5896");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "35640948-bceb-4327-88b3-d730fbd4f8ed");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8c450a5d-2e32-4afd-b9e8-e29c979a67c2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1c28b2df-6371-455a-8c8e-c865f2c7625f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "77c5280a-d5a8-4ff7-9042-2ed83b8ef5c3");
        }
    }
}
