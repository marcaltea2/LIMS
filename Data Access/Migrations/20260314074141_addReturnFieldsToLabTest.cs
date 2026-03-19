using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class addReturnFieldsToLabTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateReturned",
                table: "LaboratoryTests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReturned",
                table: "LaboratoryTests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReturnedById",
                table: "LaboratoryTests",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a3cc5adf-0513-4edc-aea8-e8b8e822f2c2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "42381791-e0f9-446f-95af-8455365fa23a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "3d459e59-f638-4ea3-83ab-cc878f3d8fe9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "36c02ba8-a81d-4ddd-855d-3d47d45c4122");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "8a0d5926-71c5-438b-8f9b-a959030880ec");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_ReturnedById",
                table: "LaboratoryTests",
                column: "ReturnedById");

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_ReturnedById",
                table: "LaboratoryTests",
                column: "ReturnedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_ReturnedById",
                table: "LaboratoryTests");

            migrationBuilder.DropIndex(
                name: "IX_LaboratoryTests_ReturnedById",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "DateReturned",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "IsReturned",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "ReturnedById",
                table: "LaboratoryTests");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "fa122e40-577f-42f3-82cc-af980bcb038d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "339bec57-89f5-402f-80e2-f5356f6d0217");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "33ec5a89-fa12-4b9d-b292-11ed860d6a73");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "eb069179-7646-4d30-9655-b4c1020ffb6f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "91c76317-ecb8-4027-a05c-a221280d6265");
        }
    }
}
