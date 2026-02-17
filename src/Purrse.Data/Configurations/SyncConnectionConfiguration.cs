using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class SyncConnectionConfiguration : IEntityTypeConfiguration<SyncConnection>
{
    public void Configure(EntityTypeBuilder<SyncConnection> builder)
    {
        builder.ToTable("sync_connections");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.InstitutionName).HasMaxLength(200).IsRequired();
        builder.Property(c => c.InstitutionId).HasMaxLength(100);
        builder.Property(c => c.EncryptedAccessToken).HasColumnType("text").IsRequired();
        builder.Property(c => c.PlaidItemId).HasMaxLength(200);
        builder.Property(c => c.LastSyncError).HasMaxLength(2000);

        builder.HasOne(c => c.User)
            .WithMany(u => u.SyncConnections)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => c.UserId);
        builder.HasIndex(c => c.PlaidItemId);
    }
}

public class LinkedAccountConfiguration : IEntityTypeConfiguration<LinkedAccount>
{
    public void Configure(EntityTypeBuilder<LinkedAccount> builder)
    {
        builder.ToTable("linked_accounts");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.ExternalAccountId).HasMaxLength(200).IsRequired();
        builder.Property(a => a.ExternalAccountName).HasMaxLength(200).IsRequired();
        builder.Property(a => a.ExternalAccountType).HasMaxLength(50);
        builder.Property(a => a.ExternalAccountMask).HasMaxLength(20);
        builder.Property(a => a.LastKnownBalance).HasPrecision(18, 2);

        builder.HasOne(a => a.SyncConnection)
            .WithMany(c => c.LinkedAccounts)
            .HasForeignKey(a => a.SyncConnectionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Account)
            .WithMany(acc => acc.LinkedAccounts)
            .HasForeignKey(a => a.AccountId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => new { a.SyncConnectionId, a.ExternalAccountId }).IsUnique();
        builder.HasIndex(a => a.AccountId);
    }
}

public class BankSyncSettingsConfiguration : IEntityTypeConfiguration<BankSyncSettings>
{
    public void Configure(EntityTypeBuilder<BankSyncSettings> builder)
    {
        builder.ToTable("bank_sync_settings");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.EncryptedPlaidClientId).HasColumnType("text");
        builder.Property(s => s.EncryptedPlaidSecret).HasColumnType("text");
        builder.Property(s => s.PlaidEnvironment).HasMaxLength(20);

        builder.HasOne(s => s.User)
            .WithOne(u => u.BankSyncSettings)
            .HasForeignKey<BankSyncSettings>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.UserId).IsUnique();
    }
}

public class SyncLogConfiguration : IEntityTypeConfiguration<SyncLog>
{
    public void Configure(EntityTypeBuilder<SyncLog> builder)
    {
        builder.ToTable("sync_logs");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.ErrorMessage).HasMaxLength(2000);

        builder.HasOne(l => l.SyncConnection)
            .WithMany(c => c.SyncLogs)
            .HasForeignKey(l => l.SyncConnectionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.LinkedAccount)
            .WithMany()
            .HasForeignKey(l => l.LinkedAccountId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(l => l.SyncConnectionId);
        builder.HasIndex(l => l.StartedAt);
    }
}
