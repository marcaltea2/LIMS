using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Equipment : BaseEntity
    {
        [Key]
        public int EquipmentId { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
        public int EquipStatusId { get; set; }
        public int? LabLocationId { get; set; }
        public bool IsActive { get; set; }

        public virtual EquipmentStatus EquipmentStatus { get; set; }
        public virtual LabLocation? LabLocation { get; set; }
        public virtual ICollection<Calibration> Calibrations { get; set; } = new List<Calibration>();
    }
}
