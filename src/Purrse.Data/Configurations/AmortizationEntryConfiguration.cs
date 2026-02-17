using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class AmortizationEntryConfiguration : IEntityTypeConfiguration<AmortizationEntry>
{
    public void Configure(EntityTypeBuilder<AmortizationEntry> builder)
    {
        builder.ToTable("amortization_entries");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.PaymentAmount).HasPrecision(18, 2);
        builder.Property(a => a.PrincipalAmount).HasPrecision(18, 2);
        builder.Property(a => a.InterestAmount).HasPrecision(18, 2);
        builder.Property(a => a.EscrowAmount).HasPrecision(18, 2);
        builder.Property(a => a.RemainingBalance).HasPrecision(18, 2);

        builder.HasOne(a => a.LoanDetail)
            .WithMany(l => l.AmortizationEntries)
            .HasForeignKey(a => a.LoanDetailId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
