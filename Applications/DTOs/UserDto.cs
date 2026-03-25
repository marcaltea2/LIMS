using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LIMS.Extensions;

namespace Applications.DTOs
{
    public class UserDto : IValidatableObject
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; }

        [StringLength(255, ErrorMessage = "Password cannot exceed 255 characters.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(100, ErrorMessage = "First name cannot exceed 100 characters.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Middle initial is required.")]
        [StringLength(1, ErrorMessage = "Middle initial cannot exceed 100 characters.")]
        [Display(Name = "Middle Initial")]
        public string MiddleInitial { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(100, ErrorMessage = "Last name cannot exceed 100 characters.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }

        [StringLength(50, ErrorMessage = "PRC License cannot exceed 50 characters.")]
        [Display(Name = "PRC License No.")]
        public string? PRCLicenseNo { get; set; }

        [Display(Name = "Client")]
        public int? ClientId { get; set; }

        [Required(ErrorMessage = "Role is required.")]
        [Display(Name = "Role")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Lab Location is required.")]
        [Display(Name = "Lab Location")]
        public int LabLocationId { get; set; }

        public bool IsInternal { get; set; }
        public bool IsActive { get; set; } = true;

        public byte[]? PRCSealImage { get; set; }
        public byte[]? ESignature { get; set; }

        public ClientDto? Client { get; set; }
        public RoleDto? Role { get; set; }
        public LabLocationDto? LabLocation { get; set; }

        public string? PRCSealDataUrl =>
        PRCSealImage != null && PRCSealImage.Length > 0
            ? $"data:image/png;base64,{Convert.ToBase64String(PRCSealImage)}"
            : null;

        public string? ESignatureDataUrl =>
            ESignature != null && ESignature.Length > 0
                ? $"data:image/png;base64,{Convert.ToBase64String(ESignature)}"
                : null;

        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                var firstInitial = !string.IsNullOrWhiteSpace(FirstName) ? FirstName[0].ToString().ToUpper() : "";
                var middleInitial = !string.IsNullOrWhiteSpace(MiddleInitial) ? MiddleInitial.ToUpper() : "";
                var lastName = LastName ?? "";

                // Handle cases where some parts might be missing
                if (string.IsNullOrWhiteSpace(firstInitial) && string.IsNullOrWhiteSpace(middleInitial))
                    return lastName;
                if (string.IsNullOrWhiteSpace(middleInitial))
                    return $"{firstInitial}. {lastName}";
                if (string.IsNullOrWhiteSpace(firstInitial))
                    return $"{middleInitial}. {lastName}";

                return $"{firstInitial}. {middleInitial}. {lastName}";
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!IsInternal && string.IsNullOrWhiteSpace(Password))
            {
                yield return new ValidationResult(
                    "Password is required for external accounts.",
                    new[] { nameof(Password) });
            }
        }

        public string Initials => AvatarProfile.BuildInitials(FirstName, LastName);
        public string AvatarColor => AvatarProfile.GetAvatarColor(FullName);
    }
}
