using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedEquipmentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f392e570-c21a-4edd-8941-f52309225715");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "136c81ca-0a43-41e6-98cf-2d2979d83ab4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "d1cf1fd2-ad44-4818-a919-b99105474fc8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "af73955b-ba11-47e2-8e47-faf1cc78cf5a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "fece3338-f09f-4276-99d2-ae4b8ebb0167");

            migrationBuilder.InsertData(
                table: "EquipmentStatuses",
                columns: new[] { "EquipStatusId", "StatusName" },
                values: new object[,]
                {
                    { 1, "Available" },
                    { 2, "In Use" },
                    { 3, "Under Maintenance" },
                    { 4, "Decommissioned" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EquipmentStatuses",
                keyColumn: "EquipStatusId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EquipmentStatuses",
                keyColumn: "EquipStatusId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EquipmentStatuses",
                keyColumn: "EquipStatusId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EquipmentStatuses",
                keyColumn: "EquipStatusId",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "cb42ee3b-48e8-47ba-bfb0-f4a74c40b22f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "b82dded0-2372-4542-93ea-47b7781dd347");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "9c90b873-4a43-4713-88c1-01bc36f2074a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c611d711-dd32-417d-8f2e-a0197a269c10");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "e04bcf8d-2ee8-4427-b83a-d6200bdce73a");
        }
    }
}
