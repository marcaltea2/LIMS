using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class convertTestResultToId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TestMethod",
                table: "TestResults");

            migrationBuilder.DropColumn(
                name: "TestProperty",
                table: "TestResults");

            migrationBuilder.AddColumn<int>(
                name: "TestPropertyId",
                table: "TestResults",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TestPropertyMethodId",
                table: "TestResults",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
                name: "IX_TestResults_TestPropertyId",
                table: "TestResults",
                column: "TestPropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_TestPropertyMethodId",
                table: "TestResults",
                column: "TestPropertyMethodId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_TestProperties_TestPropertyId",
                table: "TestResults",
                column: "TestPropertyId",
                principalTable: "TestProperties",
                principalColumn: "TestPropertyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_TestPropertyMethods_TestPropertyMethodId",
                table: "TestResults",
                column: "TestPropertyMethodId",
                principalTable: "TestPropertyMethods",
                principalColumn: "TestPropertyMethodId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_TestProperties_TestPropertyId",
                table: "TestResults");

            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_TestPropertyMethods_TestPropertyMethodId",
                table: "TestResults");

            migrationBuilder.DropIndex(
                name: "IX_TestResults_TestPropertyId",
                table: "TestResults");

            migrationBuilder.DropIndex(
                name: "IX_TestResults_TestPropertyMethodId",
                table: "TestResults");

            migrationBuilder.DropColumn(
                name: "TestPropertyId",
                table: "TestResults");

            migrationBuilder.DropColumn(
                name: "TestPropertyMethodId",
                table: "TestResults");

            migrationBuilder.AddColumn<string>(
                name: "TestMethod",
                table: "TestResults",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TestProperty",
                table: "TestResults",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
        }
    }
}
