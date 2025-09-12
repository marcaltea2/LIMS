using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class LaboratoryTestsChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "LaboratoryTests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "LaboratoryTests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "LaboratoryTests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "LaboratoryTests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "206f49f3-fde7-4b85-97ba-8c7102689034");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7b7e9a22-d6dd-4585-b271-c0e587a5a984");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "d95bec26-60df-4ad7-8cdc-cb2698cbf20a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "a3fc60cb-fded-41b3-a5f6-652463cc30fa");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "d46cfd9b-477a-4de3-b871-3b83489911c3");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_CreatedBy",
                table: "LaboratoryTests",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_ModifiedBy",
                table: "LaboratoryTests",
                column: "ModifiedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_CreatedBy",
                table: "LaboratoryTests",
                column: "CreatedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_ModifiedBy",
                table: "LaboratoryTests",
                column: "ModifiedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_CreatedBy",
                table: "LaboratoryTests");

            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_AspNetUsers_ModifiedBy",
                table: "LaboratoryTests");

            migrationBuilder.DropIndex(
                name: "IX_LaboratoryTests_CreatedBy",
                table: "LaboratoryTests");

            migrationBuilder.DropIndex(
                name: "IX_LaboratoryTests_ModifiedBy",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "LaboratoryTests");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "7b4342ef-468a-478a-bbf3-24321c8710f2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "0ee27e0b-8ca4-4cea-be68-21f65d006e12");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "f77dc5d5-f226-4adb-beab-67fedbfc00ee");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "2a3db7d8-42ae-4114-babd-14828a79dfc2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "4278587a-ee65-44ea-956c-06a3a71a6f01");
        }
    }
}
