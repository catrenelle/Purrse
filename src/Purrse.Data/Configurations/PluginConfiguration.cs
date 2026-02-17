using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class PluginRegistrationConfiguration : IEntityTypeConfiguration<PluginRegistration>
{
    public void Configure(EntityTypeBuilder<PluginRegistration> builder)
    {
        builder.ToTable("plugin_registrations");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PluginId).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Version).HasMaxLength(50).IsRequired();
        builder.Property(p => p.EntryAssembly).HasMaxLength(500);
        builder.Property(p => p.EntryType).HasMaxLength(500);

        builder.HasIndex(p => p.PluginId).IsUnique();
    }
}

public class PluginConfigurationEntityConfiguration : IEntityTypeConfiguration<Purrse.Core.Models.PluginConfiguration>
{
    public void Configure(EntityTypeBuilder<Purrse.Core.Models.PluginConfiguration> builder)
    {
        builder.ToTable("plugin_configurations");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Key).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Value).HasMaxLength(2000);

        builder.HasOne(c => c.PluginRegistration)
            .WithMany(p => p.Configurations)
            .HasForeignKey(c => c.PluginRegistrationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new { c.PluginRegistrationId, c.Key }).IsUnique();
    }
}
