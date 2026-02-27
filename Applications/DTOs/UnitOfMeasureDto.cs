using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class UnitOfMeasureDto
    {
        public int UnitOfMeasureId { get; set; }
        public string UnitOfMeasureName { get; set; }
        public string? UnitOfMeasureCode { get; set; }
        public string UnitOfMeasureType { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
