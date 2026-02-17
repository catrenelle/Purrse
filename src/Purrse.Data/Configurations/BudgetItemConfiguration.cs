using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class BudgetItemConfiguration : IEntityTypeConfiguration<BudgetItem>
{
    public void Configure(EntityTypeBuilder<BudgetItem> builder)
    {
        builder.ToTable("budget_items");
        builder.HasKey(bi => bi.Id);
        builder.Property(bi => bi.BudgetedAmount).HasPrecision(18, 2);

        builder.HasOne(bi => bi.Budget)
            .WithMany(b => b.Items)
            .HasForeignKey(bi => bi.BudgetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bi => bi.Category)
            .WithMany(c => c.BudgetItems)
            .HasForeignKey(bi => bi.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
