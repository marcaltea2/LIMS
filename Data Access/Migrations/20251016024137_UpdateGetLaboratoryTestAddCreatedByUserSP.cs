using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetLaboratoryTestAddCreatedByUserSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetLaboratoryTest] 
	                 @Id INT,
                     @IsArchived BIT,
	                 @IncludeUserImages BIT = 0
                AS
                BEGIN
	                SET NOCOUNT ON;

                    -- Store user IDs to avoid repeated lookups
                    DECLARE @CertifiedById NVARCHAR(450), 
                            @ApprovedById NVARCHAR(450), 
                            @TestedById NVARCHAR(450), 
                            @ModifiedBy NVARCHAR(450),
                            @COCCreatedById NVARCHAR(450);
    
                    -- Get user IDs from the lab test
                    SELECT 
                        @CertifiedById = CertifiedById,
                        @ApprovedById = ApprovedById,
                        @TestedById = TestedById,
                        @ModifiedBy = ModifiedBy
                    FROM LaboratoryTests
                    WHERE LabTestId = @Id AND IsActive = 1 AND IsArchived = @IsArchived;
    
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
    
                    SELECT 
						c.*, 
						u.UserName AS CreatedByUserName,
						u.FirstName AS CreatedByFirstName,
						u.MiddleInitial AS CreatedByMiddleInitial,
						u.LastName AS CreatedByLastName,
						u.Email AS CreatedByEmail
					FROM ChainOfCustodies c
					INNER JOIN Samples s ON s.COCId = c.COCId
					INNER JOIN LaboratoryTests l ON l.SampleId = s.SampleId
					LEFT JOIN AspNetUsers u ON u.Id = c.CreatedBy
					WHERE l.LabTestId = @Id;

                    SELECT cl.* 
                    FROM Clients cl
                    INNER JOIN ChainOfCustodies c ON cl.ClientId = c.ClientId
                    INNER JOIN Samples s ON s.COCId = c.COCId
                    INNER JOIN LaboratoryTests l ON l.SampleId = s.SampleId
                    WHERE l.LabTestId = @Id;
    
                    -- Users (conditional - with or without images)
                    -- Create temp table once for both branches
                    CREATE TABLE #UserIds (Id NVARCHAR(450));
    
                    IF @CertifiedById IS NOT NULL INSERT INTO #UserIds VALUES (@CertifiedById);
                    IF @ApprovedById IS NOT NULL INSERT INTO #UserIds VALUES (@ApprovedById);
                    IF @TestedById IS NOT NULL INSERT INTO #UserIds VALUES (@TestedById);
                    IF @ModifiedBy IS NOT NULL INSERT INTO #UserIds VALUES (@ModifiedBy);
    
                    -- Add ChainOfCustody CreatedBy user to the user list
					SELECT @COCCreatedById = c.CreatedBy
					FROM ChainOfCustodies c
					INNER JOIN Samples s ON s.COCId = c.COCId
					INNER JOIN LaboratoryTests l ON l.SampleId = s.SampleId
					WHERE l.LabTestId = @Id;

					IF @COCCreatedById IS NOT NULL INSERT INTO #UserIds VALUES (@COCCreatedById);

                    IF @IncludeUserImages = 1
                    BEGIN
                        -- Include images (slower ~1500ms)
                        SELECT DISTINCT
                            u.Id,
                            u.UserName,
                            u.FirstName,
                            u.MiddleInitial,
                            u.LastName,
                            u.Email,
                            u.PRCLicenseNo,
                            u.PRCSealImage,
                            u.ESignature
                        FROM AspNetUsers u
                        INNER JOIN #UserIds ids ON u.Id = ids.Id;
                    END
                    ELSE
                    BEGIN
                        -- Exclude images (faster ~50ms)
                        SELECT DISTINCT
                            u.Id,
                            u.UserName,
                            u.FirstName,
                            u.MiddleInitial,
                            u.LastName,
                            u.Email,
                            u.PRCLicenseNo,
                            NULL AS PRCSealImage,
                            NULL AS ESignature
                        FROM AspNetUsers u
                        INNER JOIN #UserIds ids ON u.Id = ids.Id;
                    END
    
                    DROP TABLE #UserIds;
    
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
                value: "0d7afa03-813e-444e-a408-492cf49452fb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e48b1d55-bb74-4421-a7a9-702832f28b7f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "546ab429-46ad-473e-b710-527b4f55dff6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e668442a-ccf5-403d-b01e-f6a2c425cb28");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "54f3755b-dc7d-4a5a-bb4b-058d7406e2f2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetLaboratoryTest];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b2f4a1a0-385d-40b3-b43c-db2aad78634b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "d40f0d72-b96d-42f4-a86a-82678a5e3344");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "8feaaab5-b483-4e82-9d8c-f6a506844747");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "497313c8-74a4-416d-bef8-975b34dc7f2b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "bebec119-a262-410c-b8cf-26d6fb94effd");
        }
    }
}
