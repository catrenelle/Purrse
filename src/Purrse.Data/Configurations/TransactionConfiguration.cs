using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.PayeeName).HasMaxLength(500);
        builder.Property(t => t.Memo).HasMaxLength(1000);
        builder.Property(t => t.ReferenceNumber).HasMaxLength(100);
        builder.Property(t => t.CheckNumber).HasMaxLength(20);
        builder.Property(t => t.FitId).HasMaxLength(255);
        builder.Property(t => t.Fingerprint).HasMaxLength(64);

        builder.HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Payee)
            .WithMany(p => p.Transactions)
            .HasForeignKey(t => t.PayeeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.Category)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.TransferTransaction)
            .WithOne()
            .HasForeignKey<Transaction>(t => t.TransferTransactionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.ImportBatch)
            .WithMany(b => b.Transactions)
            .HasForeignKey(t => t.ImportBatchId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.Reconciliation)
            .WithMany(r => r.Transactions)
            .HasForeignKey(t => t.ReconciliationId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(t => t.AccountId);
        builder.HasIndex(t => t.Date);
        builder.HasIndex(t => t.Fingerprint);
        builder.HasIndex(t => t.FitId);
    }
}
