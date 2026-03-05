using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddUomToSample : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UomId",
                table: "Samples",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "3eb1c47a-87ed-4e88-afda-478bd21b9096");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "4c580ad2-f391-4d4c-b457-6d41110bad00");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "f9efed4a-5941-4e76-a935-e6cf06c088d5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e8b5d4be-38bd-45b5-817c-55b5282a1c6b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "f15d3302-0a00-4296-a82d-6cb0389c9032");

            migrationBuilder.CreateIndex(
                name: "IX_Samples_UomId",
                table: "Samples",
                column: "UomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Samples_UnitOfMeasures_UomId",
                table: "Samples",
                column: "UomId",
                principalTable: "UnitOfMeasures",
                principalColumn: "UnitOfMeasureId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Samples_UnitOfMeasures_UomId",
                table: "Samples");

            migrationBuilder.DropIndex(
                name: "IX_Samples_UomId",
                table: "Samples");

            migrationBuilder.DropColumn(
                name: "UomId",
                table: "Samples");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "5ca93454-2876-475e-b461-e3020a782204");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "b2e9f7c9-5209-48b8-bfee-569002735704");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "5a07083d-ab5f-42fa-b8ed-a8d55621970f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "aee6c799-c4df-4f2c-8edb-4f6f5a673c0e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "c8cbb727-725b-488a-8a6a-b3c3474e303d");
        }
    }
}
