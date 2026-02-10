using System;
using System.ComponentModel.DataAnnotations;

namespace SimpleComplianceDemo.Domain.Entities
{
    /// <summary>
    /// Represents a financial transaction
    /// </summary>
    public class Transaction : BaseEntity
    {
        /// <summary>
        /// Transaction amount in local currency
        /// </summary>
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal Amount { get; set; }
        
        /// <summary>
        /// Currency code (ISO 4217)
        /// </summary>
        [Required]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Currency must be 3 characters")]
        public string Currency { get; set; } = string.Empty;
        
        /// <summary>
        /// Transaction description
        /// </summary>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
    }
}
