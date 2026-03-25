using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddBaseEntity_all : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TestPropertyMethods",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "TestPropertyMethods",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "TestPropertyMethods",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "TestPropertyMethods",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TestPropertyCategories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "TestPropertyCategories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "TestPropertyCategories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "TestPropertyCategories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TestProperties",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "TestProperties",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "TestProperties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "TestProperties",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ProductTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ProductTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "ProductTypes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "ProductTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Products",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Products",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "LabLocations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "LabLocations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "LabLocations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "LabLocations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "InventoryItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "InventoryItems",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "InventoryItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "InventoryItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Equipments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "Equipments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Equipments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "7a1483ee-86ed-46ce-9691-6dd715a42d31");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "e8a94ac0-7dbd-4deb-b505-07110b2ce10e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "eb0aa445-0643-46bc-a378-ff7355934adb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "3b399f75-604d-4d83-855c-3ee37d2d166f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "ed196a70-01ca-412c-a23f-7a6f1520319c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "07713fd0-8dc0-41ee-b235-acbd58dae017");

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 1,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4591), null, null });

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 2,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4594), null, null });

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 3,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4596), null, null });

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 4,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4597), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 1,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4281), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 2,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4285), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 3,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4286), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 4,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4369), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 5,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4370), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 6,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4371), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 7,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4372), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 8,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4373), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 9,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4374), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 10,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4375), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 11,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4379), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 12,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4380), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 13,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4381), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 14,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4382), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 15,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4383), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 16,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4384), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 17,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4385), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 18,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4386), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 19,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4386), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 20,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4387), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 21,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4388), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 22,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4389), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 23,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4390), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 24,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4391), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 25,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4392), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 26,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4393), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 27,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4394), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 28,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4394), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 29,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4395), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 30,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4396), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 31,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4397), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 32,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4398), null, null });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 33,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4399), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5068), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5071), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5072), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5073), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5074), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5075), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5077), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5078), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5079), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5080), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5081), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5082), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5083), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5084), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5085), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5086), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5087), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5088), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5089), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5090), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5091), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5091), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5092), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5093), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5095), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5096), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5097), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5098), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5099), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5100), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5102), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5103), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5104), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5105), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5106), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5107), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5108), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5109), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5110), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5111), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5112), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5113), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5114), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5115), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5116), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 46,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5117), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 47,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5118), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 48,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5119), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 49,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5120), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 50,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5121), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 51,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5122), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 52,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5122), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 53,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5123), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 54,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5124), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 55,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5125), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 56,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5126), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 57,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5127), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 58,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5128), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 59,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5129), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 60,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5130), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 61,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5131), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 62,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5132), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 63,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5133), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 64,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5134), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 65,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5135), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 66,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5136), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 67,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5137), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 68,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5138), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 69,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5139), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 70,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5139), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 71,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5140), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 72,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5141), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 73,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5142), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 74,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5143), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 75,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5144), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 76,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5145), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 77,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5146), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 78,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5147), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 79,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5148), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 80,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5149), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 81,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5227), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 82,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5228), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 83,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5229), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 84,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5230), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 85,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5231), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 86,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5232), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 87,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5233), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 88,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5234), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 89,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5235), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 90,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5236), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 91,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5237), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 92,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5238), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 93,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5239), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 94,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5240), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 95,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5241), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 96,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5242), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 97,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5243), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 98,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5244), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 99,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5245), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 100,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5246), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 101,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5247), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 102,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5248), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 103,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5249), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 104,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5251), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 105,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5251), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 106,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5252), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 107,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5253), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 108,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5254), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 109,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5256), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 110,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5257), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 111,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5257), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 112,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5258), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 113,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5259), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 114,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5260), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 115,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5261), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 116,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5262), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 117,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5263), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 118,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5264), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 119,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5265), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 120,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5266), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 121,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5267), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 122,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5268), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 123,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5269), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 124,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5270), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 125,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5271), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 126,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5272), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 127,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5273), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 128,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5274), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 129,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5275), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 130,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5276), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 131,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5277), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 132,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5278), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 133,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5279), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 134,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5280), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 135,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5281), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 136,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5282), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 137,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5283), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 138,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5284), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 139,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5285), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 140,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5286), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 141,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5287), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 142,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5288), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 143,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5289), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 144,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5290), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 145,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5290), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 146,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5291), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 147,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5292), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 148,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5293), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 149,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5294), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 150,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5295), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 151,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5296), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 152,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5297), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 153,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5298), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 154,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5299), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 155,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5300), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 156,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5301), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 157,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5301), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 158,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5302), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 159,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5303), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 160,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5304), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 161,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5305), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 162,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5310), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 163,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5311), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 164,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5312), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 165,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5313), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 166,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5376), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 167,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5377), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 168,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5378), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 169,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5379), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 170,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5380), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 171,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5381), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 172,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5382), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 173,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5383), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 174,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5384), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 175,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5385), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 176,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5386), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 177,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5387), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 178,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5388), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 179,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5389), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 180,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5391), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 181,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5392), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 182,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5393), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 183,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5394), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 184,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5395), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 185,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5396), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 186,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5397), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 187,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5398), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 188,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5399), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 189,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5400), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 190,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5401), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 191,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5402), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 192,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5403), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 193,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5404), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 194,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5405), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 195,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5406), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 196,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5407), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 197,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5408), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 198,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5409), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 199,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5410), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 200,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5411), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 201,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5412), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 202,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5413), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 203,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5414), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 204,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5415), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 205,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5416), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 206,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5417), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 207,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5418), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 208,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5419), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 209,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5420), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 210,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5421), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 211,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5421), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 212,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5422), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 213,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5423), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 214,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5424), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 215,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5425), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 216,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5426), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 217,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5427), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 218,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5428), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 219,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5429), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 220,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5430), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 221,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5431), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 222,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5432), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 223,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5433), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 224,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5434), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 225,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5435), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 226,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5436), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 227,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5437), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 228,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5438), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 229,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5439), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 230,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5440), null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 231,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5441), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4673), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4676), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4678), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4679), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4680), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4682), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4683), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4684), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4685), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4686), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4687), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4688), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4689), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4690), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4691), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4692), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4693), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4695), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4696), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4697), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4699), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4788), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4790), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4791), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4792), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4793), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4794), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4795), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4796), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4797), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4798), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4799), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4800), null, null });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4801), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4933), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4935), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4936), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 4,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4937), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 5,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4938), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 6,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4939), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 7,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4940), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 8,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4941), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 9,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4941), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 10,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4942), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 11,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4943), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 1,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4872), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 2,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4873), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 3,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4874), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 4,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4875), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 5,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4876), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 6,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4877), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 7,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4877), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 8,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4878), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 9,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4879), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 10,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4879), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 11,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4880), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 12,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4881), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 13,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4882), null, null });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 14,
                columns: new[] { "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4882), null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TestPropertyMethods");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "TestPropertyMethods");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "TestPropertyMethods");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "TestPropertyMethods");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TestPropertyCategories");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "TestPropertyCategories");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "TestPropertyCategories");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "TestPropertyCategories");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "TestProperties");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ProductTypes");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ProductTypes");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ProductTypes");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "ProductTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "LabLocations");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "LabLocations");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "LabLocations");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "LabLocations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "InventoryItems");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Equipments");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "8d0f63f4-37b1-445c-8820-e60b48e28caa");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "81a322c1-9f04-4e06-ac7f-9561edeac544");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "7fd43282-64f7-4288-8f2c-abd916fd1738");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "642a2dba-eef0-4b42-8e95-4e6aeb68886d");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "cc49dc1f-8830-4c18-a5ae-dd124c4c7094");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "5442ede1-7491-4e23-8eb3-ab4d660931dc");
        }
    }
}
