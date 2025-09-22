using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentCalibrationRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId1",
                table: "Calibrations",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "ef2d3dc5-94d9-4d2d-8e67-dff3f868bcd5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "901f3f87-1f9d-45d2-8374-156280bea3cd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "5d20c130-1737-4405-85c6-fba01bbbbeae");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4562931c-b3cc-4341-900a-c1e8ac98f9ae");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "042ba347-5f6b-4e07-99a4-10901b63e281");

            migrationBuilder.CreateIndex(
                name: "IX_Calibrations_EquipmentId1",
                table: "Calibrations",
                column: "EquipmentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Calibrations_Equipments_EquipmentId1",
                table: "Calibrations",
                column: "EquipmentId1",
                principalTable: "Equipments",
                principalColumn: "EquipmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calibrations_Equipments_EquipmentId1",
                table: "Calibrations");

            migrationBuilder.DropIndex(
                name: "IX_Calibrations_EquipmentId1",
                table: "Calibrations");

            migrationBuilder.DropColumn(
                name: "EquipmentId1",
                table: "Calibrations");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "97b35f47-a0ed-4613-8f6b-c4ed39b041f6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "144a9106-f2ab-43b5-9fcc-fdab804d14f7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "98d5edc2-0a86-4cad-97bc-6ae02aac167c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "60f00c17-60c7-4a42-be50-24d139b43d47");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "5c53524d-277e-49d1-a9d8-89097628aa4a");
        }
    }
}
