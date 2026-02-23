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
    public class LabLocationRepository : Repository<LabLocation>, ILabLocationRepository
    {
        private readonly ApplicationDbContext _db;
        
        public LabLocationRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void SoftRemove(LabLocation entity)
        {
            entity.IsActive = false;
            _db.LabLocations.Update(entity);
        }
    }
}
