using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class FixDbContextForMethodsandCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestProperties_TestPropertyMethods_TestPropertyMethodId1",
                table: "TestProperties");

            migrationBuilder.DropForeignKey(
                name: "FK_TestProperties_TestPropertytCategories_TestPropertyCategoryId1",
                table: "TestProperties");

            migrationBuilder.DropIndex(
                name: "IX_TestProperties_TestPropertyCategoryId1",
                table: "TestProperties");

            migrationBuilder.DropIndex(
                name: "IX_TestProperties_TestPropertyMethodId1",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "TestPropertyCategoryId1",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "TestPropertyMethodId1",
                table: "TestProperties");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "5ca93454-2876-475e-b461-e3020a782204");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "b2e9f7c9-5209-48b8-bfee-569002735704");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "5a07083d-ab5f-42fa-b8ed-a8d55621970f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "aee6c799-c4df-4f2c-8edb-4f6f5a673c0e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "c8cbb727-725b-488a-8a6a-b3c3474e303d");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestPropertyCategoryId1",
                table: "TestProperties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestPropertyMethodId1",
                table: "TestProperties",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "39ccc172-dda8-4d7c-a8d2-bd18a4c85466");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "1fd3fd23-b752-47c5-92cb-81a3ea8c128f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "bd4fcde6-b557-4cc6-a5d5-417bb396db43");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "eb4b02cc-075b-484e-bc54-7fd628904376");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "4f2bc192-75af-4b4d-a6b3-88fff94cc443");

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 35,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 36,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 37,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 38,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 39,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 40,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_TestProperties_TestPropertyCategoryId1",
                table: "TestProperties",
                column: "TestPropertyCategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_TestProperties_TestPropertyMethodId1",
                table: "TestProperties",
                column: "TestPropertyMethodId1");

            migrationBuilder.AddForeignKey(
                name: "FK_TestProperties_TestPropertyMethods_TestPropertyMethodId1",
                table: "TestProperties",
                column: "TestPropertyMethodId1",
                principalTable: "TestPropertyMethods",
                principalColumn: "TestPropertyMethodId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestProperties_TestPropertytCategories_TestPropertyCategoryId1",
                table: "TestProperties",
                column: "TestPropertyCategoryId1",
                principalTable: "TestPropertytCategories",
                principalColumn: "TestPropertyCategoryId");
        }
    }
}
