using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinancialLedger.Api.Models
{
    public class UploadedTransaction
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid BatchId { get; set; }
        public ReconciliationBatch? Batch { get; set; } // EF Core Navigation Property

        [Required]
        [MaxLength(100)]
        public string RawTransactionReference { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(19,4)")]
        public decimal RawAmount { get; set; }

        public DateTime RawDate { get; set; }
    }
}