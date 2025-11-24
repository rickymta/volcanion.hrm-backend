using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class EmployeeHistoryConfiguration : IEntityTypeConfiguration<EmployeeHistory>
{
    public void Configure(EntityTypeBuilder<EmployeeHistory> builder)
    {
        builder.ToTable("employee_histories");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(h => h.EmployeeId)
            .HasColumnName("employee_id")
            .IsRequired();

        builder.Property(h => h.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(h => h.EffectiveDate)
            .HasColumnName("effective_date")
            .IsRequired();

        builder.Property(h => h.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(h => h.OldDepartmentId)
            .HasColumnName("old_department_id");

        builder.Property(h => h.NewDepartmentId)
            .HasColumnName("new_department_id");

        builder.Property(h => h.OldPosition)
            .HasColumnName("old_position")
            .HasMaxLength(200);

        builder.Property(h => h.NewPosition)
            .HasColumnName("new_position")
            .HasMaxLength(200);

        builder.Property(h => h.OldSalary)
            .HasColumnName("old_salary")
            .HasColumnType("decimal(18,2)");

        builder.Property(h => h.NewSalary)
            .HasColumnName("new_salary")
            .HasColumnType("decimal(18,2)");

        builder.Property(h => h.Reason)
            .HasColumnName("reason")
            .HasMaxLength(500);

        builder.Property(h => h.ApprovedBy)
            .HasColumnName("approved_by");

        builder.Property(h => h.DocumentPath)
            .HasColumnName("document_path")
            .HasMaxLength(500);

        builder.Property(h => h.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(h => h.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(h => h.EmployeeId)
            .HasDatabaseName("ix_employee_histories_employee_id");

        builder.HasIndex(h => h.Type)
            .HasDatabaseName("ix_employee_histories_type");

        builder.HasIndex(h => h.EffectiveDate)
            .HasDatabaseName("ix_employee_histories_effective_date");

        builder.HasIndex(h => new { h.EmployeeId, h.EffectiveDate })
            .HasDatabaseName("ix_employee_histories_employee_date");

        // Relationships
        builder.HasOne(h => h.Employee)
            .WithMany()
            .HasForeignKey(h => h.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
