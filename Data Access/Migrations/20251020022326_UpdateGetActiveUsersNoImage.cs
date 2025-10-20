using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetActiveUsersNoImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER PROCEDURE [dbo].[sp_GetActiveUsers]
                AS
                BEGIN
	                SET NOCOUNT ON;

                    SELECT 
                        -- User fields
                        u.Id,
                        u.UserName,
                        u.PasswordHash,
                        u.FirstName,
                        u.MiddleInitial,
                        u.LastName,
                        u.Email,
                        u.PRCLicenseNo,
                        u.ClientId,
                        u.RoleId,
                        u.LabLocationId,
                        u.IsInternal,
                        u.IsActive,

                        -- Client fields
                        c.ClientId AS ClientId,       -- splitOn reference
                        c.ClientName,
                        c.ClientAddress,
                        c.ContactPerson,
                        c.ClientType,
                        c.PhoneNo,
                        c.FaxNo,

                        -- Role fields
                        r.Id AS RoleId,               -- splitOn reference
                        r.RoleName,

                        -- LabLocation fields
                        l.LabLocationId AS LabLocationId,  -- splitOn reference
                        l.Name AS LabName,
                        l.Site AS LabSite,
                        l.Address AS LabAddress

                    FROM dbo.[AspNetUsers] u
                    LEFT JOIN dbo.[AspNetRoles] r ON u.RoleId = r.Id
                    LEFT JOIN dbo.[Clients] c ON u.ClientId = c.ClientId
                    LEFT JOIN dbo.[LabLocations] l ON u.LabLocationId = l.LabLocationId
                    WHERE u.IsActive = 1
                    ORDER BY u.LastName, u.FirstName;
                END
            ");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "9b717b5d-cfea-4650-8886-854edff74e2a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "a7534e81-9e80-4796-a213-d5b41e7ce4a7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "e7157d1a-c45e-40d1-8aaa-5c6f7942ea01");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c6613308-0bd0-40a4-802c-f3cd9c424158");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "ab013c5d-86a8-4947-80d9-35818f2fa1d5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetActiveUsers];");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "11d5636a-a6d4-4ac3-b045-7b1dc941b32f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7aa1a344-09ec-4298-bb7f-096c8800e7b9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "85d4f0c9-fce3-4a31-aaac-0b102e294bc4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "463adcc5-46e7-49c9-ab3e-cf0ecd9b2971");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "00b7039b-3d73-4282-afa4-0bb1d7a4647e");
        }
    }
}
