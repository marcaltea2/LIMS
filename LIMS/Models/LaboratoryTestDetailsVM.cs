using Applications.DTOs;
using Common.Constants;

namespace LIMS.Models
{
    public class LaboratoryTestDetailsVM
    {
        public LaboratoryTestDto LaboratoryTest { get; set; }
        public UserRoleEnum? UserRole { get; set; }
    }
}
