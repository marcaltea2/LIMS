using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Log
    {
        [Key]
        public Guid LogId { get; set; }
        public int? UserId { get; set; }
        public string? Action { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
        public string? IPAddress { get; set; }
        public bool IsError { get; set; } = false;
        public string? ErrorMessage { get; set; }
        public string? StackTrace { get; set; }
        public string? Remarks { get; set; }

        public virtual User? User { get; set; }
    }
}
