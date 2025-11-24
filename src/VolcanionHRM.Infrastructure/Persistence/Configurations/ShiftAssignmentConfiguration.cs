using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class ShiftAssignmentConfiguration : IEntityTypeConfiguration<ShiftAssignment>
{
    public void Configure(EntityTypeBuilder<ShiftAssignment> builder)
    {
        builder.ToTable("shift_assignments");

        builder.HasKey(sa => sa.Id);

        builder.Property(sa => sa.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(sa => sa.EmployeeId)
            .HasColumnName("employee_id")
            .IsRequired();

        builder.Property(sa => sa.ShiftId)
            .HasColumnName("shift_id")
            .IsRequired();

        builder.Property(sa => sa.Date)
            .HasColumnName("date")
            .IsRequired();

        builder.Property(sa => sa.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(sa => sa.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(sa => sa.AssignedBy)
            .HasColumnName("assigned_by")
            .IsRequired();

        builder.Property(sa => sa.Notes)
            .HasColumnName("notes")
            .HasMaxLength(500);

        builder.Property(sa => sa.EndDate)
            .HasColumnName("end_date");

        builder.Property(sa => sa.Pattern)
            .HasColumnName("pattern")
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(sa => sa.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(sa => sa.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(sa => sa.EmployeeId)
            .HasDatabaseName("ix_shift_assignments_employee_id");

        builder.HasIndex(sa => sa.ShiftId)
            .HasDatabaseName("ix_shift_assignments_shift_id");

        builder.HasIndex(sa => sa.Date)
            .HasDatabaseName("ix_shift_assignments_date");

        builder.HasIndex(sa => sa.Type)
            .HasDatabaseName("ix_shift_assignments_type");

        builder.HasIndex(sa => sa.Status)
            .HasDatabaseName("ix_shift_assignments_status");

        builder.HasIndex(sa => new { sa.EmployeeId, sa.Date })
            .IsUnique()
            .HasDatabaseName("ix_shift_assignments_employee_date");

        builder.HasIndex(sa => new { sa.ShiftId, sa.Date })
            .HasDatabaseName("ix_shift_assignments_shift_date");

        // Relationships
        builder.HasOne(sa => sa.Employee)
            .WithMany()
            .HasForeignKey(sa => sa.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sa => sa.Shift)
            .WithMany(s => s.Assignments)
            .HasForeignKey(sa => sa.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
