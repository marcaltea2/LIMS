using Applications.DTOs;
using Common.Constants;

namespace LIMS.Models
{
    public class LaboratoryTestDetailsVM
    {
        public LaboratoryTestDto LaboratoryTest { get; set; }
        public string? UserRole { get; set; }
        public bool isRequester { get; set; }
        public List<UserDto> OICApprovers { get; set; }
    }
}
