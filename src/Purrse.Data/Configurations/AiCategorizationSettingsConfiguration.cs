using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Purrse.Core.Models;

namespace Purrse.Data.Configurations;

public class AiCategorizationSettingsConfiguration : IEntityTypeConfiguration<AiCategorizationSettings>
{
    public void Configure(EntityTypeBuilder<AiCategorizationSettings> builder)
    {
        builder.ToTable("ai_categorization_settings");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.OllamaUrl).HasMaxLength(500);
        builder.Property(s => s.ModelName).HasMaxLength(100);
        builder.Property(s => s.SystemPrompt).HasMaxLength(4000);
        builder.Property(s => s.UserPromptTemplate).HasMaxLength(4000);
        builder.Property(s => s.ChatBotName).HasMaxLength(100);

        builder.HasOne(s => s.User)
            .WithOne(u => u.AiCategorizationSettings)
            .HasForeignKey<AiCategorizationSettings>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.UserId).IsUnique();
    }
}
