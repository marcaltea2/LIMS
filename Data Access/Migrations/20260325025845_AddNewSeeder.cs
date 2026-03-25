using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class AddNewSeeder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 24);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "ab84bad8-0c8b-4e63-9c85-45962f1a61f6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "6601f849-a8bb-4b7f-b96a-6538edd08e09");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "c5d89b1a-8ced-4521-95a3-551d24659f7a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "f6e1f661-d775-47cb-8671-a8dad0116d6a");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "ab5f90a9-9ece-48f0-91d2-34d9605f17be");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "1854d076-ae11-43b5-8d86-26fea279e385");

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 1,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "TL", "Technical - Lubes" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 2,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "TF", "Technical - Fuel" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 3,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "MF", "Misc - Fuels" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 4,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "ML", "Misc - Lubes" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 5,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "MO", "Misc - Others" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 6,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FA", "Fuels - ADO" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 7,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FA", "Fuels - Avgas" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 8,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FC", "Fuels - CME" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 9,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FE", "Fuels - Ethanol" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 10,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FFA", "Fuels - Fuel Additive" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 11,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FG", "Fuels - Gasoline" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 12,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FJA", "Fuels - Jet A-1" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 13,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FK", "Fuels - Kerosene" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 14,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FL", "Fuels - LPG" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 15,
                column: "ProductTypeName",
                value: "Lubes - AFA 5%");

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 16,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LPO", "Lubes - Process Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 17,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LGO", "Lubes - Gear Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 18,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LHO", "Lubes - Hydraulic Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 19,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LIO", "Lubes - Industrial Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 20,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LMO", "Lubes - Marine Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 21,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LAO", "Lubes - Automotive Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 22,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LS", "Lubes - Special" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 23,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LA", "Lubes - Aftermarket" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 24,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LP", "Lubes - Pbase" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 25,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LFD", "Lubes - Filling/Delivery" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 26,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LM", "Lubes - Miscellaneous" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 27,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LM", "Lubes - Monitoring" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 28,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LIB", "Lubes - Incoming Baseoil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 29,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LIA", "Lubes - Incoming Additive" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 30,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LOCD", "Lubes - Opening/Closing Density" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 31,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LSB", "Lubes - Storage Baseoil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 32,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LSA", "Lubes - Storage Additive" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 33,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LB", "Lubes - Brakefluid" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "IsActive", "ProductCode", "ProductName", "ProductTypeId" },
                values: new object[,]
                {
                    { 1, false, "PR001", "Petron Regatta", 1 },
                    { 2, false, "PR002", "Rev-X SUV SAE 10W-30 API CI-4/SN Plus", 1 },
                    { 3, false, "PR003", "Blaze Racing Multi-Grade/ Ultron Extra", 1 },
                    { 4, false, "PR004", "Blaze Racing Premium Multi-Grade/ Ultron Touring", 1 },
                    { 5, false, "PR005", "Rev-X Multi-Grade API CF/SF SAE 15W-40", 1 },
                    { 6, false, "PR006", "Rev-X Premium Multi-Grade SAE 15W-40", 1 },
                    { 7, false, "PR007", "Rev-X Premium Multi-Grade/Rev-X Trekker", 1 },
                    { 8, false, "PR008", "Rev-X Synthetic Blend", 1 },
                    { 9, false, "PR009", "Rev-X Synthetic Blend SAE 15W-40, API CI-4/SL", 1 },
                    { 10, false, "PR010", "Rev-X HD 4X / Rev-X Pantra", 1 },
                    { 11, false, "PR011", "Blaze Racing Fully Synthetic SAE 0W-20", 1 },
                    { 12, false, "PR012", "Blaze Racing Synthetic Blend/Ultron Rallye", 1 },
                    { 13, false, "PR013", "Blaze Racing Synthetic Blend (II)", 1 },
                    { 14, false, "PR014", "Blaze Racing Premium Multi-Grade", 1 },
                    { 15, false, "PR015", "Petron Motor Oil 30", 1 },
                    { 16, false, "PR016", "Rev-X HD 10W", 1 },
                    { 17, false, "PR017", "Rev-X HD 40", 1 },
                    { 18, false, "PR018", "Rev-X HD 30", 1 },
                    { 19, false, "PR019", "Petron Motor Oil 40", 1 },
                    { 20, false, "PR020", "Blaze Racing Synthetic Blend", 1 },
                    { 21, false, "PR021", "Rev-X Turbo HTP", 1 },
                    { 22, false, "PR022", "Rev-X Premium Multigrade SAE 20W-50, API CI-4", 1 },
                    { 23, false, "PR023", "Rev-X Fully Synthetic SAE 10W-40", 1 },
                    { 24, false, "PR024", "Blaze Racing Synthetic Blend SAE 5W-30, API SN", 1 },
                    { 25, false, "PR025", "Rev-X Fully Synthetic (5W-40)", 1 },
                    { 26, false, "PR026", "Blaze Racing Premium Multi-Grade SAE 10W-30", 1 },
                    { 27, false, "PR027", "Blaze Racing Premium Multi-Grade SAE 15W-40", 1 },
                    { 28, false, "PR028", "Rev-X Multi-Grade SAE 20W-50", 1 },
                    { 29, false, "PR029", "Rev-X Synthetic Blend SAE 10W-40", 1 },
                    { 30, false, "PR030", "Rev-X Hauler 20W-50/Rev-X Multi-Grade SAE 20W-50", 1 },
                    { 31, false, "PR031", "Rev-X Fully Synthetic", 1 },
                    { 32, false, "PR032", "STM 30", 1 },
                    { 33, false, "PR033", "Blaze Racing Fully Synthetic", 1 },
                    { 34, false, "PR034", "Rev-X Premium Multigrade SAE 15W-40 (API CK-4)", 1 },
                    { 35, false, "PR035", "Blaze Racing HTP", 1 },
                    { 36, false, "PR036", "Blaze Racing Fully Synthetic SAE 5W-40", 1 },
                    { 37, false, "PR037", "Blaze Racing Fully Synthetic SAE 0W-20", 1 },
                    { 38, false, "PR038", "Blaze Racing Monograde SAE 30", 1 },
                    { 39, false, "PR039", "Blaze Racing Monograde SAE 40", 1 },
                    { 40, false, "PR040", "Rev-X Hauler 10", 1 },
                    { 41, false, "PR041", "Rev-X Hauler 30", 1 },
                    { 42, false, "PR042", "Rev-X Hauler 40", 1 },
                    { 43, false, "PR043", "Rev-X Hauler 50", 1 },
                    { 44, false, "PR044", "Rev-X HD 50", 1 },
                    { 45, false, "PR045", "Rev-X Multi-Grade (15W-40) API CG-4/SG", 1 },
                    { 46, false, "PR046", "Rev-X Multi-Grade (15W-40) API CH-4/SJ", 1 },
                    { 47, false, "PR047", "Rev-X CH-4 20W-50/ Rev-X Multi-Grade API CH-4 SAE 20W-50", 1 },
                    { 48, false, "PR048", "Rev-X CG-4 20W-50", 1 },
                    { 49, false, "PR049", "Rev-X Synthetic Blend", 1 },
                    { 50, false, "PR050", "Railroad Extra", 1 },
                    { 51, false, "PR051", "STM 40", 1 },
                    { 52, false, "PR052", "Rev-X Multi-Grade (15W-40) API CF-4/SG", 1 },
                    { 53, false, "PR053", "Sprint 4T Multi-Grade / Sprint 4T Extra", 1 },
                    { 54, false, "PR054", "Blaze Racing Synthetic Blend", 1 },
                    { 55, false, "PR055", "Sprint 4T Scooter Synthetic Blend", 1 },
                    { 56, false, "PR056", "Sprint 4T Monograde", 1 },
                    { 57, false, "PR057", "Sprint 4T Synthetic Blend SAE 10W-40", 1 },
                    { 58, false, "PR058", "Sprint 4T Scooter Premium Multi-Grade", 1 },
                    { 59, false, "PR059", "Sprint 4T Mono-Grade (SAE 50)", 1 },
                    { 60, false, "PR060", "Sprint 4T Multi-Grade", 1 },
                    { 61, false, "PR061", "Sprint 4T Enduro/Sprint 4T Premium Multigrade", 1 },
                    { 62, false, "PR062", "Yamalube AT Elite SL/MB 10W-40", 1 },
                    { 63, false, "PR063", "Yamalube AT SL/MB 20W-40", 1 },
                    { 64, false, "PR064", "Yamalube Business SL/MA2 40", 1 },
                    { 65, false, "PR065", "Yamalube Performance SL/MA2 20W-50", 1 },
                    { 66, false, "PR066", "Yamalube ST Supreme", 1 },
                    { 67, false, "PR067", "Honda SL/MB 10W30 (Full Syn)", 1 },
                    { 68, false, "PR068", "Yamalube AT Blue Core SL/MB 10W-40", 1 },
                    { 69, false, "PR069", "Sprint 4T Fully Synthetic HTP 5W-40 (PAO-Based)", 1 },
                    { 70, false, "PR070", "Sprint 4T Fully Synthetic", 1 },
                    { 71, false, "PR071", "Sprint 4T Fully Synthetic HTP SAE 10W-40", 1 },
                    { 72, false, "PR072", "Maxspeed 2T", 1 },
                    { 73, false, "PR073", "Sprint 4T Rider Synthetic Blend SAE 15W-50, API SN JASO MA2", 1 },
                    { 74, false, "PR074", "Sprint 4T Rider Fully Synthetic SAE 5W-40, API SN JASO MA2", 1 },
                    { 75, false, "PR075", "2T Autolube", 1 },
                    { 76, false, "PR076", "2T Powerburn", 1 },
                    { 77, false, "PR077", "Rider 4T Synthetic Blend SAE 15W-50, API SN, JASO MA2", 1 },
                    { 78, false, "PR078", "Rider 4T Synthetic Blend SAE 10W-40", 1 },
                    { 79, false, "PR079", "Rider 4T Multi-Grade SAE 20W-40", 1 },
                    { 80, false, "PR080", "Rider 4T Fully Synthetic SAE 10W-50", 1 },
                    { 81, false, "PR081", "Sprint 4T Synthetic Blend SAE 10W-30", 1 },
                    { 82, false, "PR082", "Sprint 4T Econo", 1 },
                    { 83, false, "PR083", "Sprint 4T Fully Synthetic HTP SAE 10W-40", 1 },
                    { 84, false, "PR084", "2T Premium", 1 },
                    { 85, false, "PR085", "2T Enviro", 1 },
                    { 86, false, "PR086", "Sprint 4T Scooter Fully Synthetic SAE 5W-40", 1 },
                    { 87, false, "PR087", "Sprint 4T Premium Multi-Grade/Sprint 4T Enduro (20W-50)", 1 },
                    { 88, false, "PR088", "Sprint 4T Enduro / Sprint 4T Premium Multi-Grade (15W-40)", 1 },
                    { 89, false, "PR089", "Petron ATF Premium HTP", 1 },
                    { 90, false, "PR090", "Petron ATF Premium", 1 },
                    { 91, false, "PR091", "ISUZU Shift on the Fly GL-5 75W-90", 1 },
                    { 92, false, "PR092", "Petron GX 80W-90 GL-5 LSD", 1 },
                    { 93, false, "PR093", "Petron GX 85W-140 GL-5 LSD", 1 },
                    { 94, false, "PR094", "Petron GEP 140", 1 },
                    { 95, false, "PR095", "Petron STOU", 1 },
                    { 96, false, "PR096", "Petron GEP 80W-90 GL-4", 1 },
                    { 97, false, "PR097", "Petron GX 85W-140", 1 },
                    { 98, false, "PR098", "Petron TF 38", 1 },
                    { 99, false, "PR099", "Petron GST 140", 1 },
                    { 100, false, "PR100", "Petron GHTP Gear Oil", 1 },
                    { 101, false, "PR101", "Petron GST 90", 1 },
                    { 102, false, "PR102", "Petron GX 140", 1 },
                    { 103, false, "PR103", "Petron GX 90", 1 },
                    { 104, false, "PR104", "Petron GX 80W-90", 1 },
                    { 105, false, "PR105", "CVT Fluid (Finished Product)", 1 },
                    { 106, false, "PR106", "TDH Fluid 50", 1 },
                    { 107, false, "PR107", "Petron GEP 90", 1 },
                    { 108, false, "PR108", "Petron Gear Oil 80W-90", 1 },
                    { 109, false, "PR109", "Universal Tractor Oil", 1 },
                    { 110, false, "PR110", "Hydrotur AW 32", 1 },
                    { 111, false, "PR111", "Hydrotur AW 46", 1 },
                    { 112, false, "PR112", "Hydrotur AW 68", 1 },
                    { 113, false, "PR113", "Hydrotur AW 100", 1 },
                    { 114, false, "PR114", "Rev-X Hydraulic Oil 10", 1 },
                    { 115, false, "PR115", "Hydrotur T 32", 1 },
                    { 116, false, "PR116", "Petrotherm 32", 1 },
                    { 117, false, "PR117", "Hydrotur EP 68", 1 },
                    { 118, false, "PR118", "Hydrotur EP 100", 1 },
                    { 119, false, "PR119", "Hydrotur EP 46", 1 },
                    { 120, false, "PR120", "Hydrotur EP 32", 1 },
                    { 121, false, "PR121", "Hydrotur AWX 46", 1 },
                    { 122, false, "PR122", "Hydraulic Oil ISO VG 68", 1 },
                    { 123, false, "PR123", "Hydrotur TEP 77", 1 },
                    { 124, false, "PR124", "Hydrotur TEP 68", 1 },
                    { 125, false, "PR125", "Hydrotur AWGT 32", 1 },
                    { 126, false, "PR126", "Hydrotur AWGT 46", 1 },
                    { 127, false, "PR127", "Hydrotur AWX 32", 1 },
                    { 128, false, "PR128", "Hydrotur AWX 68", 1 },
                    { 129, false, "PR129", "Hydrotur AWX 100", 1 },
                    { 130, false, "PR130", "Hydrotur N 100", 1 },
                    { 131, false, "PR131", "Hydrotur R 32", 1 },
                    { 132, false, "PR132", "Hydrotur R 46", 1 },
                    { 133, false, "PR133", "Hydrotur R 68", 1 },
                    { 134, false, "PR134", "Hydrotur R 100", 1 },
                    { 135, false, "PR135", "Hydrotur R 125", 1 },
                    { 136, false, "PR136", "Hydrotur R 150", 1 },
                    { 137, false, "PR137", "Hydrotur R 185", 1 },
                    { 138, false, "PR138", "Hydrotur R 220", 1 },
                    { 139, false, "PR139", "Hydrotur R 320", 1 },
                    { 140, false, "PR140", "Hydrotur R 400", 1 },
                    { 141, false, "PR141", "Hydrotur T 46", 1 },
                    { 142, false, "PR142", "Hydrotur T 68", 1 },
                    { 143, false, "PR143", "Hydrotur SW 68", 1 },
                    { 144, false, "PR144", "Hydrotur SW 220", 1 },
                    { 145, false, "PR145", "Airlube 100", 1 },
                    { 146, false, "PR146", "Airlube 150", 1 },
                    { 147, false, "PR147", "Airlube 220", 1 },
                    { 148, false, "PR148", "Airlube 320", 1 },
                    { 149, false, "PR149", "Hypex EP 68", 1 },
                    { 150, false, "PR150", "Hypex EP 100", 1 },
                    { 151, false, "PR151", "Hypex EP 150", 1 },
                    { 152, false, "PR152", "Hypex EP 220", 1 },
                    { 153, false, "PR153", "Hypex EP 320", 1 },
                    { 154, false, "PR154", "Hypex EP 385", 1 },
                    { 155, false, "PR155", "Hypex EP 460", 1 },
                    { 156, false, "PR156", "Hypex EP 570", 1 },
                    { 157, false, "PR157", "Hypex EP 680", 1 },
                    { 158, false, "PR158", "Hypex EP 1000", 1 },
                    { 159, false, "PR159", "Hypex EP 4000", 1 },
                    { 160, false, "PR160", "Hypex EP 25K", 1 },
                    { 161, false, "PR161", "Petrocyl 680", 1 },
                    { 162, false, "PR162", "Petrocyl S390", 1 },
                    { 163, false, "PR163", "Petrocyl S700", 1 },
                    { 164, false, "PR164", "Petrokut 10", 1 },
                    { 165, false, "PR165", "Petrokut 27", 1 },
                    { 166, false, "PR166", "Petromar DCL 2050", 1 },
                    { 167, false, "PR167", "Petromar DCL 2040", 1 },
                    { 168, false, "PR168", "Petromar DCL 4050", 1 },
                    { 169, false, "PR169", "Petromar DCL 4040", 1 },
                    { 170, false, "PR170", "Petromar DCL 7050", 1 },
                    { 171, false, "PR171", "Petromar HF 4040", 1 },
                    { 172, false, "PR172", "Petromar HF 5040", 1 },
                    { 173, false, "PR173", "Petromar HF 1030", 1 },
                    { 174, false, "PR174", "Petromar HF 5540", 1 },
                    { 175, false, "PR175", "Petromar HF 1050", 1 },
                    { 176, false, "PR176", "Petromar HF 3030", 1 },
                    { 177, false, "PR177", "Petromar HF 3040", 1 },
                    { 178, false, "PR178", "Petromar HF 1540", 1 },
                    { 179, false, "PR179", "Petromar 65", 1 },
                    { 180, false, "PR180", "Petromar HF 2040", 1 },
                    { 181, false, "PR181", "Process Oil 30", 1 },
                    { 182, false, "PR182", "Process Oil 60", 1 },
                    { 183, false, "PR183", "Process Oil 100", 1 },
                    { 184, false, "PR184", "Process Oil 150", 1 },
                    { 185, false, "PR185", "Motorcycle Fork Oil", 1 },
                    { 186, false, "PR186", "Petrosine 68", 1 },
                    { 187, false, "PR187", "Stemol 68", 1 },
                    { 188, false, "PR188", "Zerflo P68", 1 },
                    { 189, false, "PR189", "Zerflo 68", 1 },
                    { 190, false, "PR190", "Petromate Diesel Power Booster", 1 },
                    { 191, false, "PR191", "Petromate Greasaway", 1 },
                    { 192, false, "PR192", "Petromate Oil Saver", 1 },
                    { 193, false, "PR193", "Petron Industrial Coolant Bulk", 1 },
                    { 194, false, "PR194", "Petromate Penetrating Oil", 1 },
                    { 195, false, "PR195", "pCHEM DEF", 1 },
                    { 196, false, "PR196", "Petromate Oil Improver", 1 },
                    { 197, false, "PR197", "Petromate Engine Flush", 1 },
                    { 198, false, "PR198", "Petromate Clean N Shine", 1 },
                    { 199, false, "PR199", "Petromate Gas Saver", 1 },
                    { 200, false, "PR200", "Petromate Supercoolant", 1 },
                    { 201, false, "PR201", "Pbase 006", 1 },
                    { 202, false, "PR202", "Pbase 009", 1 },
                    { 203, false, "PR203", "Pbase 60", 1 },
                    { 204, false, "PR204", "Pbase 80", 1 },
                    { 205, false, "PR205", "Pbase 160BS", 1 },
                    { 206, false, "PR206", "Pbase 500", 1 },
                    { 207, false, "PR207", "Pbase 500J", 1 },
                    { 208, false, "PR208", "Pbase 150", 1 },
                    { 209, false, "PR209", "Pbase 150J", 1 },
                    { 210, false, "PR210", "Pbase 230", 1 },
                    { 211, false, "PR211", "Pbase 1900", 1 },
                    { 212, false, "PR212", "Pbase 6185", 1 },
                    { 213, false, "PR213", "Pbase 6186", 1 },
                    { 214, false, "PR214", "MC - 70", 1 },
                    { 215, false, "PR215", "Marinekote 60", 1 },
                    { 216, false, "PR216", "Petromul SS-1", 1 },
                    { 217, false, "PR217", "MC - 250", 1 },
                    { 218, false, "PR218", "Gearkote 22K", 1 },
                    { 219, false, "PR219", "Gearkote 68K", 1 },
                    { 220, false, "PR220", "Cablekote 70", 1 },
                    { 221, false, "PR221", "Marinekote SS", 1 },
                    { 222, false, "PR222", "Autokote", 1 },
                    { 223, false, "PR223", "Polymer Modified Bitumen", 1 },
                    { 224, false, "PR224", "Hypex EP 2K", 1 },
                    { 225, false, "PR225", "Hypex EP 4K", 1 },
                    { 226, false, "PR226", "Marinekote 500", 1 },
                    { 227, false, "PR227", "Marinekote 10", 1 },
                    { 228, false, "PR228", "Gearfluid 5K", 1 },
                    { 229, false, "PR229", "Gearfluid 2K", 1 },
                    { 230, false, "PR230", "Gearfluid 8K", 1 },
                    { 231, false, "PR231", "Milrol 5K", 1 }
                });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1,
                columns: new[] { "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 2, "Flash Point, COC, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2,
                columns: new[] { "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 3, "Kinematic Viscosity at 40°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3,
                columns: new[] { "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 4, "Pentane Insolubles, %wt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4,
                column: "TestPropertyName",
                value: "Total Base Number, mg KOH/g");

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5,
                column: "TestPropertyName",
                value: "Water by Distillation, %vol.");

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 2, 2, "Flash Point, COC, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 2, 3, "Kinematic Viscosity at 40°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 2, 4, "Pentane Insolubles, %wt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 2, 5, "Total Base Number, mg KOH/g" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 2, 6, "Water by Distillation, %vol." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 3, 7, "Acid Number, mg KOH/g" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 3, 3, "Kinematic Viscosity at 40°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 3, 4, "Pentane Insolubles, %wt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 3, 6, "Water by Distillation, %vol." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 4, 3, "Kinematic Viscosity at 40°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 4, 4, "Pentane Insolubles, %wt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 4, 5, "Total Base Number, mg KOH/g" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 4, 6, "Water by Distillation, %vol." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 5, 2, "Flash Point, COC, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 5, 3, "Kinematic Viscosity at 40°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 5, 4, "Pentane Insolubles, %wt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 5, 5, "Total Base Number, mg KOH/g" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 5, 6, "Water by Distillation, %vol." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 1, "Appearance" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 8, "Color, ASTM Color" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 9, "Density at 15°C, kg/L" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 3, "Kinematic Viscosity at 40°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 3, "Kinematic Viscosity at 100°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 10, "Viscosity Index" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 11, "Zinc, ppm" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 12, "Zinc, mass %" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 13, "Zinc, mass %" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 1, "Sediments" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 6, 14, "Free Water" });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 1, "Automotive Oil" });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 1, "Gear Oil" });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 1, "Hydraulic Oil" });

            migrationBuilder.InsertData(
                table: "TestPropertyCategories",
                columns: new[] { "TestPropertyCategoryId", "IsActive", "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[,]
                {
                    { 4, true, 1, "Industrial Oil" },
                    { 5, true, 1, "Marine Oil" },
                    { 6, true, 1, "Specialty Products" },
                    { 7, true, 1, "Industial Oil" },
                    { 8, true, 1, "Process Oil" },
                    { 9, true, 1, "After Market" },
                    { 10, true, 1, "Pbase Product" },
                    { 11, true, 1, "Asphalt Based" }
                });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 2,
                column: "TestPropertyMethodName",
                value: "ASTM D92");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 3,
                column: "TestPropertyMethodName",
                value: "ASTM D445");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 4,
                column: "TestPropertyMethodName",
                value: "ASTM D893");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 5,
                column: "TestPropertyMethodName",
                value: "ASTM D2896");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 6,
                column: "TestPropertyMethodName",
                value: "ASTM D95");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 7,
                column: "TestPropertyMethodName",
                value: "ASTM D974");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 8,
                column: "TestPropertyMethodName",
                value: "ASTM D1500");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 9,
                column: "TestPropertyMethodName",
                value: "ASTM D1298");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 10,
                column: "TestPropertyMethodName",
                value: "ASTM D2270");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 11,
                column: "TestPropertyMethodName",
                value: "ASTM D5185");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 12,
                column: "TestPropertyMethodName",
                value: "ASTM D4927");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 13,
                column: "TestPropertyMethodName",
                value: "ASTM D6443");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 14,
                column: "TestPropertyMethodName",
                value: "Crackle Test");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 11);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "10a55fd8-35fd-45dc-8d88-01fac3e46d11");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "d3884ef4-0413-4d0f-a53a-38f909ebe786");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "87cf6bfd-6f5d-4603-813f-cf32e9b4c21c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "d67e32f8-97dd-4527-8f20-59437ea9765f");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "d97c6037-429e-428a-b488-e46506333aa4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "489af500-8e68-41d9-874f-c1732c233b75");

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 1,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FD", "Fuels - Diesel" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 2,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FG", "Fuels - Gasoline" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 3,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FK", "Fuels - Kerosene" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 4,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FJA", "Fuels - Jet A-1" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 5,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FAG", "Fuels - Aviation Gasoline" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 6,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FBP", "Fuels - Black Products" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 7,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FEG", "Fuels - E10 Gasoline" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 8,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FB", "Fuels - Biodiesel" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 9,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FBE", "Fuels - Bioethanol" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 10,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "L", "Lubricants" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 11,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LAP", "Lubricants - Aftermarket Products" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 12,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LBO", "Lubricants - Base Oils" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 13,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LIO", "Lubricants - Insulating Oils" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 14,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LS", "Lubricants - Solvents" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 15,
                column: "ProductTypeName",
                value: "Lubricant Additives");

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 16,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LARCO", "Lubricant Additives - Refined Coco Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 17,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FA", "Fuel Additives" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 18,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "FD", "Fuel Dyes" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 19,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "G", "Grease" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 20,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "GA", "Grease Additives" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 21,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "BF", "Brake Fluid" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 22,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "A", "Asphalt" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 23,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "LPG", "LPG" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 24,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "PO", "Process Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 25,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "GO", "Gear Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 26,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "HO", "Hydraulic Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 27,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "IO", "Industrial Oils" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 28,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "MO", "Marine Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 29,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "AO", "Automotive Oil" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 30,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "SP", "Specialty Products" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 31,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "PP", "Pbase Product" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 32,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "AB", "Asphalt-based" });

            migrationBuilder.UpdateData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 33,
                columns: new[] { "ProductTypeCode", "ProductTypeName" },
                values: new object[] { "PAAD", "PAAD" });

            migrationBuilder.InsertData(
                table: "ProductTypes",
                columns: new[] { "ProductTypeId", "IsActive", "ProductTypeCode", "ProductTypeName" },
                values: new object[,]
                {
                    { 34, false, "PFAD", "PFAD" },
                    { 35, false, "PGAD", "PGAD" },
                    { 36, false, "PSAD", "PSAD" },
                    { 37, false, "PMAD", "PMAD" },
                    { 38, false, "PIAD", "PIAD" },
                    { 39, false, "PHAD", "PHAD" },
                    { 40, false, "PGRA", "PGRA" },
                    { 41, false, "PBAD", "PBAD" },
                    { 42, false, "JXTG", "JXTG" }
                });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 1,
                columns: new[] { "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, "Appearance" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 2,
                columns: new[] { "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 2, "Color, ASTM Color" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 3,
                columns: new[] { "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 3, "Density at 15°C, kg/L" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 4,
                column: "TestPropertyName",
                value: "Flash Point, PMCC, °C");

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 5,
                column: "TestPropertyName",
                value: "Kinematic Viscosity at 40°C, cSt.");

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 6,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 6, "Kinematic Viscosity at 37.8°C, cSt." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 7,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 7, "Viscosity at 100°F, SSU" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 8,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 8, "Sediments and Water" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 9,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 9, "Sulfur, ppm or wt. %" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 10,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 11, "Lubricity, HFRR" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 11,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 12, "FAME, %vol." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 12,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 13, "Methyl Laurate, C12" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 13,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 14, "Moisture Content, %vol." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 14,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 16, "Calorific Value" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 15,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 17, "Copper Corrosion at 50°C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 16,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 18, "Derived Cetane Number" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 17,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 19, "Ash, % mass" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 18,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 20, "Cloud Point, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 19,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 21, "Pour Point, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 20,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 22, "Water By Distillation, %vol." });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 21,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 23, "Cellular Adenosine Triphosphate" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 22,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 24, "Flash Point at Room Temperature, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 23,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 1, "Color" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 24,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 5, "Distillation, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 25,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 5, "Vapor Pressure at 37.8°C, kPa" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 26,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 5, "Research Octane Number" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 27,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 5, "Motor Octane Number" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 28,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 5, "Existent Gum" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 29,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 9, "Electrical Conductivity, pS/m" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 30,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 5, "Freezing Point, °C" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 31,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 24, "Lead Content, ppm" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 32,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 5, "Water Reaction Interface Rating" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 33,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 24, "Sodium" });

            migrationBuilder.UpdateData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 34,
                columns: new[] { "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[] { 1, 24, "Vanadium" });

            migrationBuilder.InsertData(
                table: "TestProperties",
                columns: new[] { "TestPropertyId", "IsActive", "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[,]
                {
                    { 37, true, 1, 5, "Oxygenates, %vol." },
                    { 38, true, 1, 5, "Total Acid Number, mg KOH/g" },
                    { 39, true, 1, 5, "Microcarbon Residue Test" },
                    { 40, true, 1, 12, "Oxidation Stability at 110°C" }
                });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 1,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 10, "Automotive Typical" });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 2,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 10, "Hydraulic Typical" });

            migrationBuilder.UpdateData(
                table: "TestPropertyCategories",
                keyColumn: "TestPropertyCategoryId",
                keyValue: 3,
                columns: new[] { "ProductTypeId", "TestPropertyCategoryName" },
                values: new object[] { 10, "Industrial Typical" });

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 2,
                column: "TestPropertyMethodName",
                value: "ASTM D1500");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 3,
                column: "TestPropertyMethodName",
                value: "ASTM D1298");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 4,
                column: "TestPropertyMethodName",
                value: "ASTM D4052");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 5,
                column: "TestPropertyMethodName",
                value: "ASTM D93");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 6,
                column: "TestPropertyMethodName",
                value: "ASTM D445");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 7,
                column: "TestPropertyMethodName",
                value: "ASTM D2161");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 8,
                column: "TestPropertyMethodName",
                value: "ASTM D2709");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 9,
                column: "TestPropertyMethodName",
                value: "ASTM D2622");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 10,
                column: "TestPropertyMethodName",
                value: "ASTM D5453");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 11,
                column: "TestPropertyMethodName",
                value: "ASTM D6079");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 12,
                column: "TestPropertyMethodName",
                value: "EN 14078");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 13,
                column: "TestPropertyMethodName",
                value: "Calculated");

            migrationBuilder.UpdateData(
                table: "TestPropertyMethods",
                keyColumn: "TestPropertyMethodId",
                keyValue: 14,
                column: "TestPropertyMethodName",
                value: "ASTM D6304");

            migrationBuilder.InsertData(
                table: "TestPropertyMethods",
                columns: new[] { "TestPropertyMethodId", "IsActive", "TestPropertyMethodName" },
                values: new object[,]
                {
                    { 15, true, "ASTM E203" },
                    { 16, true, "ASTM D4868" },
                    { 17, true, "ASTM D130" },
                    { 18, true, "ASTM D6890" },
                    { 19, true, "ASTM D482" },
                    { 20, true, "ASTM D2500" },
                    { 21, true, "ASTM D97" },
                    { 22, true, "ASTM D95" },
                    { 23, true, "ASTM D7687" },
                    { 24, true, "In-House" }
                });

            migrationBuilder.InsertData(
                table: "TestProperties",
                columns: new[] { "TestPropertyId", "IsActive", "TestPropertyCategoryId", "TestPropertyMethodId", "TestPropertyName" },
                values: new object[,]
                {
                    { 35, true, 1, 24, "Ethanol, %vol." },
                    { 36, true, 1, 24, "Methanol, %vol." }
                });
        }
    }
}
