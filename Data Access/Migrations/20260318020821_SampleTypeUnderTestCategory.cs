using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SampleTypeUnderTestCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleHistories_Samples_SampleId1",
                table: "SampleHistories");

            migrationBuilder.DropIndex(
                name: "IX_SampleHistories_SampleId1",
                table: "SampleHistories");

            migrationBuilder.DropColumn(
                name: "SampleId1",
                table: "SampleHistories");

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "TestPropertyCategories",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 10, "Automotive Typical" });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 10, "Hydraulic Typical" });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 10, "Industrial Typical" });

            migrationBuilder.CreateIndex(
                name: "IX_TestPropertyCategories_ProductTypeId",
                table: "TestPropertyCategories",
                column: "ProductTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestPropertyCategories_ProductTypes_ProductTypeId",
                table: "TestPropertyCategories",
                column: "ProductTypeId",
                principalTable: "ProductTypes",
                principalColumn: "ProductTypeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestPropertyCategories_ProductTypes_ProductTypeId",
                table: "TestPropertyCategories");

            migrationBuilder.DropIndex(
                name: "IX_TestPropertyCategories_ProductTypeId",
                table: "TestPropertyCategories");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "TestPropertyCategories");

            migrationBuilder.AddColumn<Guid>(
                name: "SampleId1",
                table: "SampleHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "92fce808-bc40-4a19-b71f-570651af37de");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f16cb3ef-8a3c-49c9-aaf5-b281243120f5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "8dc47322-d58d-492c-8497-59bbdeb6d8be");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "5cac7de0-79fe-4589-9127-5df167463699");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1385a5bb-34bd-4786-b19d-a96e8b3b5477");

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1,
                column: "TestPropertyCategoryName",
                value: "Automotive Oil");

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2,
                column: "TestPropertyCategoryName",
                value: "Gear Oil");

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3,
                column: "TestPropertyCategoryName",
                value: "Hydraulic Oil");

            migrationBuilder.CreateIndex(
                name: "IX_SampleHistories_SampleId1",
                table: "SampleHistories",
                column: "SampleId1");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleHistories_Samples_SampleId1",
                table: "SampleHistories",
                column: "SampleId1",
                principalTable: "Samples",
                principalColumn: "SampleId");
        }
    }
}
