using Applications.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummyChainOfCustody
    {
        public static List<ChainOfCustodyDto> ChainOfCustodies = new List<ChainOfCustodyDto>
    {
        new ChainOfCustodyDto
        {
            COCId = 1,
            ClientId = 1,
            IsRegularTAT = true,
            ORNumber = "OR-2025-001",
            Comments = "Urgent sample for water quality testing.",
            IsActive = true,
            CreatedBy = 1,
            CreatedDate = DateTime.Now.AddDays(-2),
            ModifiedBy = null,
            ModifiedDate = null,
            Client = DummyClients.Clients.First(c => c.ClientId == 1),
            Samples = new List<SampleDto>
            {
                new SampleDto
                {
                    SampleId = Guid.NewGuid(),
                    COCId = 1,
                    ProductId = 1,
                    SampleSource = "Deep well pump - Site A",
                    SampledDate = DateTime.Today.AddDays(-1),
                    Quantity = 3,
                    TestRequired = "Bacteriological Analysis",
                    Notes = "Handle with care; keep refrigerated.",
                    StatusId = 2,
                    Product = DummyProducts.Products.First(p => p.ProductId == 1),
                    SampleStatus = DummySampleStatus.SampleStatuses.First(s => s.StatusId == 2)
                },
                new SampleDto
                {
                    SampleId = Guid.NewGuid(),
                    COCId = 1,
                    ProductId = 2,
                    SampleSource = "Reservoir inlet - Zone B",
                    SampledDate = DateTime.Today.AddDays(-1),
                    Quantity = 2,
                    TestRequired = "Chemical Analysis - pH & Chlorine",
                    Notes = "Test within 24 hours.",
                    StatusId = 1,
                    Product = DummyProducts.Products.First(p => p.ProductId == 2),
                    SampleStatus = DummySampleStatus.SampleStatuses.First(s => s.StatusId == 1)
                }
            }
        },

        new ChainOfCustodyDto
        {
            COCId = 2,
            ClientId = 2,
            IsRegularTAT = false,
            ORNumber = "OR-2025-002",
            Comments = "Priority testing for factory wastewater.",
            IsActive = true,
            CreatedBy = 2,
            CreatedDate = DateTime.Now.AddDays(-5),
            ModifiedBy = 3,
            ModifiedDate = DateTime.Now.AddDays(-1),
            Client = DummyClients.Clients.First(c => c.ClientId == 2),
            Samples = new List<SampleDto>
            {
                new SampleDto
                {
                    SampleId = Guid.NewGuid(),
                    COCId = 2,
                    ProductId = 3,
                    SampleSource = "Wastewater outlet pipe - Plant 3",
                    SampledDate = DateTime.Today.AddDays(-3),
                    Quantity = 5,
                    TestRequired = "Heavy Metals Analysis",
                    Notes = "Possible contamination; handle with gloves.",
                    StatusId = 3,
                    Product =  DummyProducts.Products.First(p => p.ProductId == 3),
                    SampleStatus = DummySampleStatus.SampleStatuses.First(s => s.StatusId == 3)
                }
            }
        }
    };
    }
}
