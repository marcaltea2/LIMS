using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Constants;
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

        [Authorize(Policy = Permissions.Sample.View)]
        public IActionResult Index(string category, string title)
        {
            var role = User.GetUserRole();

            ViewData["Title"] = title;
            ViewBag.Category = category;
            ViewBag.UserRole = role;

            return View();
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> GetSamples(string category, string? role)
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var clientId = User.GetClientId();

            var samples = await GetSamples(userId, clientId, role!, category);

            return Json(samples.OrderByDescending(c => c.SampledDate));
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> ForTesting(string category, string title)
        {
            var role = User.GetUserRole();

            ViewData["Title"] = title;
            ViewBag.Category = category;
            ViewBag.UserRole = role;

            return View();
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> GetForTesting(string category, string? role)
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var clientId = User.GetClientId();

            var samples = await GetSamples(userId, clientId, role!, category);

            return Json(samples.OrderByDescending(c => c.SampledDate));
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> Get(Guid id)
        {
            var sample = await _sampleService.Get(s => s.SampleId == id);

            if (sample == null) return NotFound();

            return Json(sample);
        } 

        [Authorize(Policy = Permissions.Sample.Edit)]
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(SampleDto sample)
        {
            try
            {
                var updatedSample = await _sampleService.UpdateStatus(sample);

                return Json(new
                {
                    success = true,
                    message = "Sample submitted has been updated.",
                    data = updatedSample
                });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "An unexpected error occurred while updating the sample."
                });
            }
        }

        private async Task<IActionResult> RenderSamplesView(string category, string title, string viewName)
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var clientId = User.GetClientId();
            var role = User.GetUserRole();

            ViewData["Title"] = title;
            ViewBag.UserRole = role;

            var samples = await GetSamples(userId, clientId, role!, category);

            return View(viewName, samples);
        }

        private async Task<List<SampleListVM>> GetSamples(int userId, int? clientId, string role, string category)
        {
            var samples = await GetSampleQuery(userId, clientId, role, category);

            return samples?.Select(c => new SampleListVM
            {
                SampleId = c.SampleId,
                LabTestId = c.LaboratoryTest?.LabTestId ?? 0,
                COCId = c.COCId,
                ClientName = c.ChainOfCustody?.Client?.ClientName ?? "",
                ProductName = c.Product.ProductName,
                SampleSource = c.SampleSource ?? "",
                SampledDate = c.SampledDate,
                Quantity = c.Quantity,
                RequestedBy = c.ChainOfCustody?.CreatedByUser?.Username ?? "",
                TestedBy = c.LaboratoryTest?.TestedBy?.Username ?? "",
                StatusId = c.StatusId,
                Status = c.SampleStatus.StatusName,
                LabTestNumber = c.LaboratoryTest?.LTRNumber ?? "",
                RequestStatus = c.IsReceived ? "Recevied" : c.IsReturned ? "Returned" : string.Empty,
                Remarks = c.Remarks ?? string.Empty
            }).ToList() ?? new List<SampleListVM>();
        }

        private async Task<IEnumerable<SampleDto>?> GetSampleQuery(int userId, int? clientId, string role, string category)
        {
            return (category, role) switch
            {
                ("RequestForTesting", RoleNames.Client) =>
                    await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest == null && !s.IsReceived),
                ("RequestForTesting", RoleNames.Tester) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest == null && !s.IsReceived),

                ("SamplesForTesting", RoleNames.Client) =>
                    await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest == null && s.IsReceived),
                ("SamplesForTesting", RoleNames.Tester) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest == null && s.IsReceived),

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
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsApproved),
                ("ApprovedReports", RoleNames.Client) =>
                    await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest != null && s.LaboratoryTest.IsApproved),
                ("ApprovedReports", RoleNames.Admin) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsApproved),
                ("ApprovedReports", RoleNames.Tester) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsApproved),
                ("ApprovedReports", RoleNames.Certifier) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsApproved),

                ("ArchivedReports", RoleNames.Admin) =>
                    await _sampleService.GetAll(s => s.LaboratoryTest != null, true),

                _ => Enumerable.Empty<SampleDto>()
            };
        }
    }
}
