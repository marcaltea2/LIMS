using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class FixTestPropertyCategoriesTableNameandTestRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Samples_RequiredTests_RequiredTestId",
                table: "Samples");

            migrationBuilder.DropForeignKey(
                name: "FK_TestProperties_TestPropertytCategories_TestPropertyCategoryId",
                table: "TestProperties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestPropertytCategories",
                table: "TestPropertytCategories");

            migrationBuilder.RenameTable(
                name: "TestPropertytCategories",
                newName: "TestPropertyCategories");

            migrationBuilder.RenameColumn(
                name: "RequiredTestId",
                table: "Samples",
                newName: "TestPropertyCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Samples_RequiredTestId",
                table: "Samples",
                newName: "IX_Samples_TestPropertyCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestPropertyCategories",
                table: "TestPropertyCategories",
                column: "TestPropertyCategoryId");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "370e02f9-11ed-4270-91d3-574907b25989");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "ba9a7003-544e-4daf-95a0-e78edf574373");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c4fc2952-c731-4c38-a38f-6b55e9831bf1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e82ad936-9550-41b6-9a50-bd1c12ba1367");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "6cd79ae5-983f-45ec-97fc-60df4c07ed4c");

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_TestPropertyCategories_TestPropertyCategoryId",
                table: "Samples",
                column: "TestPropertyCategoryId",
                principalTable: "TestPropertyCategories",
                principalColumn: "TestPropertyCategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestProperties_TestPropertyCategories_TestPropertyCategoryId",
                table: "TestProperties",
                column: "TestPropertyCategoryId",
                principalTable: "TestPropertyCategories",
                principalColumn: "TestPropertyCategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Samples_TestPropertyCategories_TestPropertyCategoryId",
                table: "Samples");

            migrationBuilder.DropForeignKey(
                name: "FK_TestProperties_TestPropertyCategories_TestPropertyCategoryId",
                table: "TestProperties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TestPropertyCategories",
                table: "TestPropertyCategories");

            migrationBuilder.RenameTable(
                name: "TestPropertyCategories",
                newName: "TestPropertytCategories");

            migrationBuilder.RenameColumn(
                name: "TestPropertyCategoryId",
                table: "Samples",
                newName: "RequiredTestId");

            migrationBuilder.RenameIndex(
                name: "IX_Samples_TestPropertyCategoryId",
                table: "Samples",
                newName: "IX_Samples_RequiredTestId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TestPropertytCategories",
                table: "TestPropertytCategories",
                column: "TestPropertyCategoryId");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "875b556e-b7c0-43d7-b1e5-947291479db4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "bd80eb05-c982-4b0a-8508-7f52873b0db1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "83e75d84-a217-4f1c-af48-2bba53f3980c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "f60a35cd-68fa-46eb-8932-e17977ea6681");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "46d1ac9c-c804-4d40-9f38-b9068eec5fb6");

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_RequiredTests_RequiredTestId",
                table: "Samples",
                column: "RequiredTestId",
                principalTable: "RequiredTests",
                principalColumn: "TestId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestProperties_TestPropertytCategories_TestPropertyCategoryId",
                table: "TestProperties",
                column: "TestPropertyCategoryId",
                principalTable: "TestPropertytCategories",
                principalColumn: "TestPropertyCategoryId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
