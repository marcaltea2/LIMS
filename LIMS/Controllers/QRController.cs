using Applications.Interfaces;
using Microsoft.AspNetCore.Mvc;
using QRCoder;

namespace LIMS.Controllers
{
    public class QRController : Controller
    {
        private readonly IChainOfCustodyService _chainOfCustodyService;

        public QRController(IChainOfCustodyService chainOfCustodyService)
        {
            _chainOfCustodyService = chainOfCustodyService;
        }

        public async Task<IActionResult> QRCode(int id)
        {
            //var chainOfCustody = await _chainOfCustodyService.Get(c => c.COCId == id)!;

            //if (chainOfCustody == null) return NotFound();

            //var qrSvg = GenerateQRCodeSvg(chainOfCustody.QRCode);
            //ViewBag.QRSvg = qrSvg;


            return View();
        }

        private string GenerateQRCodeSvg(string text)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new SvgQRCode(qrCodeData);
            return qrCode.GetGraphic(5); // Returns SVG string
        }
    }
}
