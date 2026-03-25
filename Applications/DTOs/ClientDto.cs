using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class ClientDto : BaseEntityDto
    {
        [Key]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Client Name is required.")]
        [StringLength(100, ErrorMessage = "Client Name cannot exceed 100 characters.")]
        [Display(Name = "Client Name")]
        public string ClientName { get; set; }

        [Required(ErrorMessage = "Client Code is required.")]
        [StringLength(100, ErrorMessage = "Client Code cannot exceed 100 characters.")]
        [Display(Name = "Client Code")]
        public string ClientCode { get; set; }

        [StringLength(250, ErrorMessage = "Client Address cannot exceed 250 characters.")]
        [Display(Name = "Client Address")]
        public string? ClientAddress { get; set; }

        [Required(ErrorMessage = "Contact Person is required.")]
        [StringLength(100, ErrorMessage = "Contact Person name cannot exceed 100 characters.")]
        [Display(Name = "Contact Person")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Client Type is required.")]
        [StringLength(50, ErrorMessage = "Client Type cannot exceed 50 characters.")]
        [Display(Name = "Client Type")]
        public string ClientType { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        [Display(Name = "Phone Number")]
        public string? PhoneNo { get; set; }

        [Phone(ErrorMessage = "Invalid fax number format.")]
        [StringLength(20, ErrorMessage = "Fax number cannot exceed 20 characters.")]
        [Display(Name = "Fax Number")]
        public string? FaxNo { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
