using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetChainOfCustodiesWithPendingLabTestAddCOCNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetChainOfCustodiesWithPendingLabTest]
	                @ClientId INT
                AS
                BEGIN
	                SET NOCOUNT ON;

                    SELECT
                        -- ChainOfCustody
                        coc.COCId,
						coc.COCNumber,
                        coc.ClientId,
                        coc.IsRegularTAT,
                        coc.ORNumber,
                        coc.Comments,
                        coc.IsActive,
                        coc.CreatedBy,
                        coc.CreatedDate,
                        coc.ModifiedBy,
                        coc.ModifiedDate,

                        -- Client
                        c.ClientId AS ClientId,
                        c.ClientName,
                        c.ContactPerson,
                        c.ClientType,
                        c.PhoneNo,
                        c.FaxNo,

                        -- CreatedUser
		                createdUser.Id AS Id,
                        createdUser.UserName AS CreatedByUserName,

                        -- ModifiedUser
		                modifiedUser.Id AS Id,
                        modifiedUser.UserName AS ModifyByUserName

                    FROM ChainOfCustodies coc
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers modifiedUser ON coc.ModifiedBy = modifiedUser.Id
                    WHERE
                        coc.IsActive = 1
                        AND coc.ClientId = @ClientId
                        AND EXISTS (
                            SELECT 1
                            FROM Samples s
                            WHERE s.COCId = coc.COCId
                              AND NOT EXISTS (
                                  SELECT 1
                                  FROM LaboratoryTests lt
                                  WHERE lt.SampleId = s.SampleId
                              )
                        )
                    ORDER BY coc.CreatedDate DESC;
                END;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "e1dc4b09-6dd8-4448-b652-655f46db901f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "8d215535-9163-4862-a2b1-37f27fab524d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "e4336228-39e6-4068-8b56-a593ed06690d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4001ef0b-3bbe-49f8-bf5c-04168c1731d4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "aa38e940-8660-4fb9-ae5e-abf9dacb341c");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetChainOfCustodiesWithPendingLabTest];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "35301f86-f471-4ba6-87a5-233df45ad2c8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c33dce29-dcc6-49bc-a42d-55fd5834d2dc");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "3060a54c-6a9c-4832-81b8-1dfa1aa9f776");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e99a396b-1eea-4be7-9751-46bd75798339");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "b5f5e6a1-ff56-471f-a3fd-54737e928790");
        }
    }
}
