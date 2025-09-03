using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IChainOfCustodyRepository : IRepository<ChainOfCustody>
    {
        void SoftRemove(ChainOfCustody entity);
        Task<ChainOfCustody?> UpdateCOC(ChainOfCustody entity);

        Task<ChainOfCustody?> GetChainOfCustody(Expression<Func<ChainOfCustody, bool>> filter);

        Task<IEnumerable<ChainOfCustody>> GetChainOfCustodies(Expression<Func<ChainOfCustody, bool>>? filter = null);
    }
}
