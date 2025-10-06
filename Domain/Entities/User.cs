using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? PRCLicenseNo { get; set; }
        public int? ClientId { get; set; }
        public int RoleId { get; set; }
        public int? LabLocationId { get; set; }
        public bool IsInternal { get; set; }
        public bool IsActive { get; set; } = true;

        public byte[]? PRCSealImage { get; set; }
        public byte[]? ESignature { get; set; }

        public virtual Role Role { get; set; }
        public virtual Client Client { get; set; }
        public virtual LabLocation LabLocation { get; set; }
    }
}
