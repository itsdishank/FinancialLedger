using System;
using System.ComponentModel.DataAnnotations;

namespace FinancialLedger.Api.Models
{
    public class Anomaly
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid BatchId { get; set; }
        public ReconciliationBatch? Batch { get; set; } // EF Core Navigation Property

        [Required]
        public Guid UploadedTransactionId { get; set; }
        public UploadedTransaction? UploadedTransaction { get; set; }

        public Guid? LedgerTransactionId { get; set; } // Nullable because it might be missing from ledger completely
        public InternalLedger? LedgerTransaction { get; set; }

        [Required]
        [MaxLength(100)]
        public string AnomalyType { get; set; } = string.Empty;

        public bool Resolved { get; set; } = false;
    }
}