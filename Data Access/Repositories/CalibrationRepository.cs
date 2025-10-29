using Common.Constants;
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
    public class CalibrationRepository : Repository<Calibration>, ICalibrationRepository
    {
        private readonly ApplicationDbContext _db;

        public CalibrationRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<Calibration> UpdateCalibration(Calibration calibration)
        {
            var existing = await _db.Calibrations.FindAsync(calibration.CalibrationId);
           
            if (existing == null)
                throw new InvalidOperationException("Calibration not found.");

            existing.CalibrationDate = calibration.CalibrationDate;
            existing.NextCalibrationDate = calibration.NextCalibrationDate;
            existing.ModifiedById = calibration.ModifiedById;
            existing.ModifiedDate = DateTime.Now;
            existing.Remarks = calibration.Remarks;
            existing.CalibratedBy = calibration.CalibratedBy;

            return existing;
        }

        public void SoftRemove(Calibration entity)
        {
            entity.IsActive = false;
            _db.Calibrations.Update(entity);
        }
    }
}
