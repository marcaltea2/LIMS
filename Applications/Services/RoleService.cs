using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Data_Access.DbContext;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RoleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleDto>?> GetAll(Expression<Func<Role, bool>>? filter = null, string? includeProperties = null)
        {
            var roles = await _unitOfWork.Role.GetAll(filter, includeProperties);

            if (roles == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<RoleDto>>(roles);
        }
    }
}
