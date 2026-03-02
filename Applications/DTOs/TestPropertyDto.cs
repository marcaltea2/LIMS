using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class TestPropertyDto
    {
        public int TestPropertyId { get; set; }
        public string PropertyName { get; set; }
        public int TestPropertyCategoryId { get; set; }
        public int TestPropertyMethodId { get; set; }
        public bool IsActive { get; set; } = true;

        public TestPropertyCategoryDto TestPropertytCategory { get; set; }
        public TestPropertyMethodDto TestPropertyMethod { get; set; }
    }
}
