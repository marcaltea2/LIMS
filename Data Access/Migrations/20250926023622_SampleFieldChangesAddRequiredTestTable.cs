using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SampleFieldChangesAddRequiredTestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TestRequired",
                table: "Samples",
                newName: "Remarks");

            migrationBuilder.AlterColumn<string>(
                name: "SampleSource",
                table: "Samples",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Samples",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateReceived",
                table: "Samples",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateReturned",
                table: "Samples",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReceived",
                table: "Samples",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsReturned",
                table: "Samples",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReceivedById",
                table: "Samples",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequiredTestId",
                table: "Samples",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ReturnedById",
                table: "Samples",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RequiredTests",
                columns: table => new
                {
                    TestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequiredTests", x => x.TestId);
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a27e5973-d257-4a69-b36c-25e6ccc496b5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7ef2fe54-8d77-4322-99c1-676edbb56ebd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c17493f7-4194-46bd-baa4-3b45343a6a41");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "2eae14cc-6879-446e-8b08-b169aa544485");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7b78328c-f9c2-444e-8850-7d3c3dda751c");

            migrationBuilder.CreateIndex(
                name: "IX_Samples_ReceivedById",
                table: "Samples",
                column: "ReceivedById");

            migrationBuilder.CreateIndex(
                name: "IX_Samples_RequiredTestId",
                table: "Samples",
                column: "RequiredTestId");

            migrationBuilder.CreateIndex(
                name: "IX_Samples_ReturnedById",
                table: "Samples",
                column: "ReturnedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_AspNetUsers_ReceivedById",
                table: "Samples",
                column: "ReceivedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_AspNetUsers_ReturnedById",
                table: "Samples",
                column: "ReturnedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_RequiredTests_RequiredTestId",
                table: "Samples",
                column: "RequiredTestId",
                principalTable: "RequiredTests",
                principalColumn: "TestId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Samples_AspNetUsers_ReceivedById",
                table: "Samples");

            migrationBuilder.DropForeignKey(
                name: "FK_Samples_AspNetUsers_ReturnedById",
                table: "Samples");

            migrationBuilder.DropForeignKey(
                name: "FK_Samples_RequiredTests_RequiredTestId",
                table: "Samples");

            migrationBuilder.DropTable(
                name: "RequiredTests");

            migrationBuilder.DropIndex(
                name: "IX_Samples_ReceivedById",
                table: "Samples");

            migrationBuilder.DropIndex(
                name: "IX_Samples_RequiredTestId",
                table: "Samples");

            migrationBuilder.DropIndex(
                name: "IX_Samples_ReturnedById",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "DateReceived",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "DateReturned",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "IsReceived",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "IsReturned",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "ReceivedById",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "RequiredTestId",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "ReturnedById",
                table: "Samples");

            migrationBuilder.RenameColumn(
                name: "Remarks",
                table: "Samples",
                newName: "TestRequired");

            migrationBuilder.AlterColumn<string>(
                name: "SampleSource",
                table: "Samples",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Samples",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f167cd2c-51e0-4397-ac74-8ae25caa3b23");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "690e1756-d30a-4031-9cc7-9b9cdf6165c8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a2fb5add-e8b1-44bc-bc06-d12fa008fb7b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4610bda7-7c12-4853-bea9-1c208cdcfa4c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "768cb3f6-9251-424c-898d-64e29d35a551");
        }
    }
}
