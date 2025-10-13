using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetChainOfCustodiesWithPendingLabTestSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE sp_GetChainOfCustodiesWithPendingLabTest
	                @ClientId INT
                AS
                BEGIN
	                SET NOCOUNT ON;

                    SELECT
                        -- ChainOfCustody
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
                value: "eaa920e8-2e4a-4902-82dd-567b73ab3f60");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "0c9f7025-8aae-4e9b-a763-a1c07d48300c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "7e7879ea-4d2d-4e90-abca-c54792771388");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "eb3996ba-bace-4164-a538-4d4242114724");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "d5dc59ff-1538-4c77-96c7-c2544663f296");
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
    }
}
