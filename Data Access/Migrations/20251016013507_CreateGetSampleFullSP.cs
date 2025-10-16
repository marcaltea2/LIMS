using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetSampleFullSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetSampleFull
	                @SampleId UNIQUEIDENTIFIER
                AS
                BEGIN
	                SET NOCOUNT ON;

                    SELECT * FROM Samples WHERE SampleId = @SampleId;

                    SELECT p.* 
                    FROM Products p 
                    INNER JOIN Samples s ON p.ProductId = s.ProductId
                    WHERE s.SampleId = @SampleId;

                    SELECT pt.* 
                    FROM ProductTypes pt 
                    INNER JOIN Products p ON pt.ProductTypeId = p.ProductTypeId
                    INNER JOIN Samples s ON s.ProductId = p.ProductId
                    WHERE s.SampleId = @SampleId;

                    SELECT st.* 
                    FROM SampleStatuses st 
                    INNER JOIN Samples s ON s.StatusId = st.StatusId
                    WHERE s.SampleId = @SampleId;

                    SELECT coc.* 
                    FROM ChainOfCustodies coc
                    INNER JOIN Samples s ON coc.COCId = s.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT cl.* 
                    FROM Clients cl
                    INNER JOIN ChainOfCustodies coc ON coc.ClientId = cl.ClientId
                    INNER JOIN Samples s ON s.COCId = coc.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT ucoc.* 
                    FROM AspNetUsers ucoc
                    INNER JOIN ChainOfCustodies coc ON coc.CreatedBy = ucoc.id
                    INNER JOIN Samples s ON s.COCId = coc.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT umoc.* 
                    FROM AspNetUsers umoc
                    INNER JOIN ChainOfCustodies coc ON coc.ModifiedBy = umoc.id
                    INNER JOIN Samples s ON s.COCId = coc.COCId
                    WHERE s.SampleId = @SampleId;

                    SELECT * FROM LaboratoryTests WHERE SampleId = @SampleId;
                    SELECT * FROM RequiredTests WHERE TestId = (SELECT RequiredTestId FROM Samples WHERE SampleId = @SampleId);
                    SELECT * FROM AspNetUsers WHERE id = (SELECT ReturnedById FROM Samples WHERE SampleId = @SampleId);
                    SELECT * FROM AspNetUsers WHERE id = (SELECT ReceivedById FROM Samples WHERE SampleId = @SampleId);
                END;
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetSampleFull;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "2baef5cb-ab54-402d-b457-e192f240830c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "1625ea72-3e4b-45ce-9025-7052df705f41");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "f4ab04ba-85df-43eb-988d-a29434174341");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "171ee26c-872b-4d02-9413-5c4b48ca06f1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "70a8d70b-81a8-4c33-a5fa-821f21377e8b");
        }
    }
}
