using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Calibration
    {
        [Key]
        public int CalibrationId { get; set; }
        public int EquipmentId { get; set; }
        public DateTime CalibrationDate { get; set; }
        public DateTime NextCalibrationDate { get; set; }
        public string CalibratedBy { get; set; }
        public string? Remarks { get; set; }
        public int CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsActive { get; set; }

        public virtual Equipment Equipment { get; set; }
        public virtual User CreatedBy { get; set; }
        public virtual User? ModifiedfBy { get; set; }
    }
}
