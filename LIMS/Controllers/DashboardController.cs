using Applications.DTOs;
using Applications.Interfaces;
using Common.Constants;
using Common.Helpers;
using Common.Helpers.Models;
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
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public DashboardController(ISampleService sampleService, IInventoryTransactionService inventoryTransactionService)
        {
            _sampleService = sampleService;
            _inventoryTransactionService = inventoryTransactionService;
        }

        public async Task<IActionResult> Index()
        {
            var clientId = User.GetClientId();
            var role = User.GetUserRole();
            
            var sampleListVM = await GetSamples(clientId, role);
            var dashboardCounts = await GetCounts(clientId, role);

            ViewBag.TableTitle = GetTableTitleByRole(role);
            ViewBag.UserRole = role;

            var model = new DashboardViewModel
            {
                SamplesForTesting = dashboardCounts.SamplesForTesting,
                ReportsForCertification = dashboardCounts.ReportsForCertification,
                ReportsForApproval = dashboardCounts.ReportsForApproval,
                InventoryItems = dashboardCounts.NoOfStocks,
                CriticalItems = dashboardCounts.NoOfCriticalStocks,
                Equipments = dashboardCounts.NoOfEquipments,
                SampleList = sampleListVM!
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

        private async Task<List<SampleListVM>?> GetSamples(int? clientId, string role)
        {
            IEnumerable<SampleDto>? samples = new List<SampleDto>();

            samples = role switch
            {
                RoleNames.Admin => await _sampleService.GetAll(s =>
                    s.LaboratoryTest != null && s.LaboratoryTest.IsApproved && !s.LaboratoryTest.IsArchived),

                RoleNames.Client => await _sampleService.GetAll(s =>
                    s.ChainOfCustody.ClientId == clientId &&
                    (s.LaboratoryTest == null || !s.LaboratoryTest.IsArchived)),

                RoleNames.Tester => await _sampleService.GetAll(s =>
                    s.LaboratoryTest == null || !s.LaboratoryTest.IsCertified),

                RoleNames.Certifier => await _sampleService.GetAll(s =>
                    s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified),

                RoleNames.Approver => await _sampleService.GetAll(s =>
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
                RequestedBy = c.ChainOfCustody?.CreatedByUser?.Username ?? "",
                StatusId = c.StatusId,
                Status = c.SampleStatus.StatusName,
                LabTestNumber = c.LaboratoryTest?.LTRNumber ?? ""
            }).ToList();
            
            return result ?? new List<SampleListVM>();
        }

        private async Task<DashboardCounts> GetCounts(int? clientId, string role)
        {
            var counts = new DashboardCounts();
            switch (role)
            {
                case RoleNames.Admin:
                    counts.NoOfStocks = await _inventoryTransactionService.GetTotalStockCount();
                    counts.NoOfCriticalStocks = await _inventoryTransactionService.GetCriticalItemCount();
                    counts.NoOfEquipments = 0; // To be implemented
                    break;
                case RoleNames.Client:
                    counts.SamplesForTesting = (await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && (s.LaboratoryTest == null)))?.Count() ?? 0;
                    counts.ReportsForCertification = (await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && (s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified)))?.Count() ?? 0;
                    counts.ReportsForApproval = (await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId && (s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved)))?.Count() ?? 0;
                    break;
                case RoleNames.Tester:
                    counts.SamplesForTesting = (await _sampleService.GetAll(s => s.LaboratoryTest == null))?.Count() ?? 0;
                    break;
                case RoleNames.Certifier:
                    counts.ReportsForCertification = (await _sampleService.GetAll(s => s.LaboratoryTest != null && !s.LaboratoryTest.IsCertified))?.Count() ?? 0;
                    break;
                case RoleNames.Approver:
                    counts.ReportsForApproval = (await _sampleService.GetAll(s => s.LaboratoryTest != null && s.LaboratoryTest.IsCertified && !s.LaboratoryTest.IsApproved))?.Count() ?? 0;
                    break;
                default:
                    break;
            }
            return counts;
        }

        private string GetTableTitleByRole(string role)
        {
            return role switch
            {
                RoleNames.Admin => "Approved Laboratory Reports",
                RoleNames.Client => "Sample Requests",
                RoleNames.Tester => "Samples Pending for Testing",
                RoleNames.Certifier => "Reports Pending for Certification",
                RoleNames.Approver => "Reports Pending for Approval",
                _ => "Sample List"
            };
        }
    }
}
