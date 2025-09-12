using Applications.DTOs;
using Applications.Interfaces;
using Common.Constants;
using Common.Helpers;
using iText.Layout.Element;
using LIMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace LIMS.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ISampleService _sampleService;

        public DashboardController(ISampleService sampleService)
        {
            _sampleService = sampleService;
        }

        public async Task<IActionResult> Index()
        {
            var clientId = User.GetClientId();
            var role = User.GetUserRole();
            
            var sampleListVM = await GetSamples(clientId, role.Value);
            var dashboardCounts = await GetCounts(clientId, role.Value);

            ViewBag.TableTitle = GetTableTitleByRole(role.Value);
            ViewBag.UserRole = role;

            var model = new DashboardViewModel
            {
                SamplesForTesting = dashboardCounts.SamplesForTesting,
                ReportsForCertification = dashboardCounts.ReportsForCertification,
                ReportsForApproval = dashboardCounts.ReportsForApproval,
                InventoryItems = 154,
                Equipments = 36,
                SampleList = sampleListVM
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private async Task<List<SampleListVM>?> GetSamples(int? clientId, UserRoleEnum role)
        {
            IEnumerable<SampleDto>? samples = new List<SampleDto>();

            samples = role switch
            {
                UserRoleEnum.Admin => await _sampleService.GetAll(s =>
                    s.LaboratoryTest != null && s.LaboratoryTest.IsApproved && !s.LaboratoryTest.IsArchived),

                UserRoleEnum.Client => await _sampleService.GetAll(s =>
                    s.ChainOfCustody.ClientId == clientId &&
                    (s.LaboratoryTest == null || !s.LaboratoryTest.IsArchived)),

                UserRoleEnum.Tester => await _sampleService.GetAll(s =>
                    s.LaboratoryTest == null || !s.LaboratoryTest.IsCertified),

                UserRoleEnum.Certifier => await _sampleService.GetAll(s =>
                    s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified),

                UserRoleEnum.Approver => await _sampleService.GetAll(s =>
                    s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved),

                _ => samples
            };

            var result = samples?.Select(c => new SampleListVM
            {
                SampleId = c.SampleId,
                LabTestId = c.LaboratoryTest?.LabTestId ?? 0,
                ClientName = c.ChainOfCustody?.Client?.ClientName ?? "",
                ProductName = c.Product.ProductName,
                SampleSource = c.SampleSource ?? "",
                SampledDate = c.SampledDate,
                Quantity = c.Quantity,
                RequestedBy = c.ChainOfCustody.CreatedByUser?.Username ?? "",
                StatusId = c.StatusId,
                Status = c.SampleStatus.StatusName,
                LabTestNumber = c.LaboratoryTest?.LTRNumber ?? ""
            }).ToList();
            
            return result ?? new List<SampleListVM>();
        }

        private async Task<DashboardCounts> GetCounts(int? clientId, UserRoleEnum role)
        {
            var counts = new DashboardCounts();
            switch (role)
            {
                case UserRoleEnum.Client:
                    counts.SamplesForTesting = (await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && (s.LaboratoryTest == null)))?.Count() ?? 0;
                    counts.ReportsForCertification = (await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && (s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified)))?.Count() ?? 0;
                    counts.ReportsForApproval = (await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && (s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved)))?.Count() ?? 0;
                    break;
                case UserRoleEnum.Tester:
                    counts.SamplesForTesting = (await _sampleService.GetAll(s => s.LaboratoryTest == null))?.Count() ?? 0;
                    break;
                case UserRoleEnum.Certifier:
                    counts.ReportsForCertification = (await _sampleService.GetAll(s => s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified))?.Count() ?? 0;
                    break;
                case UserRoleEnum.Approver:
                    counts.ReportsForApproval = (await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved))?.Count() ?? 0;
                    break;
                default:
                    break;
            }
            return counts;
        }

        private string GetTableTitleByRole(UserRoleEnum role)
        {
            return role switch
            {
                UserRoleEnum.Admin => "Approved Laboratory Reports",
                UserRoleEnum.Client => "Sample Requests",
                UserRoleEnum.Tester => "Samples Pending for Testing",
                UserRoleEnum.Certifier => "Reports Pending for Certification",
                UserRoleEnum.Approver => "Reports Pending for Approval",
                _ => "Sample List"
            };
        }
    }
}
