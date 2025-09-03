using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName", "RoleName" },
                values: new object[,]
                {
                    { 1, "0aef85fb-be37-4a3a-91ab-465fa8abdcce", "Admin", "ADMIN", "Admin" },
                    { 2, "3811fff8-0f27-45cb-8f52-d8c96eba0d5a", "Client", "CLIENT", "Client" },
                    { 3, "561051fc-0fa6-41c5-9592-d618ae21f4ac", "Tester", "TESTER", "Tester" },
                    { 4, "c2956e72-3a6f-4c28-8170-a74341033b65", "Certifier", "CERTIFIER", "Certifier" },
                    { 5, "b82f139c-b48e-4c14-a5eb-7d93c39494e6", "Approver", "APPROVER", "Approver" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
