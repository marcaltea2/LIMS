using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class LaboratoryTestsData
    {
        public static List<LaboratoryTest> GetLabTests() => new()
        {
            new LaboratoryTest
            {
                LabTestId = 101,
                SampleId = Guid.Parse("a1b2c3d4-e5f6-47a8-9b10-112233445566"),
                LTRNumber = "LTR-2025-001",
                DateReceived = new DateTime(2025, 10, 10),
                DateTested = new DateTime(2025, 10, 11),
                BargeNumber = "BN-1001",
                Remarks = "Sample appears clear and odorless.",
                TestedById = 1,
                CertifiedById = 2,
                DateCertified = new DateTime(2025, 10, 12),
                ApprovedById = 3,
                DateApproved = new DateTime(2025, 10, 13),
                IsCertified = true,
                IsApproved = true,
                IsActive = true,
                IsArchived = false,
                CreatedBy = 1,
                CreatedDate = new DateTime(2025, 10, 10)
            },
            new LaboratoryTest
            {
                LabTestId = 102,
                SampleId = Guid.Parse("b2c3d4e5-f6a7-48b9-9c11-223344556677"),
                LTRNumber = "LTR-2025-002",
                DateReceived = new DateTime(2025, 10, 14),
                DateTested = new DateTime(2025, 10, 15),
                BargeNumber = "BN-1002",
                Remarks = "Slight turbidity observed.",
                TestedById = 1,
                CertifiedById = 2,
                DateCertified = new DateTime(2025, 10, 16),
                ApprovedById = 3,
                DateApproved = new DateTime(2025, 10, 17),
                IsCertified = true,
                IsApproved = true,
                IsActive = true,
                IsArchived = false,
                CreatedBy = 1,
                CreatedDate = new DateTime(2025, 10, 14)
            },
            new LaboratoryTest
            {
                LabTestId = 103,
                SampleId = Guid.Parse("c3d4e5f6-a7b8-49c0-9d12-334455667788"),
                LTRNumber = "LTR-2025-003",
                DateReceived = new DateTime(2025, 10, 18),
                DateTested = new DateTime(2025, 10, 19),
                BargeNumber = "BN-1003",
                Remarks = "Oil traces detected during testing.",
                TestedById = 1,
                CertifiedById = 2,
                DateCertified = new DateTime(2025, 10, 20),
                ApprovedById = 3,
                DateApproved = new DateTime(2025, 10, 21),
                IsCertified = true,
                IsApproved = true,
                IsActive = true,
                IsArchived = false,
                CreatedBy = 1,
                CreatedDate = new DateTime(2025, 10, 18)
            }
        };
    }
}
