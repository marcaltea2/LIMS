using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddOICApprovedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateOICApproved",
                table: "LaboratoryTests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsOICApproved",
                table: "LaboratoryTests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "OICApprovedById",
                table: "LaboratoryTests",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "10a55fd8-35fd-45dc-8d88-01fac3e46d11");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "d3884ef4-0413-4d0f-a53a-38f909ebe786");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "87cf6bfd-6f5d-4603-813f-cf32e9b4c21c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "d67e32f8-97dd-4527-8f20-59437ea9765f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "d97c6037-429e-428a-b488-e46506333aa4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "489af500-8e68-41d9-874f-c1732c233b75");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_OICApprovedById",
                table: "LaboratoryTests",
                column: "OICApprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_OICApprovedById",
                table: "LaboratoryTests",
                column: "OICApprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_OICApprovedById",
                table: "LaboratoryTests");

            migrationBuilder.DropIndex(
                name: "IX_LaboratoryTests_OICApprovedById",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "DateOICApproved",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "IsOICApproved",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "OICApprovedById",
                table: "LaboratoryTests");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "1245fc26-bf7d-48ff-bcbc-2000fa08ce2d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "079d0518-4925-4811-a519-803a04ae4c07");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a1fe886a-465c-4725-9e36-cde01fa21d8f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "de9f1068-5fbc-45b8-8e13-4c8f0e8eda64");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "07ec538c-ed21-4895-aa94-708f1f518e7f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "a7ad29a4-20f0-42a5-bd8e-27cba18ceea4");
        }
    }
}
