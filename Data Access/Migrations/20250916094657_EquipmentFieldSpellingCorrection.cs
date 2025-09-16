using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class EquipmentFieldSpellingCorrection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_EquipmentStatuses_EquipStausId",
                table: "Equipments");

            migrationBuilder.RenameColumn(
                name: "EquipStausId",
                table: "Equipments",
                newName: "EquipStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Equipments_EquipStausId",
                table: "Equipments",
                newName: "IX_Equipments_EquipStatusId");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "d77cd9bb-68b6-449e-942d-378de9ba610e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c4612388-c8f7-40ea-9425-e31f247c51ec");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "914a7e72-7535-46f1-b838-0a96c79c08e0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "f83acb4f-187f-43ad-ac0b-095400d8578c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "5e5201e8-196b-4c1e-bf45-f597b4aa5b69");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_EquipmentStatuses_EquipStatusId",
                table: "Equipments",
                column: "EquipStatusId",
                principalTable: "EquipmentStatuses",
                principalColumn: "EquipStatusId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_EquipmentStatuses_EquipStatusId",
                table: "Equipments");

            migrationBuilder.RenameColumn(
                name: "EquipStatusId",
                table: "Equipments",
                newName: "EquipStausId");

            migrationBuilder.RenameIndex(
                name: "IX_Equipments_EquipStatusId",
                table: "Equipments",
                newName: "IX_Equipments_EquipStausId");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "66458630-60f0-49a1-ab14-af8d8b9955ce");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "5fcd1d4f-b5f3-4a26-8039-f702d56645d4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "34b65ea7-5d31-4888-8b6e-58072e5916f2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8c9ffb49-2e7c-47f3-bc36-0e9502c34dc8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7c988a27-d2c3-40a1-9dea-0d8d2c40a75c");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_EquipmentStatuses_EquipStausId",
                table: "Equipments",
                column: "EquipStausId",
                principalTable: "EquipmentStatuses",
                principalColumn: "EquipStatusId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
