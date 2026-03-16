using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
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
        public int? LabTestId { get; set; }
        public string Action { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; } // This stores currrent role during action
        public string? Remarks { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

        [ValidateNever]
        public virtual UserDto? User { get; set; }
        [ValidateNever]
        public virtual RoleDto? Role { get; set; }
        [ValidateNever]
        public virtual SampleDto? Sample { get; set; }
        [ValidateNever]
        public virtual LaboratoryTestDto? LaboratoryTest { get; set; }
    }
}
