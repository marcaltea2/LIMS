using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddLabLocationCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "LabLocations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b000209c-e8ae-4057-821b-b8d2b0f6e759");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "9cdae111-2d21-4d3f-af36-b296fdd2c0d0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "94c67484-2bf9-4747-babc-9269f97e4e87");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "11ea822b-25cc-4990-9e96-0833694d2eb2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "2e6dd9d0-35f6-4bb4-95a2-eda140887c5b");

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 1,
                columns: new[] { "Code", "Name" },
                values: new object[] { "P", "Petron Research & Laboratory Center - Pandacan" });

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 2,
                column: "Code",
                value: "M");

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 3,
                column: "Code",
                value: "T");

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 4,
                column: "Code",
                value: "H");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "LabLocations");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b0af977d-3284-4369-9263-ff78bf206d1a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "d29dddcf-d0b0-4c59-9079-3497888ed274");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "e89c9407-8769-41c5-a6a9-25ff99bf474a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8044e8b9-5c13-4fc1-a5a2-b764330f0403");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1c6a4195-8035-47f1-bc7b-a40319b724fe");

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 1,
                column: "Name",
                value: "Petron Research & Laboratory Center");
        }
    }
}
