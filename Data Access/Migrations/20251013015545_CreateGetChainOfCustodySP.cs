using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetChainOfCustodySP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetChainOfCustody
	                @COCId INT
                AS
                BEGIN
	                SET NOCOUNT ON;

                    -- ChainOfCustody with Client and Users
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
                        c.ClientId AS ClientId,
                        c.ClientName,
                        c.ContactPerson,
                        c.ClientType,
                        c.PhoneNo,
                        c.FaxNo,

                        -- CreatedUser
                        createdUser.Id AS CreatedUserId,
                        createdUser.UserName AS CreatedByUserName,

                        -- ModifiedUser
                        modifiedUser.Id AS ModifiedUserId,
                        modifiedUser.UserName AS ModifiedByUserName
                    FROM ChainOfCustodies coc
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers modifiedUser ON coc.ModifiedBy = modifiedUser.Id
                    WHERE coc.COCId = @COCId
                        AND coc.IsActive = 1;

                    -- Samples with Product, ProductType, SampleStatus, and RequiredTest
                    SELECT
                        s.SampleId,
                        s.COCId,
                        s.ProductId,
                        s.SampleSource,
		                s.SampledDate,
		                s.Quantity,
		                s.Remarks,
		                s.Notes,
		                s.StatusId,
		                s.DateReceived,
		                s.DateReturned,
		                s.IsReceived,
		                s.IsReturned,
		                s.ReceivedById,
		                s.RequiredTestId,
		                s.ReturnedById,

                        -- Product
                        p.ProductId AS ProductId,
		                p.ProductCode,
                        p.ProductName,
                        p.ProductTypeId,

                        -- ProductType
                        pt.ProductTypeId AS ProductTypeId,
                        pt.ProductTypeName,

                        -- SampleStatus
                        ss.StatusId AS StatusId,
                        ss.StatusName,

                        -- RequiredTest
                        rt.TestId AS TestId,
                        rt.TestName

                    FROM Samples s
                        INNER JOIN Products p ON s.ProductId = p.ProductId
                        INNER JOIN ProductTypes pt ON p.ProductTypeId = pt.ProductTypeId
                        INNER JOIN SampleStatuses ss ON s.StatusId = ss.StatusId
                        LEFT JOIN RequiredTests rt ON s.RequiredTestId = rt.TestId
                    WHERE s.COCId = @COCId;
                END;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "8a7bd31b-d88b-46ae-a3f3-512692e30f98");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "79931c2d-f494-47ce-976f-f9bf48dfb983");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "bb0c8cfd-2ffe-491a-8f01-da6a7347f8a8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8cc3fa7e-0183-4b48-b16f-feb9a889ac3f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "16be5b52-6352-4690-98ef-a0e6bcaa3ffd");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetChainOfCustody;");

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
    }
}
