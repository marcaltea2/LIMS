using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddLaboratoryTestsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Samples_ChainOfCustodies_COCId",
                table: "Samples");

            migrationBuilder.CreateTable(
                name: "LaboratoryTests",
                columns: table => new
                {
                    LabTestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SampleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LTRNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateReceived = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateTested = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BargeNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestedById = table.Column<int>(type: "int", nullable: true),
                    CertifiedById = table.Column<int>(type: "int", nullable: true),
                    DateCertified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    DateApproved = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LaboratoryTests", x => x.LabTestId);
                    table.ForeignKey(
                        name: "FK_LaboratoryTests_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratoryTests_AspNetUsers_CertifiedById",
                        column: x => x.CertifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratoryTests_AspNetUsers_TestedById",
                        column: x => x.TestedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaboratoryTests_Samples_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Samples",
                        principalColumn: "SampleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a7fe1745-2efc-406a-9597-ebbee37634ce");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "9c69d5ff-4124-49ab-ad2f-6d1584c3118b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "6b3d2b78-8658-4c97-95ca-41466088ec7e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "99c368f5-e01f-4e11-a0a4-864f7a08b97d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "765426e1-a05f-4752-abf9-0bd0df074e80");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_ApprovedById",
                table: "LaboratoryTests",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_CertifiedById",
                table: "LaboratoryTests",
                column: "CertifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_SampleId",
                table: "LaboratoryTests",
                column: "SampleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LaboratoryTests_TestedById",
                table: "LaboratoryTests",
                column: "TestedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_ChainOfCustodies_COCId",
                table: "Samples",
                column: "COCId",
                principalTable: "ChainOfCustodies",
                principalColumn: "COCId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Samples_ChainOfCustodies_COCId",
                table: "Samples");

            migrationBuilder.DropTable(
                name: "LaboratoryTests");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b60c3751-94cd-4a75-8d0f-8074cd6cefed");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "19a765bb-4d9c-4512-ad4a-e892480e08c1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "ef16b17a-1deb-402f-8c87-4fb9a2c38ebd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "9c4dcaab-e668-447a-a28e-b30f2a708ac1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "9ae52cdd-ac8b-4c11-a89d-e749dce6457e");

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_ChainOfCustodies_COCId",
                table: "Samples",
                column: "COCId",
                principalTable: "ChainOfCustodies",
                principalColumn: "COCId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
