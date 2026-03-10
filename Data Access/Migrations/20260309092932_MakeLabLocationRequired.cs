using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class MakeLabLocationRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_LabLocations_LabLocationId",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<int>(
                name: "LabLocationId",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_LabLocations_LabLocationId",
                table: "AspNetUsers",
                column: "LabLocationId",
                principalTable: "LabLocations",
                principalColumn: "LabLocationId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_LabLocations_LabLocationId",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<int>(
                name: "LabLocationId",
                table: "AspNetUsers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f4b605a6-4d55-4ba5-a4e3-0a8d1da0cf7a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "92780efb-38ee-4a9f-8045-c15d14528c93");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a6a9a113-0a21-4390-ab55-ac17d22e9bec");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "24114ffa-0777-4852-ae73-159e23d2439b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "0e1c7e73-dbe5-4a3e-b9ab-c270b6afe718");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_LabLocations_LabLocationId",
                table: "AspNetUsers",
                column: "LabLocationId",
                principalTable: "LabLocations",
                principalColumn: "LabLocationId");
        }
    }
}
