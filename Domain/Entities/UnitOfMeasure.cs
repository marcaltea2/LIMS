using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class UnitOfMeasure
    {
        [Key]
        public int UnitOfMeasureId { get; set; }
        public string UnitOfMeasureName { get; set; }
        public string? UnitOfMeasureCode { get; set; }
        public string UnitOfMeasureType { get; set; }
        public bool IsActive { get; set; }
    }
}
