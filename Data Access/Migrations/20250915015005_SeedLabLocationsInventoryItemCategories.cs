using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedLabLocationsInventoryItemCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "e683288c-29ce-41c7-bd3e-19c4e6532474");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "23869a2c-f84a-45b1-85d4-22cf4b8d63c4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "fcb903ef-2b22-4a60-bbd0-469cda50e9f5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c7174b57-e004-4e9c-8644-1da458d6453a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7b031db3-782e-45f4-a316-8412831a6a6d");

            migrationBuilder.InsertData(
                table: "InventoryItemCategories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Laboratory Reagents" },
                    { 2, "Chemicals" },
                    { 3, "Glasswares" },
                    { 4, "Office Supplies" },
                    { 5, "Equipment" }
                });

            migrationBuilder.InsertData(
                table: "LabLocations",
                columns: new[] { "LabLocationId", "Address", "Name", "Site" },
                values: new object[,]
                {
                    { 1, "Jesus, Manila, Philippines", "Petron Research & Laboratory Center", "Manila" },
                    { 2, "Petron Corporation Mandaue Terminal, Looc, Mandaue City, Cebu", "Petron Research & Testing Center – Mandaue", "Mandaue Terminal, Looc, Mandaue City, Cebu" },
                    { 3, "San Vicente, Casinglot, Tagoloan, Misamis Oriental", "Petron Research & Testing Center – Tagoloan", "Tagoloan Terminal" },
                    { 4, "Brgy. 128 Zone 10, Vitas, Tondo, Manila", "Petron Research & Testing Center – Harbor", "Manila North Harbor Center" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InventoryItemCategories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "InventoryItemCategories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "InventoryItemCategories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "InventoryItemCategories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "InventoryItemCategories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b693f8eb-310c-48b5-a321-88b4a3cddde7");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "50f6b876-788e-48d8-ae80-a7e380224ae0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "7c2e2461-d41e-4f46-a51e-fc2f9f6c3ee3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "28f00144-ecbc-4183-b17d-893bcc44d9a4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "05b0a651-93e1-4fe8-89a0-ec15374325a2");
        }
    }
}
