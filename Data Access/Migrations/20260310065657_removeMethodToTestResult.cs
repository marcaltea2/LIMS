using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class removeMethodToTestResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestResults_TestPropertyMethods_TestPropertyMethodId",
                table: "TestResults");

            migrationBuilder.DropIndex(
                name: "IX_TestResults_TestPropertyMethodId",
                table: "TestResults");

            migrationBuilder.DropColumn(
                name: "TestPropertyMethodId",
                table: "TestResults");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "7908667f-74fc-4d18-96f6-e03941933910");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "3e06195d-4144-4f40-a083-07cdcbcc6481");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "4de185c5-44c8-41a3-8a43-fca08958891b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "45fe8517-ddf3-470c-ac57-ef0cb1335a13");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7634a7c8-8738-4677-b6c2-aa5ec23d9682");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_TestPropertyMethodId",
                table: "TestResults",
                column: "TestPropertyMethodId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestResults_TestPropertyMethods_TestPropertyMethodId",
                table: "TestResults",
                column: "TestPropertyMethodId",
                principalTable: "TestPropertyMethods",
                principalColumn: "TestPropertyMethodId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
