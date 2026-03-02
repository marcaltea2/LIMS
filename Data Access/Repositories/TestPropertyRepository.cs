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
    public class TestPropertyRepository : Repository<TestProperty>, ITestPropertyRepository
    {
        private readonly ApplicationDbContext _db;

        public TestPropertyRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void SoftRemove(TestProperty entity)
        {
            entity.IsActive = false;
            _db.TestProperties.Update(entity);
        }
    }
}
