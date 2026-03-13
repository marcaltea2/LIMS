using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class SampleHistoryDto
    {
        public Guid SampleHistoryId { get; set; }
        public Guid SampleId { get; set; }
        public string Action { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; } // This stores currrent role during action
        public string Remarks { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

        public virtual UserDto? User { get; set; }
        public virtual RoleDto? Role { get; set; }

    }
}
