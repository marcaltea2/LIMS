using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateUpsertUserAuthenticationTokenSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE [dbo].[sp_UpsertUserAuthenticationToken]
                    @UserId NVARCHAR(450),
                    @LoginProvider NVARCHAR(450),
                    @TokenName NVARCHAR(450),
                    @TokenValue NVARCHAR(MAX)
                AS
                BEGIN
                    SET NOCOUNT ON;
    
                    -- Use MERGE for atomic upsert operation
                    MERGE INTO [dbo].[AspNetUserTokens] AS target
                    USING (SELECT @UserId AS UserId, 
                                  @LoginProvider AS LoginProvider, 
                                  @TokenName AS Name) AS source
                    ON (target.UserId = source.UserId 
                        AND target.LoginProvider = source.LoginProvider 
                        AND target.Name = source.Name)
                    WHEN MATCHED THEN
                        UPDATE SET [Value] = @TokenValue
                    WHEN NOT MATCHED THEN
                        INSERT (UserId, LoginProvider, Name, [Value])
                        VALUES (@UserId, @LoginProvider, @TokenName, @TokenValue);
    
                    -- Return success
                    SELECT 1 AS Result;
                END;
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "787ec8bf-0837-418c-ae79-4fddcd2640cf");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "47cc8a2f-4816-4515-a6f4-1934bd850068");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "49501d4c-0abb-42ed-ab69-212644816ec0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e62a5cea-68b0-4664-b4b9-0140dec71e52");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "859d34c7-6935-4e25-8b8f-cbaf01501e4b");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_UpsertUserAuthenticationToken;");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "4f2a0112-7636-4580-8c57-34d8bf8671b1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c2cd133a-5899-4bb0-853e-d8ea8925e29e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "a3bfcd4a-fbb8-4a99-9fbb-6fa0c8ccb6d0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "1c5685e2-b17a-44a7-94e8-28f3aa7a00c2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "2f2f7159-9754-494d-b450-4afb901cd52c");
        }
    }
}
