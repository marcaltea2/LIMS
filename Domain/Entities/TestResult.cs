using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TestResult
    {
        [Key]
        public int ResultId { get; set; }
        public int LabTestId { get; set; }
        public int RowNumber { get; set; }
        public int TestPropertyId { get; set; }
        public string? RawData {get; set;}
        public string? TestSpecification { get; set; }
        public string? Result { get; set; }

        public TestProperty TestProperty { get; set; }
    }
}
