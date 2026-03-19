using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToProductTypeTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestPropertyCategoryId",
                table: "ProductTypeTemplates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "581cc2d7-707e-488d-b6f4-ca760088efa2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "5c24be9d-c6c2-4375-be7e-da67307888ba");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "3df82e20-9618-44ee-a7c1-a001048ca2f0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "aa88da48-4530-4e4e-95e8-b33bc0d107ef");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "b168c9b3-fa5f-4a7a-91dc-82d967422f48");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTypeTemplates_TestPropertyCategoryId",
                table: "ProductTypeTemplates",
                column: "TestPropertyCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductTypeTemplates_TestPropertyCategories_TestPropertyCategoryId",
                table: "ProductTypeTemplates",
                column: "TestPropertyCategoryId",
                principalTable: "TestPropertyCategories",
                principalColumn: "TestPropertyCategoryId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductTypeTemplates_TestPropertyCategories_TestPropertyCategoryId",
                table: "ProductTypeTemplates");

            migrationBuilder.DropIndex(
                name: "IX_ProductTypeTemplates_TestPropertyCategoryId",
                table: "ProductTypeTemplates");

            migrationBuilder.DropColumn(
                name: "TestPropertyCategoryId",
                table: "ProductTypeTemplates");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "fe9474a4-5482-4b6c-9d1b-a4f3ff38edea");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "616aa5fc-b963-445c-8c08-0013a1e401c9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "bbd7e2db-1359-45af-b9f5-0c370cc22973");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "a7daabc1-5e37-45a1-87f1-48c2ecf5786d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "605fd51e-9ad7-41a6-823c-a3fc03af85ae");
        }
    }
}
