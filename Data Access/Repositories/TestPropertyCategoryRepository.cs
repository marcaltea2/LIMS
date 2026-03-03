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
    public class TestPropertyCategoryRepository : Repository<TestPropertyCategory>, ITestPropertyCategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public TestPropertyCategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void SoftRemove(TestPropertyCategory entity)
        {
            entity.IsActive = false;
            _db.TestPropertytCategories.Update(entity);
        }
    }
}
