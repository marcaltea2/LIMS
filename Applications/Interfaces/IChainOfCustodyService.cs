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
    public interface IChainOfCustodyService
    {
        Task<ChainOfCustodyDto> Save(ChainOfCustodyDto dto);

        Task<ChainOfCustodyDto> Update(ChainOfCustodyDto dto);

        Task<bool> Delete(int id);

        Task<ChainOfCustodyDto?> Get(int cocId);

        Task<IEnumerable<ChainOfCustodyDto>?> GetAll(int clientId);

        Task SendEmailCOCCreated(ChainOfCustodyDto coc);
        Task SendEmailCOCUpdated(ChainOfCustodyDto coc);
    }
}
