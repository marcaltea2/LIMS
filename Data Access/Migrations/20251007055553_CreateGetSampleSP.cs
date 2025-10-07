using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetSampleSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetSample
                    @SampleId UNIQUEIDENTIFIER
                AS
                BEGIN
                    SET NOCOUNT ON;
                
                    SELECT 
                        s.SampleId,
                        s.COCId,
                        s.ProductId,
                        s.SampleSource,
                        s.SampledDate,
                        s.Quantity,
                        s.RequiredTestId,
                        s.Notes,
                        s.StatusId,
                        s.QRCode,
                        s.IsReturned,
                        s.DateReturned,
                        s.ReturnedById,
                        s.Remarks,
                        s.IsReceived,
                        s.DateReceived,
                        s.ReceivedById,

                        -- Product
                        p.ProductId AS P_ProductId,
                        p.ProductName AS P_ProductName,

                        -- SampleStatus
                        st.StatusId AS ST_StatusId,
                        st.StatusName AS ST_StatusName,

                        -- ChainOfCustody
                        coc.COCId AS COC_COCId,
                        coc.COCNumber AS COC_COCNumber,

                        -- LaboratoryTest (optional)
                        lt.LabTestId AS LT_LabTestId,
                        lt.TestNumber AS LT_TestNumber,

                        -- RequiredTest
                        rt.RequiredTestId AS RT_RequiredTestId,
                        rt.TestName AS RT_TestName,

                        -- ReturnedBy User
                        ur.UserId AS UR_UserId,
                        ur.FullName AS UR_FullName,

                        -- ReceivedBy User
                        uc.UserId AS UC_UserId,
                        uc.FullName AS UC_FullName

                    FROM Samples s
                    INNER JOIN Products p ON p.ProductId = s.ProductId
                    INNER JOIN SampleStatuses st ON st.StatusId = s.StatusId
                    INNER JOIN ChainOfCustody coc ON coc.COCId = s.COCId
                    LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                    LEFT JOIN RequiredTests rt ON rt.RequiredTestId = s.RequiredTestId
                    LEFT JOIN Users ur ON ur.UserId = s.ReturnedById
                    LEFT JOIN Users uc ON uc.UserId = s.ReceivedById
                    WHERE s.SampleId = @SampleId;
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "45f95cb8-98f0-4778-96f2-c3b6883d4d17");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "3d604b4e-5788-43d3-89a3-effc302a3b55");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "15546028-2df6-4964-be26-cf0a6b1e8a29");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "f5657eb3-416e-4202-b036-91616e4fc2b8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "dc4013f0-a4de-4d42-85ff-0d8b2b654056");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetSample");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "3e8a0049-597d-4c87-a6a3-ab148af787c3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "312f0b2c-2f98-493a-8dcd-465e754dc500");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "d9d380aa-676e-4bf9-8843-802bef0c115a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "cb7ddf55-e8ce-4d0a-9143-ebef73756496");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "680b2143-0b4e-4613-806c-b18f39efc2a0");
        }
    }
}
