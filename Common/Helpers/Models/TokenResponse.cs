using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class TokenResponse
    {
        public string? token { get; set; }
        public DateTime expiration { get; set; }
    }
}
