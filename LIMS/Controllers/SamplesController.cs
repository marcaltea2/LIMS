using Applications.DTOs;
using Applications.Interfaces;
using Common.Helpers;
using Common.Helpers.Models;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace LIMS.Controllers
{
    [Authorize]
    public class SamplesController : Controller
    {
        private readonly ISampleService _sampleService;

        public SamplesController(ISampleService sampleService)
        {
            _sampleService = sampleService;
        }

        public async Task<IActionResult> Index(string category, string title)
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var clientId = User.GetClientId();
            var role = User.GetUserRole();

            ViewData["Title"] = title;
            ViewBag.UserRole = role;

            var samples = await GetSamples(userId, clientId, role!, category);

            return View(samples);
        }

        private async Task<List<SampleListVM>> GetSamples(int userId, int? clientId, string role, string category)
        {
            var samples = await GetSampleQuery(userId, clientId, role, category);

            return samples?.Select(c => new SampleListVM
            {
                SampleId = c.SampleId,
                LabTestId = c.LaboratoryTest?.LabTestId ?? 0,
                ClientName = c.ChainOfCustody?.Client?.ClientName ?? "",
                ProductName = c.Product.ProductName,
                SampleSource = c.SampleSource ?? "",
                SampledDate = c.SampledDate,
                Quantity = c.Quantity,
                RequestedBy = c.ChainOfCustody?.CreatedByUser?.Username ?? "",
                TestedBy = c.LaboratoryTest?.TestedBy?.Username ?? "",
                StatusId = c.StatusId,
                Status = c.SampleStatus.StatusName,
                LabTestNumber = c.LaboratoryTest?.LTRNumber ?? ""
            }).ToList() ?? new List<SampleListVM>();
        }

        private async Task<IEnumerable<SampleDto>?> GetSampleQuery(int userId, int? clientId, string role, string category)
        {
            return (category, role) switch
            {
                ("SamplesForTesting", RoleNames.Client) =>
                    await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest == null),
                ("SamplesForTesting", RoleNames.Tester) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest == null),

                ("TestedSamples", RoleNames.Tester) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified),

                ("ReportsForCertification", RoleNames.Certifier) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified && s.LaboratoryTest.CertifiedById == userId),
                ("ReportsForCertification", RoleNames.Client) =>
                    await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified),

                ("CertifiedReports", RoleNames.Certifier) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved && s.LaboratoryTest.CertifiedById == userId),

                ("ReportsForApproval", RoleNames.Approver) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved && s.LaboratoryTest.ApprovedById == userId),
                ("ReportsForApproval", RoleNames.Client) =>
                    await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved),

                ("ApprovedReports", RoleNames.Approver) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsApproved && s.LaboratoryTest.ApprovedById == userId),
                ("ApprovedReports", RoleNames.Client) =>
                    await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest != null && s.LaboratoryTest.IsApproved),
                ("ApprovedReports", RoleNames.Admin) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsApproved),

                ("ArchivedReports", RoleNames.Admin) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null, true),

                _ => Enumerable.Empty<SampleDto>()
            };
        }
    }
}
