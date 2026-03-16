using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class sampleHistoryToSample : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SampleId1",
                table: "SampleHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "92fce808-bc40-4a19-b71f-570651af37de");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f16cb3ef-8a3c-49c9-aaf5-b281243120f5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "8dc47322-d58d-492c-8497-59bbdeb6d8be");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "5cac7de0-79fe-4589-9127-5df167463699");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1385a5bb-34bd-4786-b19d-a96e8b3b5477");

            migrationBuilder.CreateIndex(
                name: "IX_SampleHistories_SampleId1",
                table: "SampleHistories",
                column: "SampleId1");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleHistories_Samples_SampleId1",
                table: "SampleHistories",
                column: "SampleId1",
                principalTable: "Samples",
                principalColumn: "SampleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleHistories_Samples_SampleId1",
                table: "SampleHistories");

            migrationBuilder.DropIndex(
                name: "IX_SampleHistories_SampleId1",
                table: "SampleHistories");

            migrationBuilder.DropColumn(
                name: "SampleId1",
                table: "SampleHistories");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "d6b26b9a-3881-49a5-856e-84266c77af86");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "971b475a-bd15-4f22-8411-3a440b12b9c8");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "20c07ef7-0b19-46e3-8774-f1c5a7f7c5bf");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "fce5780c-3025-49df-94e1-5d365769b8bd");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "67d00d25-cb58-4411-937a-c1c651746699");
        }
    }
}
