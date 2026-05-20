using Microsoft.EntityFrameworkCore;
using FinancialLedger.Api.Models;

namespace FinancialLedger.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        // The constructor accepts the connection options we will inject from Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // These DbSets represent your physical PostgreSQL tables
        public DbSet<User> Users { get; set; }
        public DbSet<InternalLedger> Internal_Ledger { get; set; }
        public DbSet<ReconciliationBatch> Reconciliation_Batches { get; set; }
        public DbSet<UploadedTransaction> Uploaded_Transactions { get; set; }
        public DbSet<Anomaly> Anomalies { get; set; }
    }
}