using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.InsertData(
                table: "TestPropertyCategories",
                columns: new[] { "TestPropertyCategoryId", "IsActive", "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[,]
                {
                    { 1, true, 1, "Automotive Oil" },
                    { 2, true, 1, "Gear Oil" },
                    { 3, true, 1, "Hydraulic Oil" },
                    { 4, true, 1, "Industrial Oil" },
                    { 5, true, 1, "Marine Oil" },
                    { 6, true, 1, "Specialty Products" },
                    { 7, true, 1, "Industial Oil" },
                    { 8, true, 1, "Process Oil" },
                    { 9, true, 1, "After Market" },
                    { 10, true, 1, "Pbase Product" },
                    { 11, true, 1, "Asphalt Based" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 11);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "bf93e08e-1958-4a26-b20e-f3ec4c18cc72");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "983bb56c-c07a-4313-ab14-6f31135c2623");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "bfe2e59e-1332-4cc4-8469-7ac5510c39f6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "f45f4bc9-8301-49f0-b3e2-08c7e92f88f4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "8bccafcd-0107-48de-858f-a11c0bba06e3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "46a80dc8-f255-4ffe-94d3-57f711d75786");
        }
    }
}
