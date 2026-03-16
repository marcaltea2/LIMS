using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class fixSampleHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleHistories_LaboratoryTests_LaboratoryTestLabTestId",
                table: "SampleHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleHistories_Samples_SampleId",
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

            migrationBuilder.CreateIndex(
                name: "IX_SampleHistories_LabTestId",
                table: "SampleHistories",
                column: "LabTestId");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleHistories_LaboratoryTests_LabTestId",
                table: "SampleHistories",
                column: "LabTestId",
                principalTable: "LaboratoryTests",
                principalColumn: "LabTestId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleHistories_Samples_SampleId",
                table: "SampleHistories",
                column: "SampleId",
                principalTable: "Samples",
                principalColumn: "SampleId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleHistories_LaboratoryTests_LabTestId",
                table: "SampleHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleHistories_Samples_SampleId",
                table: "SampleHistories");

            migrationBuilder.DropIndex(
                name: "IX_SampleHistories_LabTestId",
                table: "SampleHistories");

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
                value: "62bb9d62-c6e6-4b78-858a-4d22f541c0af");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "15dafedf-b5ba-4a66-b216-72d96e63a435");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c4d9f81e-cfd2-43c8-8edb-938f66dd103d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4efa1b5c-60b0-4bfb-8715-b544db41e743");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "a86fef11-c93a-4240-b16e-3c37806aa381");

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

            migrationBuilder.AddForeignKey(
                name: "FK_SampleHistories_Samples_SampleId",
                table: "SampleHistories",
                column: "SampleId",
                principalTable: "Samples",
                principalColumn: "SampleId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
