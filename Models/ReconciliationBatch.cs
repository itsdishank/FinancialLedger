using System;
using System.ComponentModel.DataAnnotations;

namespace FinancialLedger.Api.Models
{
    public class ReconciliationBatch
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UploadedByUserId { get; set; }
        public User? UploadedByUser { get; set; } // EF Core Navigation Property

        public DateTime UploadTimestamp { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public int TotalRecordsProcessed { get; set; } = 0;
        public int AnomaliesDetected { get; set; } = 0;
    }
}