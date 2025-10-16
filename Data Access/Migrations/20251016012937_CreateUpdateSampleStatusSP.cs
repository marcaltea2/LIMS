using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateUpdateSampleStatusSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_UpdateSampleStatus
	                @SampleId UNIQUEIDENTIFIER,
                    @IsReceived BIT,
                    @DateReceived DATETIME2 = NULL,
                    @ReceivedById INT = NULL,
                    @IsReturned BIT,
                    @DateReturned DATETIME2 = NULL,
                    @ReturnedById INT = NULL,
                    @Remarks NVARCHAR(500) = NULL
                AS
                BEGIN
	                SET NOCOUNT ON;

                    UPDATE Samples
                    SET 
                        IsReceived = @IsReceived,
                        DateReceived = @DateReceived,
                        ReceivedById = @ReceivedById,
                        IsReturned = @IsReturned,
                        DateReturned = @DateReturned,
                        ReturnedById = @ReturnedById,
                        Remarks = @Remarks
                    WHERE SampleId = @SampleId;
                END;
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_UpdateSampleStatus;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "597323b1-4bcf-49a7-beff-091972dcfcd4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "ad8c98d2-c5de-43f0-ac47-6d6d2f8f643b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "d485e826-e36d-4c27-9ebf-18f4651f5010");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "5d2f7d04-3b66-4451-8fea-539aadedcf34");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "ff56f55f-973d-4e90-8af7-49c28c85186d");
        }
    }
}
