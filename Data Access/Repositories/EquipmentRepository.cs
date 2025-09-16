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
    public class EquipmentRepository : Repository<Equipment>, IEquipmentRepository
    {
        private readonly ApplicationDbContext _db;
        public EquipmentRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void SoftRemove(Equipment entity)
        {
            entity.IsActive = false;
            _db.Equipments.Update(entity);
        }
    }
}
