using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IAuthRepository Auth { get; }
        IUserRepository User { get; }
        IClientRepository Client { get; }
        IProductRepository Product { get; }
        IProductTypeRepository ProductType { get; }
        IChainOfCustodyRepository ChainOfCustody { get; }
        ISampleStatusRepository SampleStatus { get; }
        IRoleRepository Role { get; }
        ILabLocationRepository LabLocation { get; }
        ISampleRepository Sample { get; }
        ILaboratoryTestRepository LaboratoryTest { get; }
        IInventoryItemCategoryRepository InventoryItemCategory { get; }
        IInventoryItemRepository InventoryItem { get; }
        IActivityLoggerRepository ActivityLogger { get; }
        IEquipmentStatusRepository EquipmentStatus { get; }
        IEquipmentRepository Equipment { get; }
        IInventoryTransactionRepository InventoryTransaction { get; }
        ICalibrationRepository Calibration { get; }
        ITestPropertyRepository TestProperty { get; }
        IProductTypeTemplateRepository ProductTypeTemplate { get; }
        IRequiredTestRepository RequiredTest { get; }
        ITestPropertyMethodRepository TestPropertyMethod { get; }
        ITestPropertyCategoryRepository TestPropertyCategory { get; }
        IUnitOfMeasureRepository UnitOfMeasure { get; set; }
        ISampleHistoryLoggerRepository SampleHistory { get; set; }

        Task Save();
    }
}
