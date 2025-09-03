using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class LogDto
    {
        public Guid LogId { get; set; }
        public int? UserId { get; set; }
        public string? Action { get; set; }
        public string? IPAddress { get; set; }
        public bool IsError { get; set; }
        public string? ErrorMessage { get; set; }
        public string? StackTrace { get; set; }
        public string? Remarks { get; set; }
    }
}
