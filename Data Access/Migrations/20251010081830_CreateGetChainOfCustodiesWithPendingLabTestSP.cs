using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetChainOfCustodiesWithPendingLabTestSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetChainOfCustodiesWithPendingLabTest
	                @ClientId INT
                AS
                BEGIN
	                SET NOCOUNT ON;

                    SELECT
                        coc.COCId,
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
                        c.ClientName,
                        c.ContactPerson,
                        c.ClientType,
                        c.PhoneNo,
                        c.FaxNo,

                        -- User
                        createdUser.FirstName AS CreatedByFirstName,
                        createdUser.LastName AS CreatedByLastName,
                        modifiedUser.FirstName AS ModifiedByFirstName,
                        modifiedUser.LastName AS ModifiedByLastName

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
                value: "a09abf22-223d-40eb-9ea2-441ace79b49b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "b75c0c72-9362-4083-a70d-bf47bd330480");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "ffbef4e7-9bd9-4399-8268-b40ee831a241");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c3a3dca3-0f36-461d-b115-b5a5bb8a7576");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "53e581d9-59bd-4f4f-ab16-9bd46645f2c3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetChainOfCustodiesWithPendingLabTest;");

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
    }
}
