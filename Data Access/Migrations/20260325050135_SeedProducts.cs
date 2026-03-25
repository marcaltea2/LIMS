using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "bf93e08e-1958-4a26-b20e-f3ec4c18cc72");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "983bb56c-c07a-4313-ab14-6f31135c2623");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "bfe2e59e-1332-4cc4-8469-7ac5510c39f6");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "f45f4bc9-8301-49f0-b3e2-08c7e92f88f4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "8bccafcd-0107-48de-858f-a11c0bba06e3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "46a80dc8-f255-4ffe-94d3-57f711d75786");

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

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "cdc8fb59-c9d5-4533-9782-15a21b9532ed");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "c60b3f34-0f0b-4d3f-9db6-04f591719541");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "684aee98-a102-49ea-9c2b-aee2acc5c486");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "e2a83262-be91-4175-8c0a-eeb9e90d8feb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "aad28b4f-2fa1-4ff2-828a-8d239fa7828c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "ca421b83-931b-48a3-8d7f-76d68a49c148");
        }
    }
}
