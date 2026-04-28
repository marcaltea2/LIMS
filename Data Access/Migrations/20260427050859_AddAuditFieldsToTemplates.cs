using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditFieldsToTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ProductTypeTemplates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ProductTypeTemplates",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "ProductTypeTemplates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "ProductTypeTemplates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "4e030db8-78db-4062-9128-4ec4002008ea");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "20576ce5-dd22-46d6-a659-df075d9df007");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "e2bcfe3c-d8df-4a99-aa5c-90cc2a5c5f93");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "6961018d-082a-44d6-9056-f482ded48648");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "517bc928-ff3d-45e0-b28a-105459562d1f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "f86f540c-33e1-4b3d-b498-466e11ca7562");

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7423));

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7428));

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7430));

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7431));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7166));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7171));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7172));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7173));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7173));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7174));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7175));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7176));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7178));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7179));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7179));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7181));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7182));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7183));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7184));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7185));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7186));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7187));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7188));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7189));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7190));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7191));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7191));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7192));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 25,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7193));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 26,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7194));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 27,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7195));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 28,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7196));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 29,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7197));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 30,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7197));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 31,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7198));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 32,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7199));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 33,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7200));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7841));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7844));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7845));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7847));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7848));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7850));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7851));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7853));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7854));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7855));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7856));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7858));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7859));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7861));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7862));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7863));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7864));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7866));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7868));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7869));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7874));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7875));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7876));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7877));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7879));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7880));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7881));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7882));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7883));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7921));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7923));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7925));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7926));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7927));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7928));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7929));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7930));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7932));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7933));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7934));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7936));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7937));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7938));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7939));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7941));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 46,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7943));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 47,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7944));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 48,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7945));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 49,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7950));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 50,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7951));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 51,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7952));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 52,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7953));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 53,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7955));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 54,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7956));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 55,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7957));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 56,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7958));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 57,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7959));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 58,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7961));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 59,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7963));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 60,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7964));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 61,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7965));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 62,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7966));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 63,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7966));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 64,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7968));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 65,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7969));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 66,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7970));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 67,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7971));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 68,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7971));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 69,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7972));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 70,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7974));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 71,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7975));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 72,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7975));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 73,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7976));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 74,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7977));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 75,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7978));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 76,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7979));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 77,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7980));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 78,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7981));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 79,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7982));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 80,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7983));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 81,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7984));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 82,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7985));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 83,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7986));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 84,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7987));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 85,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7987));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 86,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7988));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 87,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7989));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 88,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7990));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 89,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7991));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 90,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7992));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 91,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7993));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 92,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7994));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 93,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7995));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 94,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7996));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 95,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7998));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 96,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7999));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 97,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8000));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 98,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8001));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 99,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8001));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 100,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8002));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 101,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8003));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 102,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8004));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 103,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8006));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 104,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8007));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 105,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8008));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 106,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8009));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 107,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8010));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 108,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8011));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 109,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8012));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 110,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8013));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 111,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8014));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 112,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8015));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 113,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8016));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 114,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8017));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 115,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8018));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 116,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8059));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 117,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8060));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 118,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8061));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 119,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8062));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 120,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8063));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 121,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8064));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 122,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8065));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 123,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8065));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 124,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8066));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 125,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8067));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 126,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8068));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 127,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8069));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 128,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8070));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 129,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8071));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 130,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8072));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 131,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8073));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 132,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8074));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 133,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8075));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 134,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8076));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 135,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8077));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 136,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8078));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 137,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8079));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 138,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8080));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 139,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8081));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 140,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8082));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 141,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8083));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 142,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8084));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 143,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8085));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 144,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8086));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 145,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8087));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 146,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8088));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 147,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8088));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 148,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8089));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 149,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8091));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 150,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8092));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 151,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8093));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 152,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8094));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 153,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8095));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 154,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8096));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 155,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8097));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 156,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8098));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 157,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8099));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 158,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8100));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 159,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8101));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 160,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8101));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 161,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8102));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 162,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8103));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 163,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8105));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 164,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8106));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 165,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8107));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 166,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8108));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 167,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8109));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 168,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8110));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 169,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8111));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 170,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8112));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 171,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8113));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 172,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8114));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 173,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8115));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 174,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8116));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 175,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8117));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 176,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8118));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 177,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8119));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 178,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8119));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 179,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8120));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 180,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8121));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 181,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8122));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 182,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8123));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 183,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8124));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 184,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8125));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 185,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8126));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 186,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8127));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 187,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8128));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 188,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8129));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 189,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8130));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 190,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8131));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 191,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8132));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 192,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8133));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 193,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8134));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 194,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8134));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 195,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8136));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 196,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8137));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 197,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8138));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 198,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8139));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 199,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8140));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 200,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8141));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 201,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8178));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 202,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8179));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 203,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8180));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 204,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8181));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 205,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8181));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 206,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8182));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 207,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8183));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 208,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8184));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 209,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8185));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 210,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8186));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 211,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8187));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 212,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8188));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 213,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8189));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 214,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8190));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 215,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8191));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 216,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8192));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 217,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8193));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 218,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8194));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 219,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8194));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 220,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8195));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 221,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8196));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 222,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8197));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 223,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8198));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 224,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8199));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 225,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8200));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 226,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8201));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 227,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8202));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 228,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8203));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 229,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8204));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 230,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8205));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 231,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(8206));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7509));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7512));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7514));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7515));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7516));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7517));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7518));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7519));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7520));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7521));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7522));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7523));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7524));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7525));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7526));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7527));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7528));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7529));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7530));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7531));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7532));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7533));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7535));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7536));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7536));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7537));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7538));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7539));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7540));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7541));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7542));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7543));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7544));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7545));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7736));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7740));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7740));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7741));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7742));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7743));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7744));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7745));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7745));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7746));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7747));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7616));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7617));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7618));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7619));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7620));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7675));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7676));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7676));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7677));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7678));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7679));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7679));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 27, 5, 8, 57, 102, DateTimeKind.Utc).AddTicks(7681));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ProductTypeTemplates");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ProductTypeTemplates");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ProductTypeTemplates");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "ProductTypeTemplates");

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
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4591));

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4594));

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4596));

            migrationBuilder.UpdateData(
                table: "LabLocations",
                keyColumn: "LabLocationId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4597));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4281));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4285));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4286));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4369));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4370));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4371));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4372));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4373));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4374));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4375));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4379));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4380));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4381));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4382));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4383));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4384));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4385));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4386));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4386));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4387));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4388));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4389));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4390));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4391));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 25,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4392));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 26,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4393));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 27,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4394));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 28,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4394));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 29,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4395));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 30,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4396));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 31,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4397));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 32,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4398));

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 33,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4399));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5068));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5071));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5072));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5073));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5074));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5075));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5077));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5078));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5079));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5080));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5081));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5082));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5083));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5084));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5085));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5086));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5087));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5088));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5089));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5090));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5091));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5091));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5092));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5093));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5095));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5096));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5097));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5098));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5099));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5100));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5102));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5103));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5104));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5105));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5106));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5107));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5108));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5109));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5110));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5111));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5112));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5113));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5114));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5115));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5116));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 46,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5117));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 47,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5118));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 48,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5119));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 49,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5120));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 50,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5121));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 51,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5122));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 52,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5122));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 53,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5123));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 54,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5124));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 55,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5125));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 56,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5126));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 57,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5127));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 58,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5128));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 59,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5129));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 60,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5130));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 61,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5131));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 62,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5132));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 63,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5133));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 64,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5134));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 65,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5135));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 66,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5136));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 67,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5137));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 68,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5138));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 69,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5139));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 70,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5139));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 71,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5140));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 72,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5141));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 73,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5142));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 74,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5143));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 75,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5144));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 76,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5145));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 77,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5146));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 78,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5147));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 79,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5148));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 80,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5149));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 81,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5227));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 82,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5228));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 83,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5229));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 84,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5230));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 85,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5231));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 86,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5232));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 87,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5233));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 88,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5234));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 89,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5235));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 90,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5236));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 91,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5237));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 92,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5238));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 93,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5239));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 94,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 95,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5241));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 96,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5242));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 97,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5243));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 98,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5244));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 99,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5245));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 100,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5246));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 101,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5247));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 102,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5248));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 103,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5249));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 104,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5251));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 105,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5251));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 106,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5252));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 107,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5253));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 108,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5254));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 109,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5256));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 110,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5257));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 111,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5257));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 112,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5258));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 113,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5259));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 114,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5260));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 115,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5261));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 116,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5262));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 117,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5263));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 118,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5264));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 119,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5265));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 120,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5266));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 121,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5267));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 122,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5268));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 123,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5269));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 124,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 125,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5271));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 126,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5272));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 127,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5273));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 128,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5274));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 129,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5275));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 130,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5276));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 131,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5277));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 132,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5278));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 133,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5279));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 134,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 135,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5281));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 136,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5282));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 137,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5283));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 138,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5284));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 139,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5285));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 140,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5286));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 141,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5287));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 142,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5288));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 143,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5289));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 144,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 145,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 146,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5291));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 147,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5292));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 148,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5293));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 149,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5294));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 150,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5295));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 151,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5296));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 152,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5297));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 153,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5298));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 154,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5299));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 155,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5300));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 156,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5301));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 157,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5301));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 158,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5302));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 159,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5303));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 160,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5304));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 161,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5305));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 162,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5310));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 163,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5311));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 164,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5312));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 165,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5313));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 166,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5376));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 167,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5377));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 168,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5378));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 169,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5379));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 170,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 171,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5381));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 172,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5382));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 173,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5383));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 174,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5384));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 175,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5385));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 176,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5386));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 177,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5387));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 178,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5388));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 179,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5389));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 180,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5391));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 181,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5392));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 182,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5393));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 183,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5394));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 184,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5395));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 185,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5396));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 186,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5397));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 187,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5398));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 188,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5399));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 189,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 190,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5401));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 191,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5402));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 192,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5403));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 193,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5404));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 194,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5405));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 195,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5406));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 196,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5407));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 197,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5408));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 198,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5409));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 199,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 200,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5411));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 201,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5412));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 202,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5413));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 203,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5414));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 204,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5415));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 205,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5416));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 206,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5417));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 207,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5418));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 208,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5419));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 209,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 210,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5421));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 211,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5421));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 212,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5422));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 213,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5423));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 214,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5424));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 215,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5425));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 216,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5426));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 217,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5427));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 218,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5428));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 219,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 220,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 221,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5431));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 222,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5432));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 223,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5433));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 224,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5434));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 225,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5435));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 226,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5436));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 227,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5437));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 228,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5438));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 229,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5439));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 230,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5440));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 231,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(5441));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4673));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4676));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4678));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4679));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4680));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4682));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4683));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4684));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4685));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4686));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4687));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4688));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4689));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4690));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4691));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4692));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4693));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4695));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4696));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4697));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4699));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4788));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4790));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4791));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4792));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4793));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4794));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4795));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4796));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4797));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4798));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4799));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4800));

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4801));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4933));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4935));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4936));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4937));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4938));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4939));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4940));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4941));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4941));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4942));

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4943));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4872));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4873));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4874));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4875));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4876));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4877));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4877));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4878));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4879));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4879));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4880));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4881));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4882));

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 25, 8, 37, 3, 235, DateTimeKind.Utc).AddTicks(4882));
        }
    }
}
