using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class fixLabTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LaboratoryTestLabTestId",
                table: "SampleHistories",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "d6b26b9a-3881-49a5-856e-84266c77af86");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "971b475a-bd15-4f22-8411-3a440b12b9c8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "20c07ef7-0b19-46e3-8774-f1c5a7f7c5bf");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "fce5780c-3025-49df-94e1-5d365769b8bd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "67d00d25-cb58-4411-937a-c1c651746699");

            migrationBuilder.CreateIndex(
                name: "IX_SampleHistories_LaboratoryTestLabTestId",
                table: "SampleHistories",
                column: "LaboratoryTestLabTestId");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleHistories_LaboratoryTests_LaboratoryTestLabTestId",
                table: "SampleHistories",
                column: "LaboratoryTestLabTestId",
                principalTable: "LaboratoryTests",
                principalColumn: "LabTestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleHistories_LaboratoryTests_LaboratoryTestLabTestId",
                table: "SampleHistories");

            migrationBuilder.DropIndex(
                name: "IX_SampleHistories_LaboratoryTestLabTestId",
                table: "SampleHistories");

            migrationBuilder.DropColumn(
                name: "LaboratoryTestLabTestId",
                table: "SampleHistories");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "fcbc5482-14af-414b-9471-81e630409cc6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "80ebd67f-bdee-46b2-9c00-61062ff6dc41");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "fb04fa5e-c63e-41e2-8494-3c2d878e31c9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "ee6f04e3-804e-44b0-af89-e47b5b254896");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "e4c8c635-2c59-4f43-9d59-db1c01802691");
        }
    }
}
