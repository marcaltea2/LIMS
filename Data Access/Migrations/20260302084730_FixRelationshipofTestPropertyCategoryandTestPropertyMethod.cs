using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationshipofTestPropertyCategoryandTestPropertyMethod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestPropertyCategoryId1",
                table: "TestProperties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestPropertyMethodId1",
                table: "TestProperties",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "8e38e7ea-67eb-4546-adc0-db190ba90707");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "a5a01abd-22df-4a2f-9cf3-7f442e1665db");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "040cccf7-d65c-417b-ba6b-959f14f57583");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "02d95487-7c96-4baa-aeb3-165cc8e592b5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "89222213-3a26-4b80-84ad-a386a0728e4e");

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 35,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 36,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 37,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 38,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 39,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 40,
                columns: new[] { "TestPropertyCategoryId1", "TestPropertyMethodId1" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_TestProperties_TestPropertyCategoryId1",
                table: "TestProperties",
                column: "TestPropertyCategoryId1");

            migrationBuilder.CreateIndex(
                name: "IX_TestProperties_TestPropertyMethodId1",
                table: "TestProperties",
                column: "TestPropertyMethodId1");

            migrationBuilder.AddForeignKey(
                name: "FK_TestProperties_TestPropertyMethods_TestPropertyMethodId1",
                table: "TestProperties",
                column: "TestPropertyMethodId1",
                principalTable: "TestPropertyMethods",
                principalColumn: "TestPropertyMethodId");

            migrationBuilder.AddForeignKey(
                name: "FK_TestProperties_TestPropertytCategories_TestPropertyCategoryId1",
                table: "TestProperties",
                column: "TestPropertyCategoryId1",
                principalTable: "TestPropertytCategories",
                principalColumn: "TestPropertyCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TestProperties_TestPropertyMethods_TestPropertyMethodId1",
                table: "TestProperties");

            migrationBuilder.DropForeignKey(
                name: "FK_TestProperties_TestPropertytCategories_TestPropertyCategoryId1",
                table: "TestProperties");

            migrationBuilder.DropIndex(
                name: "IX_TestProperties_TestPropertyCategoryId1",
                table: "TestProperties");

            migrationBuilder.DropIndex(
                name: "IX_TestProperties_TestPropertyMethodId1",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "TestPropertyCategoryId1",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "TestPropertyMethodId1",
                table: "TestProperties");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "b4e2623b-7080-4037-8c94-61b07ef40fb6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "a92154a5-b306-4cdb-9633-bf509a1a434b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "d0775fd5-74b0-4fd4-a508-5ccb565f59a4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "c2e1b5c8-7e46-48e1-8b80-da599225513e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "ec16bc63-7a0c-4860-b039-37a6addbf846");
        }
    }
}
