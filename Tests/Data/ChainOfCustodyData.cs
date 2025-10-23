using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class ChainOfCustodyData
    {
        public static List<ChainOfCustody> GetCOCs() => new()
    {
        new ChainOfCustody { COCId = 1, ClientId = 1, ORNumber = "OR001", Comments = "Routine Test", IsActive = true },
        new ChainOfCustody { COCId = 2, ClientId = 2, ORNumber = "OR002", Comments = "Urgent Sample", IsActive = true },
        new ChainOfCustody { COCId = 3, ClientId = 3, ORNumber = "OR003", Comments = "Recheck", IsActive = false }
    };
    }
}
