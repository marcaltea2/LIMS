using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class RequireEquipmentAndAddTestPropertyTo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "EquipmentId",
                table: "LaboratoryTests",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestPropertyId",
                table: "LaboratoryTests",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "aa2786e2-65a9-4dab-8475-15cb5891784d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "963e378f-6187-41a9-a496-1101bf7ee207");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "b2b0eeb5-9299-4301-b831-4b47e972fe71");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "64d4eda3-0877-4bc7-9c46-cc9c2d688f3e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "d055029f-0328-461b-87fc-91a27c550032");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_TestPropertyId",
                table: "LaboratoryTests",
                column: "TestPropertyId");

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_TestProperties_TestPropertyId",
                table: "LaboratoryTests",
                column: "TestPropertyId",
                principalTable: "TestProperties",
                principalColumn: "TestPropertyId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_TestProperties_TestPropertyId",
                table: "LaboratoryTests");

            migrationBuilder.DropIndex(
                name: "IX_LaboratoryTests_TestPropertyId",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "TestPropertyId",
                table: "LaboratoryTests");

            migrationBuilder.AlterColumn<int>(
                name: "EquipmentId",
                table: "LaboratoryTests",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f3766529-56da-4a0a-8e2a-a3a2cb6f8676");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "65fa2dba-4647-48a3-aec7-75cf888d22e6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "1b770f98-5ce9-4dde-9759-55cb98ae6970");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "ee335d80-ede9-4f86-a8b2-2deb3b9066fd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "0d5b9556-a680-4553-b1bc-1205d3c6c3c0");
        }
    }
}
