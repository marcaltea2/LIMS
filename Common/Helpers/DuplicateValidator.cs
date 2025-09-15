using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers
{
    public static class DuplicateValidator
    {
        public static void ValidateDuplicate<T>(
        T? duplicate,
        string entityName,
        string displayValue,
        Func<T, bool> isActiveSelector)
        {
            if (duplicate == null) return;

            if (!isActiveSelector(duplicate))
            {
                throw new InvalidOperationException(
                    $"{entityName} '{displayValue}' already exists in the system but is currently inactive. " +
                    $"Please reactivate the existing {entityName.ToLower()} instead of creating a new one.");
            }

            throw new InvalidOperationException(
                $"{entityName} '{displayValue}' already exists and is currently active. " +
                $"{entityName}s must be unique.");
        }
    }
}
