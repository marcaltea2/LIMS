using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class TestResultsData
    {
        public static List<TestResult> GetResults() => new()
        {
            new TestResult
            {
                ResultId = 1,
                LabTestId = 101,
                RowNumber = 1,
                TestProperty = "pH Level",
                TestMethod = "pH Meter",
                TestSpecification = "6.5 - 8.5",
                Result = "7.2"
            },
            new TestResult
            {
                ResultId = 2,
                LabTestId = 101,
                RowNumber = 2,
                TestProperty = "Turbidity",
                TestMethod = "Nephelometric",
                TestSpecification = "< 1 NTU",
                Result = "0.8 NTU"
            },
            new TestResult
            {
                ResultId = 3,
                LabTestId = 102,
                RowNumber = 1,
                TestProperty = "Chlorine Content",
                TestMethod = "DPD Colorimetric",
                TestSpecification = "0.2 - 1.0 mg/L",
                Result = "0.5 mg/L"
            }
        };
    }
}
