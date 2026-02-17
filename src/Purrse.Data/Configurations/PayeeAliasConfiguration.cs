using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class PayeeAliasConfiguration : IEntityTypeConfiguration<PayeeAlias>
{
    public void Configure(EntityTypeBuilder<PayeeAlias> builder)
    {
        builder.ToTable("payee_aliases");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Alias).HasMaxLength(300).IsRequired();

        builder.HasOne(a => a.Payee)
            .WithMany(p => p.Aliases)
            .HasForeignKey(a => a.PayeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.Alias);
    }
}
