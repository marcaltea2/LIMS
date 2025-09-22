using Applications.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface ICalibrationService
    {
        Task<CalibrationDto> Save(CalibrationDto dto);
        Task<CalibrationDto> Update(CalibrationDto dto);
        Task<bool> Delete(int id);
        Task<CalibrationDto?> Get(Expression<Func<Calibration, bool>> filter, string? includeProperties = null);
        Task<IEnumerable<CalibrationDto>?> GetAll(Expression<Func<Calibration, bool>>? filter = null, string? includeProperties = null);
    }
}
