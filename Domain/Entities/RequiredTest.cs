using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RequiredTest
    {
        [Key]
        public int TestId { get; set; }
        public string TestName { get; set; }
    }
}
