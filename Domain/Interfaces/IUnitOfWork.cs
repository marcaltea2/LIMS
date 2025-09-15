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
        ILogRepository Log { get; }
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

        Task Save();
    }
}
