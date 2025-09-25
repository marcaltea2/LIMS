using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data_Access.Migrations
{
    /// <inheritdoc />
    public partial class SeedTestProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "1cf26de2-8720-4e7f-bd3d-420a0dc0ed78");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "21b3ee89-be1f-4dee-9ce9-17ea8c9d725e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "0c2bd2af-6518-4c7e-820a-e7d7da41a0f0");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "5b0c8dd1-d412-49b8-8fe2-47909f959990");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "510d22f8-9f60-4577-8cd8-c68cc7ba261a");

            migrationBuilder.InsertData(
                table: "TestProperties",
                columns: new[] { "TestPropertyId", "PropertyName", "TestMethod" },
                values: new object[,]
                {
                    { 1, "Appearance", "Visual" },
                    { 2, "Color, ASTM Color", "ASTM D1500" },
                    { 3, "Density at 15°C, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 4, "Flash Point, PMCC, °C", "ASTM D93 Proc. A" },
                    { 5, "Kinematic Viscosity at 40°C, cSt.", "ASTM D445" },
                    { 6, "Kinematic Viscosity at 37.8°C, cSt.", "ASTM D445" },
                    { 7, "Viscosity at 100°F, SSU", "ASTM D2161" },
                    { 8, "Sediments and Water", "ASTM D2709" },
                    { 9, "Sulfur, ppm or wt. %", "ASTM D2622 or ASTM D5453" },
                    { 10, "Lubricity, HFRR", "ASTM D6079" },
                    { 11, "FAME, %vol.", "EN 14078 or Irox" },
                    { 12, "Methyl Laurate, C12", "Calculated" },
                    { 13, "Moisture Content, %vol.", "ASTM D6304 / ASTM E203" },
                    { 14, "Calorific Value", "ASTM D4868" },
                    { 15, "Copper Corrosion at 50°C", "ASTM D130" },
                    { 16, "Derived Cetane Number", "ASTM D6890" },
                    { 17, "Ash, % mass", "ASTM D482" },
                    { 18, "Cloud Point, °C", "ASTM D2500" },
                    { 19, "Pour Point, °C", "ASTM D97" },
                    { 20, "Water By Distillation, %vol.", "ASTM D95" },
                    { 21, "Cellular Adenosine Triphosphate", "ASTM D7687" },
                    { 22, "Flash Point at Room Temperature, °C", "In-House" },
                    { 23, "Color", "Visual" },
                    { 24, "Distillation, °C", "ASTM D86 (Automatic)" },
                    { 25, "Vapor Pressure at 37.8°C, kPa", "ASTM D5191" },
                    { 26, "Research Octane Number", "ASTM D2699" },
                    { 27, "Motor Octane Number", "ASTM D2700" },
                    { 28, "Existent Gum", "ASTM D381" },
                    { 29, "Color, Saybolt Color", "ASTM D156 / ASTM D6045 / ASTM D6045" },
                    { 30, "Flash Point, TCC, °C, °C", "ASTM D56" },
                    { 31, "Color, Saybolt Color", "ASTM D156 / ASTM D6045" },
                    { 32, "Electrical Conductivity, pS/m", "ASTM D2624" },
                    { 33, "Freezing Point, °C", "ASTM D2386" },
                    { 34, "Existent Gum", "ASTM D381 or IP 540" },
                    { 35, "Copper Corrosion at 100°C", "ASTM D130" },
                    { 36, "MSEP Rating", "ASTM D7224" },
                    { 37, "Lead Content, ppm", "AAS" },
                    { 38, "Vapor Pressure at 37.8°C, kPa", "ASTM D323 or ASTM D5191" },
                    { 39, "Water Reaction Interface Rating", "ASTM D1094" },
                    { 40, "Density at 15°C, kg/L", "ASTM D1298" },
                    { 41, "Flash Point, PMCC, °CCC, °C", "ASTM D93" },
                    { 42, "Kinematic Viscosity at 50°C, cSt.", "ASTM D445" },
                    { 43, "Sediments and Water", "ASTM D1796" },
                    { 44, "Sulfur, ppm or wt. %", "ASTM D2622 or ASTM D4294" },
                    { 45, "Sodium", "AAS" },
                    { 46, "Vanadium", "AAS" },
                    { 47, "Cleanliness Rating", "ASTM D4740" },
                    { 48, "Compatibility Test", "ASTM D4740" },
                    { 49, "Ethanol, %vol.", "In-House or ASTM D5845" },
                    { 50, "Methanol, %vol.", "ASTM D5845" },
                    { 51, "Water Content, %vol.", "ASTM E203" },
                    { 52, "Oxygenates, %vol.", "ASTM D5845 or ASTM D4815" },
                    { 53, "Total Acid Number, mg KOH/g", "ASTM D974 or ASTM D664" },
                    { 54, "Microcarbon Residue Test", "ASTM D4530" },
                    { 55, "FAME Content, %vol.", "EN 14103 (Modified)" },
                    { 56, "Group Metals:", "ICP" },
                    { 57, "(Na + K) and (Ca + Mg)", "" },
                    { 58, "Methyl Laurate", "EN 14103 (Modified) or EN 14331 (Modified)" },
                    { 59, "Oxidation Stability at 110°C", "EN 14112" },
                    { 60, "Sulfated Ash, % mass", "ASTM D874" },
                    { 61, "Moisture Content, %vol.", "ASTM E203 / ASTM D6304" },
                    { 62, "Filter Blocking Tendency", "ASTM D2068" },
                    { 63, "Cold Soak Filterability Test", "ASTM D7501" },
                    { 64, "Density at 20°C, kg/L", "ASTM D4052" },
                    { 65, "Density at 15°C, kg/L", "ASTM D4052" },
                    { 66, "pH", "ASTM D6423" },
                    { 67, "API Gravity", "ASTM D287" },
                    { 68, "Specific Gravity at 60°F, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 69, "Density at 86°F, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 70, "Kinematic Viscosity at 100°C, cSt.", "ASTM D445" },
                    { 71, "Viscosity Index", "ASTM D2270" },
                    { 72, "Viscosity at 210°F, SSU", "ASTM D2161" },
                    { 73, "Viscosity Gravity Constant", "ASTM D2501" },
                    { 74, "Sediments", "Visual" },
                    { 75, "Free Water", "Crackle Test" },
                    { 76, "Scent/ Odor", "Olfactory" },
                    { 77, "Flash Point, COC, °C", "ASTM D92" },
                    { 78, "Flash Point, PMCC, °CCC, °C", "ASTM D93 Proc. A" },
                    { 79, "Foam Tendency, mL", "ASTM D892" },
                    { 80, "Foam Stability, mL", "ASTM D892" },
                    { 81, "Zn, ppm or %wt.", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 82, "Ca, ppm or %wt.", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 83, "Mg, ppm or %wt.", "ASTM D5185 / ASTM D6443" },
                    { 84, "P, ppm or %wt.", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 85, "S, ppm or %wt.", "ASTM D2622 / ASTM D4927 / ASTM D6443" },
                    { 86, "B, ppm or %wt.", "ASTM D5185" },
                    { 87, "Mo, ppm or %wt.", "ASTM D5185" },
                    { 88, "Cu, ppm or %wt.", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 89, "Ba, ppm or %wt.", "ASTM D4927 / ASTM D5185" },
                    { 90, "Total Base Number, mg KOH/g", "ASTM D2896" },
                    { 91, "Total Acid Number, mg KOH/g", "ASTM D974 or ASTM 664" },
                    { 92, "Cranking Viscosity", "ASTM D5293" },
                    { 93, "Demulsibility at 82.2°C", "ASTM D1401" },
                    { 94, "Emulsion Test at 82.2°C", "ASTM D1401" },
                    { 95, "Emulsion Test at 54.4°C", "ASTM D1401" },
                    { 96, "Refractive Index at 20°C", "ASTM D1218" },
                    { 97, "Refractive Intercept", "Calculated" },
                    { 98, "Pour Point, °C", "ASTM D97 or ASTM D5950" },
                    { 99, "pH", "In-House" },
                    { 100, "Saponification Number", "ASTM D94" },
                    { 101, "Dielectric Strength", "ASTM D877" },
                    { 102, "Moisture Content, %vol.", "ASTM D6304 or ASTM E203" },
                    { 103, "Pentane Insolubles", "ASTM D893" },
                    { 104, "Toluene Insolubles", "ASTM D893" },
                    { 105, "Particle Count", "ISO 4406" },
                    { 106, "Specific Gravity at 60°F", "ASTM D1298 / ASTM D4052" },
                    { 107, "Total Acid Number, mg KOH/g", "ASTM D974 / ASTM D664" },
                    { 108, "Scent", "Olfactory" },
                    { 109, "pH", "ASTM D1287" },
                    { 110, "Emulsion Test, mL", "In-house" },
                    { 111, "Total Acid Number, mg KOH/g", "ASTM D974/ASTM D664" },
                    { 112, "Water Content, %vol.", "ASTM D95" },
                    { 113, "Pour Point, °C", "ASTM D97 / ASTM D5950" },
                    { 114, "Sulfur, ppm or wt.%", "ASTM D2622 / ASTM D4927 / ASTM D6443" },
                    { 115, "Noack Volatility, % mass", "ASTM D5800, Proc. B" },
                    { 116, "Particle Count", "ISO 4006" },
                    { 117, "Moisture Content, %vol.", "ASTM D6304 or ASTM E203 or ASTM D1533" },
                    { 118, "Odor", "Olfactory" },
                    { 119, "Odor/Scent", "Olfactory" },
                    { 120, "Flash Point, TCC, °C", "ASTM D56" },
                    { 121, "Si, ppm or %wt.", "ASTM D5185" },
                    { 122, "Solubility in Water", "In-House" },
                    { 123, "Saponification Value", "AOCS Cd 3-25" },
                    { 124, "Moisture Content", "ASTM D6304 / ASTM E203" },
                    { 125, "Color", "ASTM D1500" },
                    { 126, "Fe, ppm or wt.%", "AAS or ASTM D5185 or ASTM D4951 or ASTM D4927" },
                    { 127, "Mg, ppm or wt.%", "AAS or ASTM D5185 or ASTM D4951 or ASTM D4927" },
                    { 128, "Ca, ppm or wt.%", "AAS or ASTM D5185 or ASTM D4951 or ASTM D4927" },
                    { 129, "K, ppm or wt.%", "AAS or ASTM D5185 or ASTM D4951 or ASTM D4927" },
                    { 130, "Mn, ppm or wt.%", "AAS or ASTM D5185 or ASTM D4951 or ASTM D4927" },
                    { 131, "Solubility in petroleum products", "In-House" },
                    { 132, "Color upon doping in base gasoline at acceptable treat rate", "ASTM D1500 / Visual" },
                    { 133, "Texture", "Visual" },
                    { 134, "Penetration at 25°C, 60X,", "ASTM D217" },
                    { 135, "Penetration at 25°C, 10kX,", "ASTM D217" },
                    { 136, "Penetration at 25°C, 100kX", "ASTM D217" },
                    { 137, "Dropping Point, °C", "ASTM D2265" },
                    { 138, "Copper Corrosion at 100°C", "ASTM D4048" },
                    { 139, "Moisture Content, %vol.", "ASTM E203" },
                    { 140, "pH", "FMVSS 116 S6.4" },
                    { 141, "Penetration at 25°C", "ASTM D5" },
                    { 142, "R & B Softening Point", "ASTM D36" },
                    { 143, "Density at 15°C, kg/L", "ASTM D70" },
                    { 144, "% Butane Composition", "ASTM D2163" },
                    { 145, "% Pentane Composition", "ASTM D2163" },
                    { 146, "% Unsaturates", "ASTM D2163" },
                    { 147, "Color, ASTM", "ASTM D1500" },
                    { 148, "Density at 30°C, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 149, "KV at 100˚C, cSt.", "ASTM D445" },
                    { 150, "Free Water", "Crackle" },
                    { 151, "KV at 100°C, cSt.", "ASTM D445" },
                    { 152, "S, ppm or %wt.", "ASTM D2262 / ASTM D4927 / ASTM D6443" },
                    { 153, "KV at 40°C, cSt.", "ASTM D445" },
                    { 154, "Foaming Tendency, mL", "ASTM D892" },
                    { 155, "Foaming Stability, mL", "ASTM D892" },
                    { 156, "Particulate Contamination", "ISO 11500/4406" },
                    { 157, "KV at 40˚C, cSt.", "ASTM D445" },
                    { 158, "Water, % vol.", "ASTM D95" },
                    { 159, "Cranking Viscosity at -15°C, cP", "ASTM D5293" },
                    { 160, "Free Water", "Visual" },
                    { 161, "Copper Corrosion at 100˚C", "ASTM D130" },
                    { 162, "Copper Corrosion at 50˚C", "In-House" },
                    { 163, "Emulsion Test, mL", "In-House" },
                    { 164, "Specific Gravity at 15.6°C, kg/L", "ASTM D4052" },
                    { 165, "Color, Saybolt", "ASTM D165 / ASTM D6045" },
                    { 166, "Density at 15.6°C, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 167, "Specific Gravity at 15°C, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 168, "Specific Gravity at 15.6°C, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 169, "Density at 20°C, kg/L", "ASTM D1298 / ASTM D4052" },
                    { 170, "KV at 40°C, cSt", "ASTM D445" },
                    { 171, "KV at 100°C, cSt", "ASTM D445" },
                    { 172, "Total Acid Number, mg KOH/g", "ASTM D974" },
                    { 173, "Emulsion Test at 54.4°C, 30 mins, oil-water-lacy cuff, mL", "ASTM D1401" },
                    { 174, "Water Separability at 54°C, 30 mins, oil-water-emulsion, mL", "ASTM D1401" },
                    { 175, "Water Separability at 82°C, 60 mins, oil-water-emulsion, mL", "ASTM D1401" },
                    { 176, "Water content, % vol.", "ASTM D95" },
                    { 177, "Cranking Viscosity at -20°C, cP", "ASTM D5293" },
                    { 178, "Copper Corrosion at 100°C, 3hrs", "ASTM D130" },
                    { 179, "Distillation Temp., °C", "ASTM D86 (Automatic)" },
                    { 180, "IBP", "ASTM D86 (Automatic)" },
                    { 181, "10% vol. recovered", "ASTM D86 (Automatic)" },
                    { 182, "50% vol. recovered", "ASTM D86 (Automatic)" },
                    { 183, "90% vol. recovered", "ASTM D86 (Automatic)" },
                    { 184, "Dry Point", "ASTM D86 (Automatic)" },
                    { 185, "FBP", "ASTM D86 (Automatic)" },
                    { 186, "Residue, %vol.", "ASTM D86 (Automatic)" },
                    { 187, "Dielectric Breakdown Voltage (DES)", "ASTM D877" },
                    { 188, "Cranking Viscosity at -10°C, cP", "ASTM D5293" },
                    { 189, "Cranking Viscosity at -25°C, cP", "ASTM D5293" },
                    { 190, "Cranking Viscosity at -30°C, cP", "ASTM D5293" },
                    { 191, "Cranking Viscosity at -35°C, cP", "ASTM D5293" },
                    { 192, "Emulsion Test", "In-house" },
                    { 193, "Kinematic Viscosity at 40⁰C, cSt.", "ASTM D445" },
                    { 194, "Kinematic Viscosity at 100⁰C, cSt.", "ASTM D445" },
                    { 195, "B, ppm or wt. %", "ASTM D5185" },
                    { 196, "Ba, ppm or wt. %", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 197, "Ca, ppm or wt. %", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 198, "Fe, ppm or wt. %", "ASTM D5185" },
                    { 199, "S, ppm or wt. %", "ASTM D2622 / ASTM D4927 / ASTM D6443" },
                    { 200, "Mg, ppm or wt. %", "ASTM D4927 / ASTM D6443" },
                    { 201, "Mo, ppm or wt. %", "ASTM D5185" },
                    { 202, "N, ppm or wt. %", "3rd party" },
                    { 203, "P, ppm or wt. %", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 204, "Zn, ppm or wt. %", "ASTM D4927 / ASTM D5185 / ASTM D6443" },
                    { 205, "Moisture Content, % vol.", "ASTM D6304 / E203" },
                    { 206, "Acid Number, mg KOH/g", "ASTM D974" },
                    { 207, "pH", "In-house" },
                    { 208, "Refractive Index at 25°C", "ASTM D1218" },
                    { 209, "Refractive Index at 30°C", "ASTM D1218" },
                    { 210, "Saponification Number, mg KOH/g", "AOCS Cd 3-25" },
                    { 211, "Saponification Number, mg KOH/g", "ASTM D94" }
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
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "TestProperties",
                keyColumn: "TestPropertyId",
                keyValue: 211);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "1b36ddff-29f2-465a-a08d-c80c36b3706e");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "da59ae0b-66e9-448b-bace-6b67421229a9");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "6993f4fb-a729-4157-b69c-1814c871f582");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "b3f4345b-b02f-42e5-b715-39eddef59bc5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "528dbd4c-f87a-4bb1-a126-8b77bdd486a4");
        }
    }
}
