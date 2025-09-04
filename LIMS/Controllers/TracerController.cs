using Applications.DTOs;
using Applications.Interfaces;
using Applications.Services;
using Common.Helpers;
using LIMS.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    public class TracerController : Controller
    {
        private readonly ISampleService _sampleService;

        public TracerController(ISampleService sampleService)
        {
            _sampleService = sampleService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetSamples()
        {
            var clientId = User.GetClientId();
            var samples = await _sampleService.GetAll(s => s.ChainOfCustody.ClientId == clientId);

            var result = samples?.Select(c => new SampleListVM
            {
                ProductName = c.Product.ProductName,
                SampleSource = c.SampleSource ?? "",
                SampledDate = c.SampledDate,
                Quantity = c.Quantity,
                RequestedBy = c.ChainOfCustody.CreatedByUser?.Username ?? "",
                Status = c.SampleStatus.StatusName
            }).ToList();

            return Json(result);
        }
    }
}
