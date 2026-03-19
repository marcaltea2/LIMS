using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddUomUnitEquipmentInLabtest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "LaboratoryTests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "LaboratoryTests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UomId",
                table: "LaboratoryTests",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "33e0b938-6f87-4cd3-a396-e18bb5f8b366");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "8f5da14d-5e6f-4836-81df-034a330e5e09");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "bec25fef-c25d-4998-86d0-39e37e552953");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e19b0306-f5c6-4cb0-96fa-aed1c7245d03");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "c906a541-e780-47c0-a9d3-7d0ab4db4e03");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_EquipmentId",
                table: "LaboratoryTests",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_UomId",
                table: "LaboratoryTests",
                column: "UomId");

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_Equipments_EquipmentId",
                table: "LaboratoryTests",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "EquipmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_UnitOfMeasures_UomId",
                table: "LaboratoryTests",
                column: "UomId",
                principalTable: "UnitOfMeasures",
                principalColumn: "UnitOfMeasureId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_Equipments_EquipmentId",
                table: "LaboratoryTests");

            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_UnitOfMeasures_UomId",
                table: "LaboratoryTests");

            migrationBuilder.DropIndex(
                name: "IX_LaboratoryTests_EquipmentId",
                table: "LaboratoryTests");

            migrationBuilder.DropIndex(
                name: "IX_LaboratoryTests_UomId",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "LaboratoryTests");

            migrationBuilder.DropColumn(
                name: "UomId",
                table: "LaboratoryTests");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "00323a3a-2ae3-4f12-aa5e-6893cc2bdc7d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "38c0069a-ac85-42df-bbc8-a86ee8d6fb76");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c2dd2ffb-6031-441a-8151-68c4ca6bd973");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "d6ce6fdd-4943-4107-b567-31f35a3fc8b8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "fd7d7a7c-a5ef-41ef-a63a-be39e39200e6");
        }
    }
}
