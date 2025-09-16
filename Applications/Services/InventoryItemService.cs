using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Domain.Constants.Permissions;

namespace Applications.Services
{
    public class InventoryItemService : IInventoryItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService;

        public InventoryItemService(IUnitOfWork unitOfWork, IMapper mapper, IAuditLogService auditLogService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditLogService = auditLogService;
        }

        public async Task<InventoryItemDto> Save(InventoryItemDto dto)
        {
            var existingItem = await _unitOfWork.InventoryItem.Get(i => i.Name == dto.Name);

            DuplicateValidator.ValidateDuplicate(existingItem, "InventoryItem", dto.Name, x => x.IsActive);

            var item = _mapper.Map<InventoryItem>(dto);

            _unitOfWork.InventoryItem.Add(item);

            await _unitOfWork.Save();

            item.InventoryItemCategory = (await _unitOfWork.InventoryItemCategory.Get(c => c.CategoryId == dto.CategoryId))!;

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Inventory Item Save",
                Remarks = $"Inventory Item {dto.Name} has been created."
            });

            return _mapper.Map<InventoryItemDto>(item);
        }

        public async Task<InventoryItemDto> Update(InventoryItemDto dto)
        {
            // Check for duplicates, excluding the current product
            var duplicate = await _unitOfWork.InventoryItem.Get(i =>
                i.Name == dto.Name &&
                i.ItemId != dto.ItemId);

            DuplicateValidator.ValidateDuplicate(duplicate, "InventoryItem", dto.Name, x => x.IsActive);

            var item = _mapper.Map<InventoryItem>(dto);

            _unitOfWork.InventoryItem.Update(item);

            await _unitOfWork.Save();

            item.InventoryItemCategory = (await _unitOfWork.InventoryItemCategory.Get(c => c.CategoryId == dto.CategoryId))!;

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Inventory Item Update",
                Remarks = $"Inventory Item {dto.Name} has been updated."
            });

            return _mapper.Map<InventoryItemDto>(item);
        }

        public async Task<bool> Delete(int id)
        {
            var item = await _unitOfWork.InventoryItem.Get(i => i.ItemId == id);

            if (item == null)
            {
                return false;
            }

            _unitOfWork.InventoryItem.SoftRemove(item!);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Inventory Item Delete",
                Remarks = $"Inventory Item {item.Name} has been deleted."
            });

            return true;
        }

        public async Task<InventoryItemDto?> Get(Expression<Func<InventoryItem, bool>> filter, string? includeProperties = null)
        {
            var item = await _unitOfWork.InventoryItem.Get(filter, includeProperties);

            if (item == null)
            {
                return null;
            }

            return _mapper.Map<InventoryItemDto>(item);
        }

        public async Task<IEnumerable<InventoryItemDto>?> GetAll(Expression<Func<InventoryItem, bool>>? filter = null, string? includeProperties = null)
        {
            var items = await _unitOfWork.InventoryItem.GetAll(filter, includeProperties);

            if (items == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<InventoryItemDto>>(items);
        }
    }
}
