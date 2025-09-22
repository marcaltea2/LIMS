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
        private readonly ILaboratoryTestService _laboratoryTestService;
        private readonly IEquipmentService _equipmentService;

        public DashboardController(ISampleService sampleService, 
                                   IInventoryTransactionService inventoryTransactionService, 
                                   ILaboratoryTestService laboratoryTestService, 
                                   IEquipmentService equipmentService)
        {
            _sampleService = sampleService;
            _inventoryTransactionService = inventoryTransactionService;
            _laboratoryTestService = laboratoryTestService;
            _equipmentService = equipmentService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var clientId = User.GetClientId();
            var role = User.GetUserRole();
            
            var dashboardCounts = await GetCounts(userId, clientId, role!);

            var model = new DashboardViewModel
            {
                SamplesForTesting = dashboardCounts.SamplesForTesting,
                ReportsForCertification = dashboardCounts.ReportsForCertification,
                ReportsForApproval = dashboardCounts.ReportsForApproval,
                InventoryItems = dashboardCounts.NoOfStocks,
                CriticalItems = dashboardCounts.NoOfCriticalStocks,
                Equipments = dashboardCounts.NoOfEquipments,
                ArchivedReports = dashboardCounts.ArchivedReports,
                ApprovedReports = dashboardCounts.ApprovedReports,
                CertifiedReports = dashboardCounts.CertifiedReports,
                TestedSamples = dashboardCounts.TestedSamples,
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

        
        private async Task<DashboardCounts> GetCounts(int userId, int? clientId, string role)
        {
            var counts = new DashboardCounts();
            switch (role)
            {
                case RoleNames.Admin:
                    counts.ApprovedReports = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.IsApproved);
                    counts.ArchivedReports = await _laboratoryTestService.GetLaboratoryTestsCount(isArchived: true);
                    counts.NoOfStocks = await _inventoryTransactionService.GetTotalStockCount();
                    counts.NoOfCriticalStocks = await _inventoryTransactionService.GetCriticalItemCount();
                    counts.NoOfEquipments = await _equipmentService.GetEquipmentCount();
                    break;
                case RoleNames.Client:
                    counts.SamplesForTesting = await _sampleService.GetSamplesCount(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest == null);
                    counts.ReportsForCertification = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.Sample.ChainOfCustody.ClientId == clientId && !l.IsCertified);
                    counts.ReportsForApproval = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.Sample.ChainOfCustody.ClientId == clientId && l.IsCertified && !l.IsApproved);
                    counts.ApprovedReports = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.Sample.ChainOfCustody.ClientId == clientId && l.IsApproved);
                    break;
                case RoleNames.Tester:
                    counts.SamplesForTesting = await _sampleService.GetSamplesCount(s => s.LaboratoryTest == null);
                    counts.TestedSamples = await _laboratoryTestService.GetLaboratoryTestsCount(l => !l.IsCertified);
                    break;
                case RoleNames.Certifier:
                    counts.ReportsForCertification = await _laboratoryTestService.GetLaboratoryTestsCount(l => !l.IsCertified);
                    counts.CertifiedReports = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.CertifiedById == userId && l.IsCertified && !l.IsApproved);
                    break;
                case RoleNames.Approver:
                    counts.ReportsForApproval = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.IsCertified && !l.IsApproved);
                    counts.ApprovedReports = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.ApprovedById == userId && l.IsApproved);
                    break;
                default:
                    break;
            }
            return counts;
        }
    }
}
