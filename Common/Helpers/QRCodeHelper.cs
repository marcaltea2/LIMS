using Common.Helpers.Models;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout;
using QRCoder;
using iText.IO.Image;

namespace Common.Helpers
{
    public static class QRCodeHelper
    {
        public static string GenerateQRCodeBase64(string text)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrData);

            // Get QR code bytes directly
            var qrBytes = qrCode.GetGraphic(20);

            // Convert to Base64 for storage or display
            return Convert.ToBase64String(qrBytes);
        }

        public static byte[] Generate(ChainOfCustodyPdfModel dto)
        {
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            // Title
            document.Add(new Paragraph("Chain of Custody Details")
                .SetBold()
                .SetFontSize(16));

            document.Add(new Paragraph($"COC ID: {dto.COCId}"));
            document.Add(new Paragraph($"Client: {dto.ClientName ?? "N/A"}"));
            document.Add(new Paragraph($"OR Number: {dto.ORNumber ?? "N/A"}"));
            document.Add(new Paragraph($"Comments: {dto.Comments ?? ""}"));
            document.Add(new Paragraph("\n"));

            // Samples Table
            var table = new Table(new float[] { 3, 3, 3, 3, 2, 3, 3 }).UseAllAvailableWidth();
            table.AddHeaderCell("QR Code");
            table.AddHeaderCell("Product");
            table.AddHeaderCell("Sample Source");
            table.AddHeaderCell("Sampled Date");
            table.AddHeaderCell("Qty");
            table.AddHeaderCell("Test Required");
            table.AddHeaderCell("Notes");

            foreach (var sample in dto.Samples)
            {
                // QR Code from Base64
                byte[] qrBytes = Convert.FromBase64String(
                    sample.QRCode.Replace("data:image/png;base64,", "")
                );

                var qrImage = new Image(ImageDataFactory.Create(qrBytes))
                    .SetWidth(50)
                    .SetHeight(50);

                table.AddCell(qrImage);
                table.AddCell(sample.ProductName ?? "");
                table.AddCell(sample.SampleSource ?? "");
                table.AddCell(sample.SampledDate.ToString("yyyy-MM-dd"));
                table.AddCell(sample.Quantity.ToString());
                table.AddCell(sample.TestRequired ?? "");
                table.AddCell(sample.Notes ?? "");
            }

            document.Add(table);
            document.Close();

            return ms.ToArray();
        }
    }
}
