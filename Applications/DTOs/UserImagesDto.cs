using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class UserImagesDto
    {
        public int Id { get; set; }
        public byte[]? PRCSealImage { get; set; }
        public byte[]? ESignature { get; set; }

        public string? PRCSealDataUrl =>
            PRCSealImage != null && PRCSealImage.Length > 0
                ? $"data:image/png;base64,{Convert.ToBase64String(PRCSealImage)}"
                : null;

        public string? ESignatureDataUrl =>
            ESignature != null && ESignature.Length > 0
                ? $"data:image/png;base64,{Convert.ToBase64String(ESignature)}"
                : null;
    }
}
