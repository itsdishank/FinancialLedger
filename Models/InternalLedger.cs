using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinancialLedger.Api.Models
{
    public class InternalLedger
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TransactionReference { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string AccountId { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(19,4)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }
    }
}