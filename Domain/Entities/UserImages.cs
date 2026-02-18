using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class UserImages
    {
        public int Id { get; set; }
        public byte[]? PRCSealImage { get; set; }
        public byte[]? ESignature { get; set; }
    }
}
