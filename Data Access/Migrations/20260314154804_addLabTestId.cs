using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class addLabTestId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabTestId",
                table: "SampleHistories",
                type: "int",
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_SampleHistories_SampleId",
                table: "SampleHistories",
                column: "SampleId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropIndex(
                name: "IX_SampleHistories_SampleId",
                table: "SampleHistories");

            migrationBuilder.DropColumn(
                name: "LabTestId",
                table: "SampleHistories");

            migrationBuilder.DropColumn(
                name: "LaboratoryTestLabTestId",
                table: "SampleHistories");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f01716ba-4904-4eff-b881-78271e961036");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e1e568ad-f0ef-4e6c-a184-b3eb4fa31d03");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "9b9ece5a-1d5a-429b-beea-85086633df2d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c7e5ffad-8f8b-4d9f-b7e2-12f9b158ceae");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "3231af22-2baf-4ef2-9524-1becf3d08d54");
        }
    }
}
