using Common.Constants;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.Data
{
    public static class InventoryTransactionData
    {
        public static List<InventoryTransaction> GetTransactions() => new()
        {
            new InventoryTransaction { TransactionId = 1, ItemId = 1, TransactionType = TransactionType.In, Quantity = 50, TransactionDate = DateTime.Now },
            new InventoryTransaction { TransactionId = 2, ItemId = 1, TransactionType = TransactionType.Out, Quantity = 10, TransactionDate = DateTime.Now.AddDays(-1) },
            new InventoryTransaction { TransactionId = 3, ItemId = 2, TransactionType = TransactionType.In, Quantity = 20, TransactionDate = DateTime.Now }
        };
    }
}
