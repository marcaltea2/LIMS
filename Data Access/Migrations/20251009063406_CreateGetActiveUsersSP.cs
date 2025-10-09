using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class CreateGetActiveUsersSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE [dbo].[sp_GetActiveUsers]
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT 
                        -- User basic info
                        u.Id,
                        u.UserName,
                        u.NormalizedUserName,
                        u.Email,
                        u.NormalizedEmail,
                        u.EmailConfirmed,
                        u.FirstName,
                        u.MiddleInitial,
                        u.LastName,
                        u.PRCLicenseNo,
                        u.ClientId,
                        u.RoleId,
                        u.LabLocationId,
                        u.IsInternal,
                        u.IsActive,
                        u.PRCSealImage,
                        u.ESignature,

                        -- Related entities (joined data)
                        r.Id AS Role_Id,
                        r.RoleName,

                        c.ClientId AS Client_Id,
                        c.ClientName,
                        c.ClientAddress,
                        c.ContactPerson,
                        c.ClientType,
                        c.PhoneNo,
                        c.FaxNo,
                        c.IsActive AS ClientIsActive,

                        l.LabLocationId AS LabLocation_Id,
                        l.Name,
                        l.Site,
                        l.Address

                    FROM dbo.[AspNetUsers] u
                    LEFT JOIN dbo.[AspNetRoles] r ON u.RoleId = r.Id
                    LEFT JOIN dbo.[Clients] c ON u.ClientId = c.ClientId
                    LEFT JOIN dbo.[LabLocations] l ON u.LabLocationId = l.LabLocationId
                    WHERE u.IsActive = 1
                    ORDER BY u.LastName, u.FirstName;
                END;
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[sp_GetActiveUsers];");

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
    }
}
