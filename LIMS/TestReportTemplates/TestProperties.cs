using Applications.DTOs;

namespace LIMS.TestReportTemplates
{
    public static class TestProperties
    {
        public static List<TestResultDto> OilTemplate() => new List<TestResultDto>
        {
            AddProperties(1, "Appearance", "Visual (ITM 009)", "Clear", ""),
            AddProperties(2, "Color", "Visual (ITM 010)", "Undyed", ""),
            AddProperties(3, "Density at 15°C, kg/m3", "ASTM D4052", "783.0 max.", ""),
            AddProperties(4, "Copper Corrosion at 50°C, 3hrs.", "ASTM D130", "1 max.", ""),
            AddProperties(5, "Distillation Temp., °C", "ASTM D86 (Automated Method)", "", ""),
            AddProperties(6, "   Initial Boiling Point", "", "Report", ""),
            AddProperties(7, "   10% Recovered", "", "70.0 max.", ""),
            AddProperties(8, "   50% Recovered", "", "90.0 - 121.0", ""),
            AddProperties(9, "   90% Recovered", "", "180.0 max.", ""),
            AddProperties(10, "   Final Boiling Point", "", "221.0 max.", ""),
            AddProperties(11, "   Residue, % vol.", "", "2.0 max.", ""),
            AddProperties(12, "Vapor Pressure at 37.8°C, kPa", "ASTM D5191", "55.0 max.", ""),
            AddProperties(13, "Sulfur Content, ppm*", "ASTM D2622", "50 max.", ""),
        };

        public static List<TestResultDto> GasTemplate() => new List<TestResultDto>
        {
            AddProperties(1, "Appearance", "Visual (ITM 013)", "Clear", ""),
            AddProperties(2, "Color", "ASTM D1500", "Report", ""),
            AddProperties(3, "Density at 15°C, kg/L", "ASTM D4052", "Report", ""),
            AddProperties(4, "KV at 100°C, cSt", "ASTM D445", "9.800 - 12.50", ""),
            AddProperties(5, "KV at 40°C, cSt", "ASTM D445", "Report", ""),
            AddProperties(6, "Viscosity Index", "ASTM D2270", "Report", ""),
            AddProperties(7, "Cranking Viscosity at -25°C, cP*", "ASTM D5293", "7,000 max.", ""),
            AddProperties(8, "Total Base Number, mg KOH/g", "ASTM D2896", "5.0 min.", ""),
            AddProperties(9, "Flash Point, COC, °C", "ASTM D92", "200 min.", ""),
            AddProperties(10, "Pour Point, °C*", "ASTM D97", "-30 max.", ""),
            AddProperties(11, "Foam Tendency, mL*", "ASTM D892", "Report -40- Report", ""),
            AddProperties(12, "Foam Stability, mL*", "ASTM D892", "Report -0- Report", ""),
            AddProperties(13, "Zn, %wt.*", "ASTM D5185", "0.09 - 0.12", ""),
            AddProperties(14, "P, %wt.*", "ASTM D5185", "0.08 - 0.10", ""),
            AddProperties(15, "Mo, %wt.*", "ASTM D5185", "0.04 - 0.06", ""),
            AddProperties(16, "Ca, %wt.*", "ASTM D5185", "0.21 - 0.26", ""),
            AddProperties(17, "S, %wt.*", "ASTM D4927", "Report", ""),
            AddProperties(18, "Mg, ppm*", "ASTM D5185", "20 max.", ""),
            AddProperties(19, "Sediments*", "Visual", "Nil", ""),
            AddProperties(20, "Free Water*", "Crackle Test", "Nil", ""),
            AddProperties(21, "Sulfated Ash, %wt.*", "ASTM D874", "1.2 max.", ""),
            AddProperties(22, "Nitrogen Content, %wt.*", "ASTM D5762", "Report", ""),
            AddProperties(23, "Copper Corrosion at 100°C, 3hrs.", "ASTM D130", "1 max.", ""),
        };

        public static List<TestResultDto> LubricantsTemplate() => new List<TestResultDto>
        {
            AddProperties(1, "Appearance", "Visual (ITM 009)", "Clear", ""),
            AddProperties(2, "Color", "ASTM D1500", "Report", ""),
            AddProperties(3, "Density at 15°C, kg/L", "ASTM D4052", "0.8600 - 0.9000", ""),
            AddProperties(4, "Moisture content, % vol.*", "ASTM E203", "0.050 max.", ""),
            AddProperties(5, "Sediments and Water, % vol.", "ASTM D2709", "0.050 max.", ""),
            AddProperties(6, "Filter Blocking Tendency", "IP 387 Procedure B", "2.00 max.", ""),
        };

        public static List<TestResultDto> AshpaltTemplate() => new List<TestResultDto>
        {
            AddProperties(1, "Appearance", "Visual (ITM 009)", "Clear", ""),
            AddProperties(2, "Color", "ASTM D1500", "1.5 max.", ""),
            AddProperties(3, "Density at 15°C, kg/m3", "ASTM D4052", "820.0 - 860.0", ""),
            AddProperties(4, "Flash Point, °C", "ASTM D93", "55.0 min.", ""),
            AddProperties(5, "KV at 40°C, cSt", "ASTM D445", "2.000 - 4.500", ""),
            AddProperties(6, "Moisture Content, ppm*", "ASTM E203", "500 max.", ""),
            AddProperties(7, "Sulfur Content, ppm*", "ASTM D2622", "50 max.", ""),
            AddProperties(8, "Sediments and Water, % vol.", "ASTM D2709", "0.100 max.", ""),
            AddProperties(9, "FAME Content, % vol.", "EN 14078", "1.7 - 2.2", ""),
            AddProperties(10, "Methyl Laurate (C12), % wt.*", "EN 14331 (mod)", "0.80 min.", ""),
            AddProperties(11, "High Heating Value, BTY/lb", "ASTM D4868", "19,600 min.", ""),
            AddProperties(12, "Low Heating Value, BTU/lb", "ASTM D4868", "18,400 min.", ""),
        };

        public static List<TestResultDto> SpecialtyProductsTemplate() => new List<TestResultDto>
        {
            AddProperties(1, "Appearance", "Visual (ITM 012)", "Clear & Bright", ""),
            AddProperties(2, "Color", "Visual (ITM 010)", "Colorless", ""),
            AddProperties(2, "Acidity/Alkalinity, pHe", "ASTM D6423", "6.5 - 9.0", ""),
            AddProperties(3, "Density at 20°C, kg/L", "ASTM D4052", "0.7915 max.", ""),
            AddProperties(3, "Density at 15°C, kg/L", "ASTM D4052", "Report", ""),
            AddProperties(3, "Ethanol Content, % vol.", "ASTM D5501", "99.30 min.", ""),
            AddProperties(3, "Methanol, % vol.", "ASTM D5501", "0.50 max.", ""),
            AddProperties(3, "Water Content, % vol.*", "ASTM E203", "0.500 max.", ""),
        };

        private static TestResultDto AddProperties(int rowNumber, string properties, string testMethod, string testSpec, string testResult) => new TestResultDto
        {
            RowNumber = rowNumber,
            TestProperty = properties,
            TestMethod = testMethod,
            TestSpecification = testSpec,
            Result = testResult
        };
    }
}
