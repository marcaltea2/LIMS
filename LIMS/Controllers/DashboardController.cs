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
        private readonly IInventoryItemCategoryService _inventoryItemCategoryService;

        public DashboardController(ISampleService sampleService, 
                                   IInventoryTransactionService inventoryTransactionService, 
                                   ILaboratoryTestService laboratoryTestService, 
                                   IEquipmentService equipmentService,
                                   IInventoryItemCategoryService inventoryItemCategoryService)
        {
            _sampleService = sampleService;
            _inventoryTransactionService = inventoryTransactionService;
            _laboratoryTestService = laboratoryTestService;
            _equipmentService = equipmentService;
            _inventoryItemCategoryService = inventoryItemCategoryService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardData()
        {
            var userId = int.Parse(User.GetUserId() ?? "0");
            var clientId = User.GetClientId();
            var role = User.GetUserRole() ?? string.Empty;
           
            var counts = await GetCounts(userId, clientId, role);

            object categories = Array.Empty<object>();
            if (!role.Equals(RoleNames.Client, StringComparison.OrdinalIgnoreCase))
            {
                categories = await _inventoryItemCategoryService.GetCategorySummaries();
            }

            return Json(new
            {
                Counts = counts,
                Categories = categories
            });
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

        
        private async Task<DashboardCounts> GetCounts(int? userId, int? clientId, string role)
        {
            if (role == RoleNames.Client)
                userId = null;
            else
                clientId = null;

            var counts = await _laboratoryTestService.GetDashboardCount(userId, clientId, role);
            //switch (role)
            //{
            //    case RoleNames.Admin:
            //        counts.ApprovedReports = await _laboratoryTestService.GetApprovedLaboratoryTestsCount();
            //        counts.ArchivedReports = await _laboratoryTestService.GetLaboratoryTestsCount(isArchived: true);
            //        counts.NoOfStocks = await _inventoryTransactionService.GetTotalStockCount();
            //        counts.NoOfCriticalStocks = await _inventoryTransactionService.GetCriticalItemCount();
            //        counts.NoOfEquipments = await _equipmentService.GetEquipmentCount();
            //        break;
            //    case RoleNames.Client:
            //        counts.RequestForTesting = await _sampleService.GetSamplesCount(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest == null && !s.IsReceived);
            //        counts.SamplesForTesting = await _sampleService.GetSamplesCount(s => s.ChainOfCustody.ClientId == clientId && s.LaboratoryTest == null && s.IsReceived);
            //        counts.ReportsForCertification = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.Sample.ChainOfCustody.ClientId == clientId && !l.IsCertified);
            //        counts.ReportsForApproval = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.Sample.ChainOfCustody.ClientId == clientId && l.IsCertified && !l.IsApproved);
            //        counts.ApprovedReports = await _laboratoryTestService.GetApprovedLaboratoryTestsCount(clientId);
            //        break;
            //    case RoleNames.Tester:
            //        counts.RequestForTesting = await _sampleService.GetSamplesCount(s => s.LaboratoryTest == null && !s.IsReceived);
            //        counts.SamplesForTesting = await _sampleService.GetSamplesCount(s => s.LaboratoryTest == null && s.IsReceived);
            //        counts.TestedSamples = await _laboratoryTestService.GetLaboratoryTestsCount(l => !l.IsCertified);
            //        counts.NoOfStocks = await _inventoryTransactionService.GetTotalStockCount();
            //        counts.NoOfCriticalStocks = await _inventoryTransactionService.GetCriticalItemCount();
            //        counts.NoOfEquipments = await _equipmentService.GetEquipmentCount();
            //        counts.ApprovedReports = await _laboratoryTestService.GetApprovedLaboratoryTestsCount();
            //        break;
            //    case RoleNames.Certifier:
            //        counts.ReportsForCertification = await _laboratoryTestService.GetLaboratoryTestsCount(l => !l.IsCertified && l.CertifiedById==userId);
            //        counts.CertifiedReports = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.CertifiedById == userId && l.IsCertified && !l.IsApproved && l.CertifiedById == userId);
            //        counts.NoOfStocks = await _inventoryTransactionService.GetTotalStockCount();
            //        counts.NoOfCriticalStocks = await _inventoryTransactionService.GetCriticalItemCount();
            //        counts.NoOfEquipments = await _equipmentService.GetEquipmentCount();
            //        counts.ApprovedReports = await _laboratoryTestService.GetApprovedLaboratoryTestsCount();
            //        break;
            //    case RoleNames.Approver:
            //        counts.ReportsForApproval = await _laboratoryTestService.GetLaboratoryTestsCount(l => l.IsCertified && !l.IsApproved && l.ApprovedById == userId);
            //        counts.ApprovedReports = await _laboratoryTestService.GetApprovedLaboratoryTestsCount();
            //        counts.NoOfStocks = await _inventoryTransactionService.GetTotalStockCount();
            //        counts.NoOfCriticalStocks = await _inventoryTransactionService.GetCriticalItemCount();
            //        counts.NoOfEquipments = await _equipmentService.GetEquipmentCount();
            //        break;
            //    default:
            //        break;
            //}
            return counts;
        }
    }
}
