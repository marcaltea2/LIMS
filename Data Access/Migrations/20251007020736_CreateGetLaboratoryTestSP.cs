using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetLaboratoryTestSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetLaboratoryTest
                    @Id INT,
                    @IsArchived BIT
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    -- Main LaboratoryTest
                    SELECT * 
                    FROM LaboratoryTests
                    WHERE LabTestId = @Id AND IsActive = 1 AND IsArchived = @IsArchived;

                    -- Sample + related
                    SELECT s.* 
                    FROM Samples s
                    INNER JOIN LaboratoryTests l ON l.SampleId = s.SampleId
                    WHERE l.LabTestId = @Id;

                    SELECT p.* 
                    FROM Products p
                    INNER JOIN Samples s ON s.ProductId = p.ProductId
                    INNER JOIN LaboratoryTests l ON l.SampleId = s.SampleId
                    WHERE l.LabTestId = @Id;   

                    SELECT cl.* 
	                FROM Clients cl
	                INNER JOIN ChainOfCustodies c ON cl.ClientId = c.ClientId
	                INNER JOIN Samples s ON s.COCId = c.COCId
	                INNER JOIN LaboratoryTests l ON l.SampleId = s.SampleId
	                WHERE l.LabTestId = @Id;

                    -- Users (CertifiedBy, ApprovedBy, TestedBy, ModifiedBy)
                    SELECT u.* 
                    FROM AspNetUsers u
                    INNER JOIN LaboratoryTests l 
                    ON u.Id IN (l.CertifiedById, l.ApprovedById, l.TestedById, l.ModifiedBy)
                    WHERE l.LabTestId = @Id;

                    -- Test Results
                    SELECT tr.* 
                    FROM TestResults tr
                    WHERE tr.LabTestId = @Id;
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f809a7ad-34e9-4c85-a431-2f2aff50930e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "d782ecf7-d289-4f08-a025-28f3c669a894");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "f65cc966-326d-48ab-8e45-120392465550");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "5e37342a-5482-46e5-880a-801e34bc7d68");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "251f41ff-1bb7-4757-b8b9-94bcef57976a");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetLaboratoryTest");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "57de0f29-c804-41af-8c1c-e28e1b239a3a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f4e63262-a5f3-4411-909e-8ac13f0a5812");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "2cbeb031-10a7-4590-bdbd-50f898615654");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c5a9a2e9-f8db-4e26-af59-4e1c2df78d39");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "9506ac29-d9c3-4064-9f82-2481d2e0b4e2");
        }
    }
}
