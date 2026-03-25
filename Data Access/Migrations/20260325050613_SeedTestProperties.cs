using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "0b466ffa-b4a2-4a99-94c6-667dca01fda7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "b77feb19-3b17-473d-a0d7-fa516bd5efde");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "00cc03ca-32fc-4c5f-8bdb-f006bccac75c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "77a873ee-c3a2-4590-a764-34549afeb05b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "1e742ad7-d12d-4447-83dd-dd120d25d438");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "24c8cf61-67ab-492a-b27e-d18d0735ebc3");

            migrationBuilder.InsertData(
                table: "TestProperties",
                columns: new[] { "TestPropertyId", "IsActive", "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[,]
                {
                    { 1, true, 1, 2, "Flash Point, COC, °C" },
                    { 2, true, 1, 3, "Kinematic Viscosity at 40°C, cSt." },
                    { 3, true, 1, 4, "Pentane Insolubles, %wt." },
                    { 4, true, 1, 5, "Total Base Number, mg KOH/g" },
                    { 5, true, 1, 6, "Water by Distillation, %vol." },
                    { 6, true, 2, 2, "Flash Point, COC, °C" },
                    { 7, true, 2, 3, "Kinematic Viscosity at 40°C, cSt." },
                    { 8, true, 2, 4, "Pentane Insolubles, %wt." },
                    { 9, true, 2, 5, "Total Base Number, mg KOH/g" },
                    { 10, true, 2, 6, "Water by Distillation, %vol." },
                    { 11, true, 3, 7, "Acid Number, mg KOH/g" },
                    { 12, true, 3, 3, "Kinematic Viscosity at 40°C, cSt." },
                    { 13, true, 3, 4, "Pentane Insolubles, %wt." },
                    { 14, true, 3, 6, "Water by Distillation, %vol." },
                    { 15, true, 4, 3, "Kinematic Viscosity at 40°C, cSt." },
                    { 16, true, 4, 4, "Pentane Insolubles, %wt." },
                    { 17, true, 4, 5, "Total Base Number, mg KOH/g" },
                    { 18, true, 4, 6, "Water by Distillation, %vol." },
                    { 19, true, 5, 2, "Flash Point, COC, °C" },
                    { 20, true, 5, 3, "Kinematic Viscosity at 40°C, cSt." },
                    { 21, true, 5, 4, "Pentane Insolubles, %wt." },
                    { 22, true, 5, 5, "Total Base Number, mg KOH/g" },
                    { 23, true, 5, 6, "Water by Distillation, %vol." },
                    { 24, true, 6, 1, "Appearance" },
                    { 25, true, 6, 8, "Color, ASTM Color" },
                    { 26, true, 6, 9, "Density at 15°C, kg/L" },
                    { 27, true, 6, 3, "Kinematic Viscosity at 40°C, cSt." },
                    { 28, true, 6, 3, "Kinematic Viscosity at 100°C, cSt." },
                    { 29, true, 6, 10, "Viscosity Index" },
                    { 30, true, 6, 11, "Zinc, ppm" },
                    { 31, true, 6, 12, "Zinc, mass %" },
                    { 32, true, 6, 13, "Zinc, mass %" },
                    { 33, true, 6, 1, "Sediments" },
                    { 34, true, 6, 14, "Free Water" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "f762c8bb-ffaf-45f9-8093-e03252869042");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "ad96ad5e-d76b-4cba-92b5-03285970512b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "3ef457a4-96e2-482e-a58d-b6ffca09e1e5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "8bf619d2-e929-4a7a-bf1e-2ddd57a66716");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "9acf97a4-f00a-4eeb-b6e0-df3d5d603a65");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "1aa76470-ac2e-4a7d-b552-3892f66d6efb");
        }
    }
}
