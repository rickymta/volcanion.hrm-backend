using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.ToTable("shifts");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Code)
            .HasColumnName("code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(s => s.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(s => s.StartTime)
            .HasColumnName("start_time")
            .IsRequired();

        builder.Property(s => s.EndTime)
            .HasColumnName("end_time")
            .IsRequired();

        builder.Property(s => s.BreakDuration)
            .HasColumnName("break_duration");

        builder.Property(s => s.WorkingHours)
            .HasColumnName("working_hours")
            .HasColumnType("decimal(4,2)")
            .IsRequired();

        builder.Property(s => s.CheckInGracePeriodMinutes)
            .HasColumnName("check_in_grace_period_minutes")
            .IsRequired()
            .HasDefaultValue(15);

        builder.Property(s => s.CheckOutGracePeriodMinutes)
            .HasColumnName("check_out_grace_period_minutes")
            .IsRequired()
            .HasDefaultValue(15);

        builder.Property(s => s.IsActive)
            .HasColumnName("is_active")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.Description)
            .HasColumnName("description")
            .HasMaxLength(500);

        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(s => s.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(s => s.Code)
            .IsUnique()
            .HasDatabaseName("ix_shifts_code");

        builder.HasIndex(s => s.Type)
            .HasDatabaseName("ix_shifts_type");

        builder.HasIndex(s => s.IsActive)
            .HasDatabaseName("ix_shifts_is_active");

        builder.HasIndex(s => new { s.StartTime, s.EndTime })
            .HasDatabaseName("ix_shifts_time_range");
    }
}
