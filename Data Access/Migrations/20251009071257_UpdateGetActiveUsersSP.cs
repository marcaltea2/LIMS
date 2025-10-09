using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGetActiveUsersSP : Migration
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
                        u.PRCSealImage,
                        u.ESignature,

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
                value: "13b3fb54-5fb7-4684-9e83-387b59e2af1c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "5994eb18-02a8-4692-8a98-cf6785e17328");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "3290a937-563c-49af-bfda-0d86cdfb52a5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4f787f3d-2339-403a-b04f-2325173c8fd0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1facea74-3858-40c8-a8c3-0f671ca59415");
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
                value: "a189fa19-5ce9-4a06-bb36-882b028bc573");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "ea2cba3b-7de3-46fd-8562-9c2efd50e160");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "57dec7e9-7a3d-4555-b053-95899b44f7b7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4d615eb1-5db4-40b4-abfa-e195a1ad33b8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "02f42f53-971b-4e9f-9dd8-9dfddd44f68c");
        }
    }
}
