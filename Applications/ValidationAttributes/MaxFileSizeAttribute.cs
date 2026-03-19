using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.ValidationAttributes
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly long _maxBytes;
        public MaxFileSizeAttribute(long maxBytes) => _maxBytes = maxBytes;

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is IFormFile file && file.Length > _maxBytes)
                return new ValidationResult($"File size must not exceed {_maxBytes / 1024 / 1024}MB.");

            return ValidationResult.Success;
        }
    }
}

