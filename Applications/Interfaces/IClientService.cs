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
    public interface IClientService
    {
        Task<ClientDto> Save(ClientDto dto);

        Task<ClientDto> Update(ClientDto dto);

        Task<bool> Delete(int id);

        Task<ClientDto?> Get(Expression<Func<Client, bool>> filter, string? includeProperties = null);

        Task<IEnumerable<ClientDto>?> GetAll(Expression<Func<Client, bool>>? filter = null, string? includeProperties = null);
    }
}
