using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTestPropertyIdinLabTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "d4083483-e04a-45cf-b0ad-9e18d60a36eb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "b50816fa-ac03-44e6-be10-ea6ac50167cd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c2586ab3-5957-414c-bebd-f66a4a300671");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "2944d3b8-23c6-4ea2-9d37-bdecbc3eef74");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "a014117a-bed6-4193-b337-42be048dd4f4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                value: "6617a57d-8fdc-4a93-8404-705a91994538");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f86ec2ac-747b-45b2-8b8f-142698f8accb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c3312b58-f6ef-474b-a90a-253cb175b110");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "61a0b690-a2e6-4446-819f-c887f48f72c7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "6aa42b52-4fab-4bde-b9e8-88016e4c79a2");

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
    }
}
