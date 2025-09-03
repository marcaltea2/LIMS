using Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DummyDatas
{
    public static class DummySampleStatus
    {
        public static List<SampleStatusDto> SampleStatuses = new List<SampleStatusDto>
        {
            new SampleStatusDto
            {
                StatusId = 1,
                StatusName = "In-Transit"
            },
            new SampleStatusDto
            {
                StatusId = 2,
                StatusName = "On-going Testing"
            },
            new SampleStatusDto
            {
                StatusId = 3,
                StatusName = "For Approval"
            },
            new SampleStatusDto
            {
                StatusId = 4,
                StatusName = "Archived"
            }
        };
    }
}
