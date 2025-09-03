using Applications.DTOs;
using Applications.DummyDatas;
using Applications.Factories;
using Applications.Interfaces;
using Common.Helpers;
using LIMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace LIMS.Controllers
{
    public class COCController : Controller
    {
        private readonly IChainOfCustodyService _chainOfCustodyService;
        private readonly IClientService _clientService;
        private readonly IProductService _productService;
        private ChainOfCustodyVM _model = new ChainOfCustodyVM();

        public COCController(IChainOfCustodyService chainOfCustodyService, IClientService clientService, IProductService productService)
        {
            _chainOfCustodyService = chainOfCustodyService;
            _clientService = clientService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCOCs()
        {
            var clientId = User.GetClientId();
            var chainOfCustodies = await _chainOfCustodyService.GetAll(c => c.ClientId == clientId && 
                                                                       c.Samples.Any() && 
                                                                       c.Samples.Any(s => s.LaboratoryTest == null));

            var result = chainOfCustodies.Select(c => new ChainOfCustodyListDto
            {
                COCId = c.COCId,
                CreatedDate = c.CreatedDate,
                ClientName = c.Client?.ClientName ?? "",
                CreatedByName = c.CreatedByUser.Username ?? ""
            }).ToList();

            return Json(result);
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            var products = await _productService.GetAll();

            if(products != null)
            {
                _model.ProductList = products.OrderBy(p => p.ProductName).Select(p => new SelectListItem
                {
                    Value = p.ProductId.ToString(),
                    Text = p.ProductName
                });
            }

            if (id == null || id == 0)
            {
                var clientId = User.GetClientId();
                if (!clientId.HasValue)
                    return BadRequest("Client ID is missing.");

                var client = await _clientService.Get(c => c.ClientId == clientId.Value);
                if (client == null)
                    return BadRequest("Client not found.");

                _model.ChainOfCustody = new ChainOfCustodyDto
                {
                    ClientId = clientId.Value,
                    Client = client,
                    Samples = new List<SampleDto>() { 
                        new SampleDto() { 
                            Quantity = 1,
                            SampledDate = DateTime.Now
                        } 
                    }
                };

                return View(_model);
            }

            _model.ChainOfCustody = await _chainOfCustodyService.Get(c => c.COCId == id);
            if (_model.ChainOfCustody == null)
                return NotFound();

            return View(_model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var coc = DummyChainOfCustody.ChainOfCustodies.FirstOrDefault(c => c.COCId == id);
            if (coc == null)
            {
                return NotFound(new { message = "Chain Of Custody not found." });
            }
            return Json(coc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ChainOfCustodyVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
               
                return Json(new
                {
                    success = false,
                    message = "Validation failed. Please correct the errors and try again.",
                    errors
                });
            }

            var dto = vm.ChainOfCustody;

            bool isEdit = dto.COCId > 0;

            dto = isEdit
                ? await _chainOfCustodyService.Update(dto)
                : await _chainOfCustodyService.Save(dto);

            //var pdfUrl = await GenerateAndSavePdfAsync(dto);

            return Json(new
            {
                success = true,
                message = isEdit ? "COC updated successfully." : "COCadded successfully.",
                isEdit,
                //pdfUrl
            });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            try
            {
                var coc = DummyChainOfCustody.ChainOfCustodies.FirstOrDefault(c => c.COCId == id);
                if (coc == null)
                {
                    return Json(new { success = false, message = "Chain Of Custody not found." });
                }

                DummyChainOfCustody.ChainOfCustodies.Remove(coc);

                return Json(new { success = true, message = "Chain Of Custody deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        private async Task<string> GenerateAndSavePdfAsync(ChainOfCustodyDto dto)
        {
            var pdfModel = ChainOfCustodyPdfFactory.Create(dto);
            var pdfBytes = QRCodeHelper.Generate(pdfModel);

            // File naming
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"COC_{timestamp}.pdf";
            var pdfDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "pdfs");

            // Ensure directory exists
            Directory.CreateDirectory(pdfDir);

            // Save file
            var filePath = Path.Combine(pdfDir, fileName);
            await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);

            // Return relative URL
            return $"/pdfs/{fileName}";
        }
    }
}
