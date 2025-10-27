using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetChainOfCustodyAddCOCNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetChainOfCustody]
	                @COCId INT
                AS
                BEGIN
	                SET NOCOUNT ON;

                    -- ChainOfCustody with Client and Users
                    SELECT
                        coc.COCId,
                        coc.ClientId,
						coc.COCNumber,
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
		                createdUser.FirstName AS CreatedByFirstName,
		                createdUser.MiddleInitial AS CreatedByMiddleInitial,
		                createdUser.LastName AS CreatedByLastName,
                        -- ModifiedUser
                        modifiedUser.Id AS ModifiedUserId,
                        modifiedUser.UserName AS ModifiedByUserName,
		                modifiedUser.FirstName AS ModifiedByFirstName,
		                modifiedUser.MiddleInitial AS ModifiedByMiddleInitial,
		                modifiedUser.LastName AS ModifiedByLastName
                    FROM ChainOfCustodies coc
                        INNER JOIN Clients c ON coc.ClientId = c.ClientId
                        INNER JOIN AspNetUsers createdUser ON coc.CreatedBy = createdUser.Id
                        LEFT JOIN AspNetUsers modifiedUser ON coc.ModifiedBy = modifiedUser.Id
                    WHERE coc.COCId = @COCId
                        AND coc.IsActive = 1;

                    -- Samples with Product, ProductType, SampleStatus and RequiredTest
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
                value: "071a372e-bd65-487c-a14a-4c0a44e4e529");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "eae99a6c-1203-40de-989d-51b63bd85f11");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "5c0dca58-9fba-4737-b434-c5d3e01eafc3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "2fac958a-e7d7-4529-90e1-9b3780978459");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7ab37b13-50d6-487f-9f35-87ee39102bd4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetChainOfCustody];");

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
    }
}
