using CsvHelper;
using CsvHelper.Configuration;
using FinancialLedger.Api.Data;
using FinancialLedger.Api.DTOs;
using FinancialLedger.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FinancialLedger.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UploadController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("csv")]
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            // 1. Validate the incoming file
            if (file == null || file.Length == 0)
                return BadRequest("No file was uploaded.");

            if (!file.FileName.EndsWith(".csv"))
                return BadRequest("Only CSV files are allowed.");

            // 2. Identity Bypass (Temporary for Phase 1)
            // We have not built JWT auth yet, so we will generate a system user to satisfy the database foreign key constraints.
            var systemUser = await _context.Users.FirstOrDefaultAsync();
            if (systemUser == null)
            {
                systemUser = new User { Email = "system@enterprise.com", PasswordHash = "NO_AUTH_YET" };
                _context.Users.Add(systemUser);
                await _context.SaveChangesAsync(); // Saves the user to generate the UUID
            }

            // 3. Create the Umbrella Batch Record
            var batch = new ReconciliationBatch
            {
                UploadedByUserId = systemUser.Id,
                Status = "Processing"
            };
            _context.Reconciliation_Batches.Add(batch);
            await _context.SaveChangesAsync(); // Saves the batch to generate the Batch UUID

            // 4. Stream and Parse the CSV
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null
            };

            using var stream = new StreamReader(file.OpenReadStream());
            using var csv = new CsvReader(stream, config);

            // CsvHelper automatically maps the rows to our DTO
            var records = csv.GetRecords<CsvTransactionDto>().ToList();

            // 5. Map DTOs to standard Database Entities
            var uploadedTransactions = records.Select(dto => new UploadedTransaction
            {
                BatchId = batch.Id,
                RawTransactionReference = dto.TransactionReference,
                RawAmount = dto.Amount,
                RawDate = dto.TransactionDate.ToUniversalTime()
            }).ToList();

            // 6. Bulk Insert the Records
            _context.Uploaded_Transactions.AddRange(uploadedTransactions);

            // 7. Update Batch Status
            batch.TotalRecordsProcessed = uploadedTransactions.Count;
            batch.Status = "Completed";

            await _context.SaveChangesAsync();

            // 8. Return Success Payload
            return Ok(new
            {
                message = "File processed securely.",
                batchId = batch.Id,
                recordsInserted = batch.TotalRecordsProcessed
            });
        }
    }
}