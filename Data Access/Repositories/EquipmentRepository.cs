using Common.Helpers.Models;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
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

        public async Task<IEnumerable<EquipmentCalibration>> GetEquipmentsLatestCalibration()
        {
            return await _db.Equipments.Where(e => e.IsActive)
                            .Select(e => new EquipmentCalibration
                            {
                                EquipmentId = e.EquipmentId,
                                Name = e.Name,
                                Model = e.Model,
                                StatusName = e.EquipmentStatus.StatusName,
                                LatestCalibrationDate = _db.Calibrations
                                    .Where(c => c.EquipmentId == e.EquipmentId && c.IsActive)
                                    .OrderByDescending(c => c.CalibrationDate)
                                    .Select(c => (DateTime?)c.CalibrationDate)
                                    .FirstOrDefault(),
                                NextCalibrationDate = _db.Calibrations
                                    .Where(c => c.EquipmentId == e.EquipmentId && c.IsActive)
                                    .OrderByDescending(c => c.CalibrationDate)
                                    .Select(c => (DateTime?)c.NextCalibrationDate)
                                    .FirstOrDefault()
                            })
                            .ToListAsync();
        }
        
        public void SoftRemove(Equipment entity)
        {
            entity.IsActive = false;
            _db.Equipments.Update(entity);
        }
    }
}
