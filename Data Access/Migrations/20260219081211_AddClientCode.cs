using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddClientCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER PROCEDURE [dbo].[sp_GetApproversImages] 
                 @Id INT,
                 @IsArchived BIT
            AS
            BEGIN
                SET NOCOUNT ON;

                -- Store user IDs to avoid repeated lookups
                DECLARE 
		            @CertifiedById NVARCHAR(450), 
                    @ApprovedById NVARCHAR(450), 
                    @TestedById NVARCHAR(450)
    
                -- Get user IDs from the lab test
                SELECT 
                    @CertifiedById = CertifiedById,
                    @ApprovedById = ApprovedById,
                    @TestedById = TestedById
                FROM LaboratoryTests
                WHERE LabTestId = @Id AND IsActive = 1 AND IsArchived = @IsArchived;

	             -- Main LaboratoryTest
                SELECT * 
                FROM LaboratoryTests
                WHERE LabTestId = @Id AND IsActive = 1 AND IsArchived = @IsArchived;
      
                -- Create temp table once for both branches
                CREATE TABLE #UserIds (Id NVARCHAR(450));
    
                IF @CertifiedById IS NOT NULL INSERT INTO #UserIds VALUES (@CertifiedById);
                IF @ApprovedById IS NOT NULL INSERT INTO #UserIds VALUES (@ApprovedById);
                IF @TestedById IS NOT NULL INSERT INTO #UserIds VALUES (@TestedById);
    
                -- Include images (slower ~1500ms)
                SELECT DISTINCT
                    u.Id,
                    u.PRCSealImage,
                    u.ESignature
                FROM AspNetUsers u
                INNER JOIN #UserIds ids ON u.Id = ids.Id;
    
                DROP TABLE #UserIds;
    
            END");

            migrationBuilder.AddColumn<string>(
                name: "ClientCode",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "e5f2d442-fdd8-495e-8575-d672f1f96a1d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "dfe28468-c985-4362-9803-5b3cf0b78a81");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "d8846a8e-1023-4cf2-bc44-bfffc8ec0915");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "681dccea-6975-4620-bc27-48c94f90a1d0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "b6dc4185-7211-486d-b57d-c87d8757f467");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientCode",
                table: "Clients");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b000209c-e8ae-4057-821b-b8d2b0f6e759");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "9cdae111-2d21-4d3f-af36-b296fdd2c0d0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "94c67484-2bf9-4747-babc-9269f97e4e87");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "11ea822b-25cc-4990-9e96-0833694d2eb2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "2e6dd9d0-35f6-4bb4-95a2-eda140887c5b");
        }
    }
}
