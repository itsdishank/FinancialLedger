using CsvHelper.Configuration.Attributes;
using System;

namespace FinancialLedger.Api.DTOs
{
    public class CsvTransactionDto
    {
        // The [Name] attribute tells CsvHelper exactly which column header to look for in the file
        [Name("TransactionId", "Reference", "RefID")]
        public string TransactionReference { get; set; } = string.Empty;

        [Name("Amount", "Value")]
        public decimal Amount { get; set; }

        [Name("Date", "TransactionDate")]
        public DateTime TransactionDate { get; set; }
    }
}