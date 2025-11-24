using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class OvertimeRecordConfiguration : IEntityTypeConfiguration<OvertimeRecord>
{
    public void Configure(EntityTypeBuilder<OvertimeRecord> builder)
    {
        builder.ToTable("overtime_records");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(o => o.EmployeeId)
            .HasColumnName("employee_id")
            .IsRequired();

        builder.Property(o => o.Date)
            .HasColumnName("date")
            .IsRequired();

        builder.Property(o => o.StartTime)
            .HasColumnName("start_time")
            .IsRequired();

        builder.Property(o => o.EndTime)
            .HasColumnName("end_time")
            .IsRequired();

        builder.Property(o => o.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(o => o.Hours)
            .HasColumnName("hours")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(o => o.Multiplier)
            .HasColumnName("multiplier")
            .HasColumnType("decimal(3,1)")
            .IsRequired();

        builder.Property(o => o.Reason)
            .HasColumnName("reason")
            .HasMaxLength(500);

        builder.Property(o => o.Reason)
            .HasColumnName("reason")
            .HasMaxLength(500);

        builder.Property(o => o.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(o => o.ApprovedBy)
            .HasColumnName("approved_by");

        builder.Property(o => o.ApprovedAt)
            .HasColumnName("approved_at");

        builder.Property(o => o.RejectionReason)
            .HasColumnName("rejection_reason")
            .HasMaxLength(500);

        builder.Property(o => o.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(o => o.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(o => o.EmployeeId)
            .HasDatabaseName("ix_overtime_records_employee_id");

        builder.HasIndex(o => o.Date)
            .HasDatabaseName("ix_overtime_records_date");

        builder.HasIndex(o => o.Type)
            .HasDatabaseName("ix_overtime_records_type");

        builder.HasIndex(o => o.Status)
            .HasDatabaseName("ix_overtime_records_status");

        builder.HasIndex(o => new { o.EmployeeId, o.Date })
            .HasDatabaseName("ix_overtime_records_employee_date");

        // Relationships
        builder.HasOne(o => o.Employee)
            .WithMany()
            .HasForeignKey(o => o.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
