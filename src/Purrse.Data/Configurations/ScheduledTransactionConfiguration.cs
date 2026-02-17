using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class ScheduledTransactionConfiguration : IEntityTypeConfiguration<ScheduledTransaction>
{
    public void Configure(EntityTypeBuilder<ScheduledTransaction> builder)
    {
        builder.ToTable("scheduled_transactions");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Amount).HasPrecision(18, 2);
        builder.Property(s => s.PayeeName).HasMaxLength(500);
        builder.Property(s => s.Memo).HasMaxLength(1000);

        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Account)
            .WithMany()
            .HasForeignKey(s => s.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Payee)
            .WithMany()
            .HasForeignKey(s => s.PayeeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(s => s.Category)
            .WithMany()
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
