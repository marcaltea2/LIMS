using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class SampleStatusesData
    {
        public static List<SampleStatus> GetStatus() => new()
        {
            new SampleStatus
                {
                    StatusId = 1,
                    StatusName = "In-transit"
                },
                new SampleStatus
                {
                    StatusId = 2,
                    StatusName = "On-going Testing"
                },
                new SampleStatus
                {
                    StatusId = 3,
                    StatusName = "For Approval"
                },
                new SampleStatus
                {
                    StatusId = 4,
                    StatusName = "Approved"
                },
                new SampleStatus
                {
                    StatusId = 5,
                    StatusName = "Archived"
                }
        };
    }
}
