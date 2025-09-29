using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access.Repositories
{
    public class RequiredTestRepository : Repository<RequiredTest>, IRequiredTestRepository
    {
        private readonly ApplicationDbContext _db;

        public RequiredTestRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
    }
}
