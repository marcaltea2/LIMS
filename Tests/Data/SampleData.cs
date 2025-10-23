using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class SampleData
    {
        public static List<Sample> GetSamples() => new()
        {
            new Sample
            {
                SampleId = Guid.NewGuid(),
                COCId = 1,
                ProductId = 1,
                SampleSource = "Plant Site A",
                SampledDate = DateTime.Now.AddDays(-7),
                Quantity = 3,
                RequiredTestId = 1,
                Notes = "Initial batch quality check.",
                StatusId = 1,
                QRCode = "QR-001",
                IsReturned = false,
                IsReceived = true,
                DateReceived = DateTime.Now.AddDays(-6),
                ReceivedById = 2
            },
            new Sample
            {
                SampleId = Guid.NewGuid(),
                COCId = 2,
                ProductId = 2,
                SampleSource = "Warehouse B",
                SampledDate = DateTime.Now.AddDays(-3),
                Quantity = 2,
                RequiredTestId = 2,
                Notes = "Post-shipment test sample.",
                StatusId = 2,
                QRCode = "QR-002",
                IsReturned = false,
                IsReceived = true,
                DateReceived = DateTime.Now.AddDays(-2),
                ReceivedById = 3
            },
            new Sample
            {
                SampleId = Guid.NewGuid(),
                COCId = 3,
                ProductId = 3,
                SampleSource = "Customer Site C",
                SampledDate = DateTime.Now.AddDays(-1),
                Quantity = 1,
                RequiredTestId = 3,
                Notes = "Returned sample for retesting.",
                StatusId = 3,
                QRCode = "QR-003",
                IsReturned = true,
                DateReturned = DateTime.Now,
                ReturnedById = 1,
                Remarks = "Damaged sample container",
                IsReceived = false
            }
        };
    }
}
