using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddLabCodeFaxnoAndPhonenoAndIsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FaxNo",
                table: "LabLocations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "LabLocations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNo",
                table: "LabLocations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "d9c86876-29a2-4baf-8d9f-1fcc4d948819");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f672c503-eafa-4943-8727-baf3d72af64b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "fdb8f0a4-a3f0-4320-9e9d-246b8f86cfe6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8ce3c8cc-003d-4782-b4bc-273c165faf57");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "06e91436-0569-4aca-8d52-2c8b093d1d2b");

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 1,
                columns: new[] { "FaxNo", "IsActive", "PhoneNo" },
                values: new object[] { null, true, null });

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 2,
                columns: new[] { "FaxNo", "IsActive", "PhoneNo" },
                values: new object[] { null, true, null });

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 3,
                columns: new[] { "FaxNo", "IsActive", "PhoneNo" },
                values: new object[] { null, true, null });

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 4,
                columns: new[] { "FaxNo", "IsActive", "PhoneNo" },
                values: new object[] { null, true, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FaxNo",
                table: "LabLocations");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "LabLocations");

            migrationBuilder.DropColumn(
                name: "PhoneNo",
                table: "LabLocations");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "e5f2d442-fdd8-495e-8575-d672f1f96a1d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "dfe28468-c985-4362-9803-5b3cf0b78a81");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "d8846a8e-1023-4cf2-bc44-bfffc8ec0915");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "681dccea-6975-4620-bc27-48c94f90a1d0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "b6dc4185-7211-486d-b57d-c87d8757f467");
        }
    }
}
