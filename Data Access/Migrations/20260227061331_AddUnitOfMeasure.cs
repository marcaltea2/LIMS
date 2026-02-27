using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitOfMeasure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UnitOfMeasures",
                columns: table => new
                {
                    UnitOfMeasureId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnitOfMeasureCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitOfMeasureType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitOfMeasures", x => x.UnitOfMeasureId);
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "046b9d23-0200-4083-800a-2ec269257136");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "30a77051-d998-43ef-983b-c954a2cefa2c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "65bae30a-1bbf-4ead-b250-f3f0f8ddc404");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "58a04e86-4bd1-4a55-a7f1-5dc38bbcb956");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "61812358-b28a-41d8-aa2c-52273d00c0b5");

            migrationBuilder.InsertData(
                table: "UnitOfMeasures",
                columns: new[] { "UnitOfMeasureId", "IsActive", "UnitOfMeasureCode", "UnitOfMeasureName", "UnitOfMeasureType" },
                values: new object[,]
                {
                    { 1, false, "L", "Liters", "Quantity" },
                    { 2, false, "ST", "Sample Tube", "Quantity" },
                    { 3, false, "SB", "Sample Bottle", "Quantity" },
                    { 4, false, "H", "Hours", "Service Hour" },
                    { 5, false, "D", "Days", "Service Hour" },
                    { 6, false, "M", "Months", "Service Hour" },
                    { 7, false, "KM", "Kilometers", "Service Hour" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UnitOfMeasures");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "32c8cf84-d1f8-47c3-9d82-9d174958a16b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "72d432a7-ce17-4a5e-932f-89bade6d1a48");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "77c9056c-21f8-414b-9d64-29c8fdfde1a2");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "f94de914-e12e-4c26-bf65-bbb4dd9101b5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "c061c5d4-f65a-499b-9b37-a5b2faa5ed34");
        }
    }
}
