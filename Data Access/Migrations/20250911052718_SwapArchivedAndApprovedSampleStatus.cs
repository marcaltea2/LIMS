using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SwapArchivedAndApprovedSampleStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "142fa129-52d2-44d3-bfec-d63eea039906");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c157df69-749b-4f59-94b6-3842066fbca1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "6f9e2710-596d-4f3b-a274-0955bde4cba9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "85cd8a28-016f-494e-a290-ecdd28fb4f85");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "2bf5a14c-b767-4122-bedc-a0a1b67616c2");

            migrationBuilder.UpdateData(
                table: "SampleStatuses",
                keyColumn: "StatusId",
                keyValue: 4,
                column: "StatusName",
                value: "Approved");

            migrationBuilder.UpdateData(
                table: "SampleStatuses",
                keyColumn: "StatusId",
                keyValue: 5,
                column: "StatusName",
                value: "Archived");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "7b7911d5-0603-42f1-9db7-15772b09f35c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7c01bfd1-d3e5-4900-bbc4-d3be3f7dda78");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "eec69a48-d81e-41d9-98d2-bf4fa05047cd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "6b0550c7-f51a-49d1-887a-1dfb392b9def");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "e9030860-024d-4f12-bb76-9cae68c1bcc6");

            migrationBuilder.UpdateData(
                table: "SampleStatuses",
                keyColumn: "StatusId",
                keyValue: 4,
                column: "StatusName",
                value: "Archived");

            migrationBuilder.UpdateData(
                table: "SampleStatuses",
                keyColumn: "StatusId",
                keyValue: 5,
                column: "StatusName",
                value: "Approved");
        }
    }
}
