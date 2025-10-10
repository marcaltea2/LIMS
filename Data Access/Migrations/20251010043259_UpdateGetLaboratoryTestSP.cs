using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetLaboratoryTestSP : Migration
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
                            @ModifiedBy NVARCHAR(450);
    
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
                value: "135604bb-1acc-4c04-b7de-24047eeeb5ab");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "1eb2ca75-be65-4570-a2b4-0856aa65a2e2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "45d595be-c1ae-48e6-a66c-d1df32078599");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "b050ad20-b4a9-4892-b624-efab2373a375");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "530b33b0-fa01-404a-865f-6d40c0368b24");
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
                value: "13b3fb54-5fb7-4684-9e83-387b59e2af1c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "5994eb18-02a8-4692-8a98-cf6785e17328");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "3290a937-563c-49af-bfda-0d86cdfb52a5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4f787f3d-2339-403a-b04f-2325173c8fd0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1facea74-3858-40c8-a8c3-0f671ca59415");
        }
    }
}
