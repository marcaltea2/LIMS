using Applications.DTOs;
using Common.Helpers.Models;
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

        Task<ResultResponse> SendEmailCOCCreated(ChainOfCustodyDto coc);
        Task<ResultResponse> SendEmailCOCUpdated(ChainOfCustodyDto coc);
        Task<string> GenerateCOCNumber(string labLocationCode, string clientCode);
    }
}
