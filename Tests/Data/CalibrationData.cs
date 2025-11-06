using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class CalibrationData
    {
        public static List<Calibration> GetCalibrations() => new()
        {
            new Calibration { 
                CalibrationId = 1, 
                EquipmentId = 1, 
                CalibrationDate = DateTime.Now.AddMonths(-2), 
                NextCalibrationDate = DateTime.Now.AddMonths(4), 
                CalibratedBy = "Engr. Santos", 
                IsActive = true },
            new Calibration { 
                CalibrationId = 2, 
                EquipmentId = 2, 
                CalibrationDate = DateTime.Now.AddMonths(-6), 
                NextCalibrationDate = DateTime.Now.AddMonths(6), 
                CalibratedBy = "Engr. Cruz", 
                IsActive = true },
            new Calibration { 
                CalibrationId = 3, 
                EquipmentId = 3, 
                CalibrationDate = DateTime.Now.AddMonths(-12), 
                NextCalibrationDate = DateTime.Now.AddMonths(1), 
                CalibratedBy = "Engr. Lee", 
                IsActive = false 
            }
        };
    }
}
