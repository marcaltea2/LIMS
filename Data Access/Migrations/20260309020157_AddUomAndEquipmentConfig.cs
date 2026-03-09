using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddUomAndEquipmentConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_Equipments_EquipmentId",
                table: "LaboratoryTests");

            migrationBuilder.DropForeignKey(
                name: "FK_LaboratoryTests_UnitOfMeasures_UomId",
                table: "LaboratoryTests");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f4b605a6-4d55-4ba5-a4e3-0a8d1da0cf7a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "92780efb-38ee-4a9f-8045-c15d14528c93");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a6a9a113-0a21-4390-ab55-ac17d22e9bec");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "24114ffa-0777-4852-ae73-159e23d2439b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "0e1c7e73-dbe5-4a3e-b9ab-c270b6afe718");

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_Equipments_EquipmentId",
                table: "LaboratoryTests",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LaboratoryTests_UnitOfMeasures_UomId",
                table: "LaboratoryTests",
                column: "UomId",
                principalTable: "UnitOfMeasures",
                principalColumn: "UnitOfMeasureId",
                onDelete: ReferentialAction.Restrict);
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
    }
}
