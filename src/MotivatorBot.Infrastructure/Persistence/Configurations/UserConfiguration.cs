using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotivatorBot.Domain.Entities;

namespace MotivatorBot.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.TelegramUserId);
        builder.Property(u => u.TelegramUserId).HasColumnName("telegram_user_id");
        builder.Property(u => u.ChatId).HasColumnName("chat_id").IsRequired();
        builder.Property(u => u.Username).HasColumnName("username").HasMaxLength(64);
        builder.Property(u => u.FirstName).HasColumnName("first_name").HasMaxLength(128).IsRequired();
        builder.Property(u => u.RegisteredAt).HasColumnName("registered_at").IsRequired();

        builder.HasMany(u => u.WeightEntries)
            .WithOne()
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
