using Applications.DTOs;
using Common.Helpers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Factories
{
    public class ChainOfCustodyPdfFactory
    {
        public static ChainOfCustodyPdfModel Create(ChainOfCustodyDto dto)
        {
            return new ChainOfCustodyPdfModel
            {
                COCId = dto.COCId,
                ClientName = dto.Client?.ClientName ?? "N/A",
                ORNumber = dto.ORNumber,
                IsRegularTAT = dto.IsRegularTAT,
                Comments = dto.Comments,
                Samples = dto.Samples.Select(s => new SamplePdfModel
                {
                    ProductName = s.Product?.ProductName ?? "N/A",
                    SampleSource = s.SampleSource,
                    SampledDate = s.SampledDate,
                    Quantity = s.Quantity,
                    TestRequired = s.TestPropertyCategory.TestPropertyCategoryName,
                    Notes = s.Notes,
                    QRCode = s.QRCode
                }).ToList()
            };
        }
    }
}
