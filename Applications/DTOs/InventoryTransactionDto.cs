using Common.Constants;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.DTOs
{
    public class InventoryTransactionDto
    {
        public int TransactionId { get; set; } // Used for Edit/Delete

        [Required(ErrorMessage = "Item is required.")]
        [Display(Name = "Item")]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Transaction type is required.")]
        [EnumDataType(typeof(TransactionType), ErrorMessage = "Transaction type must be valid.")]
        [Display(Name = "Type")]
        public TransactionType TransactionType { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime TransactionDate { get; set; }

        [Required(ErrorMessage = "Laboratory location is required.")]
        [Display(Name = "Laboratory Location")]
        public int LabLocationId { get; set; }

        public int CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

        public int? ModifiedById { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;

        [ValidateNever]
        public InventoryItem InventoryItem { get; set; }

        [ValidateNever]
        public LabLocation LabLocation { get; set; }

        [ValidateNever]
        public User CreatedBy { get; set; }

        [ValidateNever]
        public User? ModifiedBy { get; set; }
    }
}
