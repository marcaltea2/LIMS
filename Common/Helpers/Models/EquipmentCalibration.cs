using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers.Models
{
    public class EquipmentCalibration
    {
        public int EquipmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public DateTime? LatestCalibrationDate { get; set; }
        public DateTime? NextCalibrationDate { get; set; }
    }
}
