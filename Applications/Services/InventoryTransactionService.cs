using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class InventoryTransactionService : IInventoryTransactionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public InventoryTransactionService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<InventoryTransactionDto> Save(InventoryTransactionDto dto)
        {
            var transaction = _mapper.Map<InventoryTransaction>(dto);

            transaction.CreatedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            transaction.CreatedDate = DateTime.UtcNow;

            await _unitOfWork.InventoryTransaction.SaveTransaction(transaction);

            await _unitOfWork.Save();

            transaction.InventoryItem = (await _unitOfWork.InventoryItem.Get(i => i.ItemId == transaction.ItemId))!;
            transaction.LabLocation = (await _unitOfWork.LabLocation.Get(l => l.LabLocationId == transaction.LabLocationId))!;

            await _activityLoggerService.LogInfoAsync("InventoryTransaction/Save", $"Inventory transaction has been created.");

            return _mapper.Map<InventoryTransactionDto>(transaction);
        }

        public async Task<InventoryTransactionDto> Update(InventoryTransactionDto dto)
        {
            var transaction = _mapper.Map<InventoryTransaction>(dto);

            transaction.ModifiedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            transaction.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.InventoryTransaction.UpdateTransaction(transaction);

            await _unitOfWork.Save();

            transaction.InventoryItem = (await _unitOfWork.InventoryItem.Get(i => i.ItemId == transaction.ItemId))!;
            transaction.LabLocation = (await _unitOfWork.LabLocation.Get(l => l.LabLocationId == transaction.LabLocationId))!;

            await _activityLoggerService.LogInfoAsync("InventoryTransaction/Update", $"Inventory Transaction has been updated.");

            return _mapper.Map<InventoryTransactionDto>(transaction);
        }

        public async Task<bool> Delete(int id)
        {
            var transaction = await _unitOfWork.InventoryTransaction.Get(t => t.TransactionId == id);

            if (transaction == null)
            {
                return false;
            }

            _unitOfWork.InventoryTransaction.SoftRemove(transaction!);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("InventoryTransaction/Delete", $"Inventory Transaction has been deleted.");

            return true;
        }

        public async Task<InventoryTransactionDto?> Get(Expression<Func<InventoryTransaction, bool>> filter, string? includeProperties = null)
        {
            var transaction = await _unitOfWork.InventoryTransaction.Get(filter, includeProperties);

            if (transaction == null)
            {
                return null;
            }

            return _mapper.Map<InventoryTransactionDto>(transaction);
        }

        public async Task<IEnumerable<InventoryTransactionDto>?> GetAll(Expression<Func<InventoryTransaction, bool>>? filter = null, string? includeProperties = null)
        {
            var transactions = await _unitOfWork.InventoryTransaction.GetAll(filter, includeProperties);

            if (transactions == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<InventoryTransactionDto>>(transactions);
        }

        public async Task<List<ItemStock>?> GetAllItemStocks(int? categoryId = null)
        {
            var stocks = await _unitOfWork.InventoryTransaction.GetAllItemStocks(categoryId);

            return stocks.Select(x => new ItemStock
            {
                ItemId = x.ItemId,
                ItemName = x.ItemName,
                AvailableStock = x.Item3,
                IsCritical = x.Item3 <= x.Item4
            })?.ToList() ?? null;
        }

        public async Task<int> GetTotalStockCount()
        {
            return await _unitOfWork.InventoryTransaction.GetTotalStockCount();
        }

        public async Task<List<ItemStock>?> GetCriticalItemStocks()
        {
            var stocks = await _unitOfWork.InventoryTransaction.GetCriticalItemStocks();

            return stocks.Select(x => new ItemStock
            {
                ItemId = x.ItemId,
                ItemName = x.ItemName,
                AvailableStock = x.Item3,
                IsCritical = x.Item3 <= x.Item4
            })?.ToList() ?? null;
        }

        public async Task<int> GetCriticalItemCount()
        {
            return await _unitOfWork.InventoryTransaction.GetCriticalItemCount();
        }
    }
}
