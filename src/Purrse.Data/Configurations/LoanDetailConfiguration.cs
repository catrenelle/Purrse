using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class LoanDetailConfiguration : IEntityTypeConfiguration<LoanDetail>
{
    public void Configure(EntityTypeBuilder<LoanDetail> builder)
    {
        builder.ToTable("loan_details");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.OriginalBalance).HasPrecision(18, 2);
        builder.Property(l => l.InterestRate).HasPrecision(8, 4);
        builder.Property(l => l.MonthlyPayment).HasPrecision(18, 2);
        builder.Property(l => l.EscrowAmount).HasPrecision(18, 2);
        builder.Property(l => l.ExtraPayment).HasPrecision(18, 2);
    }
}
