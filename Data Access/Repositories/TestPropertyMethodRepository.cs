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
    public class TestPropertyMethodRepository : Repository<TestPropertyMethod>, ITestPropertyMethodRepository
    {
        private readonly ApplicationDbContext _db;

        public TestPropertyMethodRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void SoftRemove(TestPropertyMethod entity)
        {
            entity.IsActive = false;
            _db.TestPropertyMethods.Update(entity);
        }
    }
}
