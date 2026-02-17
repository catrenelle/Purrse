using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class InvestmentHoldingConfiguration : IEntityTypeConfiguration<InvestmentHolding>
{
    public void Configure(EntityTypeBuilder<InvestmentHolding> builder)
    {
        builder.ToTable("investment_holdings");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Shares).HasPrecision(18, 6);
        builder.Property(h => h.CostBasis).HasPrecision(18, 2);

        builder.HasOne(h => h.Account)
            .WithMany(a => a.InvestmentHoldings)
            .HasForeignKey(h => h.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.Security)
            .WithMany(s => s.Holdings)
            .HasForeignKey(h => h.SecurityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SecurityConfiguration : IEntityTypeConfiguration<Security>
{
    public void Configure(EntityTypeBuilder<Security> builder)
    {
        builder.ToTable("securities");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Symbol).HasMaxLength(20).IsRequired();
        builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
        builder.Property(s => s.SecurityType).HasMaxLength(50);

        builder.HasIndex(s => s.Symbol).IsUnique();
    }
}

public class SecurityPriceConfiguration : IEntityTypeConfiguration<SecurityPrice>
{
    public void Configure(EntityTypeBuilder<SecurityPrice> builder)
    {
        builder.ToTable("security_prices");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Price).HasPrecision(18, 4);

        builder.HasOne(p => p.Security)
            .WithMany(s => s.Prices)
            .HasForeignKey(p => p.SecurityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.SecurityId, p.Date }).IsUnique();
    }
}
