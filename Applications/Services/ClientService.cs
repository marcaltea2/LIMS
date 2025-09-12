using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class ClientService : IClientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService;

        public ClientService(IUnitOfWork unitOfWork, IMapper mapper, IAuditLogService auditLogService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditLogService = auditLogService;
        }

        public async Task<ClientDto> Save(ClientDto dto)
        {
            var existingClient = await _unitOfWork.Client.Get(c => c.ClientName == dto.ClientName);

            if (existingClient != null)
            {
                throw new InvalidOperationException($"Client '{dto.ClientName}' already exists.");
            }

            var client = _mapper.Map<Client>(dto);

            _unitOfWork.Client.Add(client);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Client Save",
                Remarks = $"Client {dto.ClientName} has been created."
            });

            return _mapper.Map<ClientDto>(client);
        }

        public async Task<ClientDto> Update(ClientDto dto)
        {
            var duplicate = await _unitOfWork.Client.Get(c =>
                c.ClientName == dto.ClientName &&
                c.ClientId != dto.ClientId);

            if (duplicate != null)
            {
                throw new InvalidOperationException($"Client '{dto.ClientName}' already exists.");
            }

            var client = _mapper.Map<Client>(dto);

            _unitOfWork.Client.Update(client);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Client Update",
                Remarks = $"Client {dto.ClientName} has been updated."
            });

            return _mapper.Map<ClientDto>(client);
        }

        public async Task<bool> Delete(int id)
        {
            var client = await _unitOfWork.Client.Get(c => c.ClientId == id);

            if(client == null)
            {
                return false;
            }

            _unitOfWork.Client.SoftRemove(client!);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Client Delete",
                Remarks = $"Client {client.ClientName} has been deleted."
            });

            return true;
        }

        public async Task<ClientDto?> Get(Expression<Func<Client, bool>> filter, string? includeProperties = null)
        {
            var client = await _unitOfWork.Client.Get(filter, includeProperties);

            if (client == null)
            {
                return null;
            }

            return _mapper.Map<ClientDto>(client);
        }

        public async Task<IEnumerable<ClientDto>?> GetAll(Expression<Func<Client, bool>>? filter = null, string? includeProperties = null)
        {
            var clients = await _unitOfWork.Client.GetAll(filter, includeProperties);

            if (clients == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<ClientDto>>(clients);
        }
    }
}
