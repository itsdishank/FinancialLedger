using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialLedger.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Internal_Ledger",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TransactionReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AccountId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(19,4)", nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Internal_Ledger", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reconciliation_Batches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    UploadTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TotalRecordsProcessed = table.Column<int>(type: "integer", nullable: false),
                    AnomaliesDetected = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reconciliation_Batches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reconciliation_Batches_Users_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Uploaded_Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    RawTransactionReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RawAmount = table.Column<decimal>(type: "numeric(19,4)", nullable: false),
                    RawDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uploaded_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Uploaded_Transactions_Reconciliation_Batches_BatchId",
                        column: x => x.BatchId,
                        principalTable: "Reconciliation_Batches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Anomalies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    UploadedTransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LedgerTransactionId = table.Column<Guid>(type: "uuid", nullable: true),
                    AnomalyType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Resolved = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anomalies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Anomalies_Internal_Ledger_LedgerTransactionId",
                        column: x => x.LedgerTransactionId,
                        principalTable: "Internal_Ledger",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Anomalies_Reconciliation_Batches_BatchId",
                        column: x => x.BatchId,
                        principalTable: "Reconciliation_Batches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Anomalies_Uploaded_Transactions_UploadedTransactionId",
                        column: x => x.UploadedTransactionId,
                        principalTable: "Uploaded_Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Anomalies_BatchId",
                table: "Anomalies",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Anomalies_LedgerTransactionId",
                table: "Anomalies",
                column: "LedgerTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Anomalies_UploadedTransactionId",
                table: "Anomalies",
                column: "UploadedTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Reconciliation_Batches_UploadedByUserId",
                table: "Reconciliation_Batches",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Uploaded_Transactions_BatchId",
                table: "Uploaded_Transactions",
                column: "BatchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Anomalies");

            migrationBuilder.DropTable(
                name: "Internal_Ledger");

            migrationBuilder.DropTable(
                name: "Uploaded_Transactions");

            migrationBuilder.DropTable(
                name: "Reconciliation_Batches");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
