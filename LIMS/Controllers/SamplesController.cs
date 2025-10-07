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
            return LoadSampleView(category, title, "Index");
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> GetSamples(string category, string? role)
        {
            return await LoadSamples(category, role);
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public IActionResult ForTesting(string category, string title)
        {
            return LoadSampleView(category, title, "ForTesting");
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> GetForTesting(string category, string? role)
        {
            return await LoadSamples(category, role);
        }

        [Authorize(Policy = Permissions.Sample.View)]
        public async Task<IActionResult> Get(Guid id)
        {
            var sample = await _sampleService.Get(id);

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

        private IActionResult LoadSampleView(string category, string title, string viewName)
        {
            var role = User.GetUserRole();

            ViewData["Title"] = title;
            ViewBag.Category = category;
            ViewBag.UserRole = role;

            return View(viewName);
        }

        private async Task<IActionResult> LoadSamples(string category, string? role)
        {
            var userId = int.TryParse(User.GetUserId(), out var id) ? id : 0;
            var clientId = User.GetClientId();

            var samples = await _sampleService.GetSamples(category, role!, clientId, userId);

            return Json(samples.OrderByDescending(c => c.SampledDate));
        }
    }
}
