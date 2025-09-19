using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Constants;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Constants;
using LIMS.Models;
using LIMS.TestReportTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize]
    public class LaboratoryTestController : BaseController
    {
        private readonly ILaboratoryTestService _laboratoryTestService;
        private readonly ISampleService _sampleService;

        public LaboratoryTestController(ILaboratoryTestService laboratoryTestService, ISampleService sampleService)
        {
            _laboratoryTestService = laboratoryTestService;
            _sampleService = sampleService;
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Add)]
        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        public async Task<IActionResult> Upsert(Guid sampleId, int? labTestId = null)
        {
            if (labTestId.HasValue && labTestId.Value != 0)
            {
                var labTest = await _laboratoryTestService.Get(lt => lt.LabTestId == labTestId);
                return View(labTest);
            }

            // Creating new lab test
            var sample = await _sampleService.Get(s => s.SampleId == sampleId);
            if (sample == null)
                return NotFound("Sample not found.");

            var testResults = GetTemplateByProductType(sample.Product?.ProductTypeId);

            var labTestDto = new LaboratoryTestDto
            {
                SampleId = sampleId,
                Sample = sample,
                TestResults = testResults
            };

            return View(labTestDto);
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Add)]
        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(LaboratoryTestDto labTestDto)
        {
            if (!ModelState.IsValid)
                return ValidationErrorResponse();

            var dto = labTestDto;

            bool isEdit = dto.LabTestId > 0;

            dto = isEdit
                ? await _laboratoryTestService.Update(dto)
                : await _laboratoryTestService.Save(dto);

            return Json(new
            {
                success = true,
                message = isEdit ? "Laboratory Test updated successfully." : "Laboratory Test added successfully.",
            });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        public async Task<IActionResult> Details(int labTestId, bool archived = false)
        {
            ViewBag.ReturnUrl = Request.Headers["Referer"].ToString();

            var role = User.GetUserRole();
            var labTest = await _laboratoryTestService.Get(lt => lt.LabTestId == labTestId, archived);

            if (labTest == null)
                return NotFound();

            var vm = new LaboratoryTestDetailsVM
            {
                LaboratoryTest = labTest,
                UserRole = role
            };

            return View(vm);
        }

        [Authorize(Policy = Permissions.LaboratoryTest.View)]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public async Task<IActionResult> Archive(int labTestId)
        {
            var result = await _laboratoryTestService.ArchiveLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test archived successfully." });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = RoleNames.Certifier)]
        [HttpPost]
        public async Task<IActionResult> Certify(int labTestId)
        {
            var result = await _laboratoryTestService.CertifyLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test certified successfully." });
        }

        [Authorize(Policy = Permissions.LaboratoryTest.Edit)]
        [Authorize(Roles = RoleNames.Approver)]
        [HttpPost]
        public async Task<IActionResult> Approve(int labTestId)
        {
            var result = await _laboratoryTestService.ApproveLabTest(labTestId);
            return Json(new { success = result, message = "Laboratory Test approved successfully." });
        }

        private static List<TestResultDto> GetTemplateByProductType(int? productTypeId)
        {
            return (productTypeId switch
            {
                1 => TestProperties.OilTemplate(),
                2 => TestProperties.GasTemplate(),
                3 => TestProperties.LubricantsTemplate(),
                4 => TestProperties.AshpaltTemplate(),
                5 => TestProperties.SpecialtyProductsTemplate(),
                _ => new List<TestResultDto>()
            })
            .OrderBy(p => p.RowNumber)
            .ToList();
        }
    }
}
