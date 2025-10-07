using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetSampleSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetSample]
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

                        -- LaboratoryTest (optional)
                        lt.LabTestId AS LT_LabTestId,
                        lt.LTRNumber AS LT_LTRNumber,

                        -- RequiredTest
                        rt.TestId AS RT_TestId,
                        rt.TestName AS RT_TestName,

                        -- ReturnedBy User
                        ur.id AS UR_id,
                        ur.UserName AS UR_UserName,

                        -- ReceivedBy User
                        uc.id AS UC_id,
                        uc.UserName AS UC_UserName

                    FROM Samples s
                    INNER JOIN Products p ON p.ProductId = s.ProductId
                    INNER JOIN SampleStatuses st ON st.StatusId = s.StatusId
                    INNER JOIN ChainOfCustodies coc ON coc.COCId = s.COCId
                    LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                    LEFT JOIN RequiredTests rt ON rt.TestId = s.RequiredTestId
                    LEFT JOIN AspNetUsers ur ON ur.id = s.ReturnedById
                    LEFT JOIN AspNetUsers uc ON uc.id = s.ReceivedById
                    WHERE s.SampleId = @SampleId;
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "a8917841-6801-4f61-bd5c-70ebcbb2edb4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e741104b-f294-4a81-99c5-ae55e630026f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "9b96ea59-0946-430f-a675-71439d079fc9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "a1c311bb-1a59-4bda-9471-54423c67faf6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "3d170be9-cfe9-4f0c-8f9f-35c2bb148174");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetSample]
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

                        -- LaboratoryTest (optional)
                        lt.LabTestId AS LT_LabTestId,
                        lt.LTRNumber AS LT_LTRNumber,

                        -- RequiredTest
                        rt.TestId AS RT_TestId,
                        rt.TestName AS RT_TestName,

                        -- ReturnedBy User
                        ur.id AS UR_id,
                        ur.UserName AS UR_UserName,

                        -- ReceivedBy User
                        uc.id AS UC_id,
                        uc.UserName AS UC_UserName

                    FROM Samples s
                    INNER JOIN Products p ON p.ProductId = s.ProductId
                    INNER JOIN SampleStatuses st ON st.StatusId = s.StatusId
                    INNER JOIN ChainOfCustodies coc ON coc.COCId = s.COCId
                    LEFT JOIN LaboratoryTests lt ON lt.SampleId = s.SampleId
                    LEFT JOIN RequiredTests rt ON rt.TestId = s.RequiredTestId
                    LEFT JOIN AspNetUsers ur ON ur.id = s.ReturnedById
                    LEFT JOIN AspNetUsers uc ON uc.id = s.ReceivedById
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
    }
}
