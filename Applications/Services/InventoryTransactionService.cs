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
        private readonly IEmailService _emailService;

        public InventoryTransactionService(IUnitOfWork unitOfWork, 
                                           IMapper mapper, 
                                           IActivityLoggerService activityLoggerService, 
                                           IHttpContextAccessor httpContextAccessor,
                                           IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;   
        }

        public async Task<(InventoryTransactionDto transaction, int LatestQuantity, bool IsCritical)> Save(InventoryTransactionDto dto)
        {
            var transaction = _mapper.Map<InventoryTransaction>(dto);

            transaction.CreatedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            transaction.CreatedDate = DateTime.UtcNow;

            var (savedTransaction, latestQuantity, isCritical) = await _unitOfWork.InventoryTransaction.SaveTransaction(transaction);

            savedTransaction.InventoryItem = (await _unitOfWork.InventoryItem.Get(i => i.ItemId == transaction.ItemId, includeProperties:"InventoryItemCategory"))!;
            savedTransaction.LabLocation = (await _unitOfWork.LabLocation.Get(l => l.LabLocationId == transaction.LabLocationId))!;

            await _activityLoggerService.LogInfoAsync("InventoryTransaction/Save", $"Inventory transaction has been created.");

            var transactionDto = _mapper.Map<InventoryTransactionDto>(savedTransaction);

            return (transactionDto, latestQuantity, isCritical);
        }

        public async Task<(InventoryTransactionDto transaction, int LatestQuantity, bool IsCritical)> Update(InventoryTransactionDto dto)
        {
            var transaction = _mapper.Map<InventoryTransaction>(dto);

            transaction.ModifiedById = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            transaction.ModifiedDate = DateTime.UtcNow;

            var (updatedTransaction, latestQuantity, isCritical) = await _unitOfWork.InventoryTransaction.UpdateTransaction(transaction);

            transaction.InventoryItem = (await _unitOfWork.InventoryItem.Get(i => i.ItemId == transaction.ItemId, includeProperties:"InventoryItemCategory"))!;
            transaction.LabLocation = (await _unitOfWork.LabLocation.Get(l => l.LabLocationId == transaction.LabLocationId))!;

            await _activityLoggerService.LogInfoAsync("InventoryTransaction/Update", $"Inventory Transaction has been updated.");

            var transactionDto = _mapper.Map<InventoryTransactionDto>(updatedTransaction);

            return (transactionDto, latestQuantity, isCritical);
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

        public async Task<ResultResponse> SendEmailInventoryCrticialLevel(InventoryItemDto item, int qty)
        {
            var subject = $"Critical Stock Alert = {item.Name}";

            var sb = new StringBuilder();
            sb.AppendLine($"<p>Dear Team,</p>");
            sb.AppendLine("<p>This is to inform you that one of the inventory items has reached its <strong>critical stock level</strong>. Immediate action may be required to restock the item and avoid disruption of operations.</p>");

            sb.AppendLine("<p>Below are the details of the inventory item:</p>");

            sb.AppendLine("<p>");
            sb.AppendLine($"<strong>Item Name:</strong> {item?.Name ?? ""}<br/>");
            sb.AppendLine($"<strong>Category:</strong> {item?.InventoryItemCategory?.CategoryName ?? ""}<br/>");
            sb.AppendLine($"<strong>Current Quantity:</strong> {qty.ToString()}<br/>");
            sb.AppendLine($"<strong>Status:</strong> <span style='color:red; font-weight:bold;'>Critical</span>");
            sb.AppendLine("</p>");

            sb.AppendLine("<p>Please review this item and initiate the necessary procurement or replenishment process as soon as possible.</p>");
            sb.AppendLine("<p>Thank you for your prompt attention to this matter.</p>");

            var admins = await _unitOfWork.User.GetAll(u => u.Role!= null && u.Role.RoleName != RoleNames.Client) ?? new List<User>();

            var adminEmails = admins
                .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                .Select(u => u.Email!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (adminEmails.Count == 0)
            {
                await _activityLoggerService.LogInfoAsync("Inventory Transaction/Email", "No active admins emails found. Email notification skipped.");
                return new ResultResponse(false, "No active admin emails found. Email notification skipped.");
            }

            try
            {
                var result = await _emailService.SendEmail(
                    toEmail: adminEmails,
                    ccEmail: new List<string>(),
                    bccEmail: new List<string>(),
                    subject: subject,
                    body: sb.ToString(),
                    urlPath: string.Empty,
                    attachments: null
                );

                if (result.IsSuccess)
                {
                    await _activityLoggerService.LogInfoAsync("Inventory Transaction/Email", "Critical stock notification sent to admins.");
                    return new ResultResponse(true, "Critical stock notification email sent successfully.");
                }
                else
                {
                    string failedMsg = $"Failed to send critical stock email: {result.Message}";
                    await _activityLoggerService.LogInfoAsync("Inventory Transaction/Email", failedMsg);
                    return new ResultResponse(false, failedMsg);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"An error occurred while sending critical stock email: {ex.Message}";
                await _activityLoggerService.LogInfoAsync("Inventory Transaction/Email", errorMsg);
                return new ResultResponse(false, errorMsg);
            }
        }
    }
}
