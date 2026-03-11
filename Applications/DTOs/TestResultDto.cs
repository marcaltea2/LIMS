using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class TestResultDto
    {
        public int ResultId { get; set; }
        public int LabTestId { get; set; }
        public int RowNumber { get; set; }
        public int TestPropertyId { get; set; }
        public string? RawData { get; set; }
        public string? TestSpecification { get; set; }
        public string? Result { get; set; }

        [ValidateNever]
        public virtual TestPropertyDto? TestProperty { get; set; }
    }
}
