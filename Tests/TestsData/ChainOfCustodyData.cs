using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.TestsData
{
    public static class ChainOfCustodyData
    {
        public static ChainOfCustodyDto GetCOC()
        {
            return new ChainOfCustodyDto
            {
                COCId = 1,
                ClientId = 100,
                IsRegularTAT = true,
                ORNumber = "OR-123456",
                Comments = "Test comments",
                Samples = new List<SampleDto>
            {
                new SampleDto
                {
                    SampleId = Guid.NewGuid(),
                    ProductId = 1,
                    SampleSource = "Tank 1",
                    SampledDate = DateTime.UtcNow.AddDays(-1),
                    Quantity = 10,
                    //TestRequired = "Sulfur Content"
                }
            }
            };
        }
    }
}
