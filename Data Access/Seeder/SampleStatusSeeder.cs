using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Seeder
{
    public static class SampleStatusSeeder
    {
        public static void SeedSampleStatus(ModelBuilder builder)
        {
            builder.Entity<SampleStatus>().HasData(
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
                },
                new SampleStatus
                {
                    StatusId = 6,
                    StatusName = "Sample Returned"
                },
                new SampleStatus
                {
                    StatusId = 7,
                    StatusName = "Pending Request"
                },
                new SampleStatus
                {
                    StatusId = 8,
                    StatusName = "For Testing"
                },
                new SampleStatus
                {
                    StatusId = 10,
                    StatusName = "For Certification"
                }
            );
        }
    }
}
