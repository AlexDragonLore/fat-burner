using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotivatorBot.Domain.Entities;

namespace MotivatorBot.Infrastructure.Persistence.Configurations;

public class WeightEntryConfiguration : IEntityTypeConfiguration<WeightEntry>
{
    public void Configure(EntityTypeBuilder<WeightEntry> builder)
    {
        builder.ToTable("weight_entries");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(w => w.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(w => w.Date).HasColumnName("date").IsRequired();
        builder.Property(w => w.WeightKg).HasColumnName("weight_kg")
            .HasColumnType("numeric(5,1)").IsRequired();
        builder.Property(w => w.RecordedAt).HasColumnName("recorded_at").IsRequired();

        builder.HasIndex(w => new { w.UserId, w.Date }).IsUnique();
    }
}
