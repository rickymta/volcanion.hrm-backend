using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class KPIConfiguration : IEntityTypeConfiguration<KPI>
{
    public void Configure(EntityTypeBuilder<KPI> builder)
    {
        builder.ToTable("kpis");

        builder.HasKey(k => k.Id);

        builder.Property(k => k.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(k => k.EmployeeId)
            .HasColumnName("employee_id");

        builder.Property(k => k.DepartmentId)
            .HasColumnName("department_id");

        builder.Property(k => k.PerformanceReviewId)
            .HasColumnName("performance_review_id");

        builder.Property(k => k.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(k => k.Description)
            .HasColumnName("description")
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(k => k.Category)
            .HasColumnName("category")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(k => k.Unit)
            .HasColumnName("unit")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(k => k.TargetValue)
            .HasColumnName("target_value")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(k => k.ActualValue)
            .HasColumnName("actual_value")
            .HasColumnType("decimal(18,2)");

        builder.Property(k => k.Weight)
            .HasColumnName("weight")
            .HasColumnType("decimal(5,2)")
            .IsRequired();

        builder.Property(k => k.StartDate)
            .HasColumnName("start_date")
            .IsRequired();

        builder.Property(k => k.EndDate)
            .HasColumnName("end_date")
            .IsRequired();

        builder.Property(k => k.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(k => k.AchievementPercentage)
            .HasColumnName("achievement_percentage")
            .HasColumnType("decimal(5,2)");

        builder.Property(k => k.Notes)
            .HasColumnName("notes")
            .HasMaxLength(1000);

        builder.Property(k => k.CreatedBy)
            .HasColumnName("created_by")
            .IsRequired();

        builder.Property(k => k.LastUpdated)
            .HasColumnName("last_updated");

        builder.Property(k => k.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(k => k.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(k => k.EmployeeId)
            .HasDatabaseName("ix_kpis_employee_id");

        builder.HasIndex(k => k.DepartmentId)
            .HasDatabaseName("ix_kpis_department_id");

        builder.HasIndex(k => k.PerformanceReviewId)
            .HasDatabaseName("ix_kpis_performance_review_id");

        builder.HasIndex(k => k.Category)
            .HasDatabaseName("ix_kpis_category");

        builder.HasIndex(k => k.Status)
            .HasDatabaseName("ix_kpis_status");

        builder.HasIndex(k => new { k.StartDate, k.EndDate })
            .HasDatabaseName("ix_kpis_date_range");

        builder.HasIndex(k => new { k.EmployeeId, k.StartDate, k.EndDate })
            .HasDatabaseName("ix_kpis_employee_period");

        // Relationships
        builder.HasOne(k => k.Employee)
            .WithMany()
            .HasForeignKey(k => k.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(k => k.Department)
            .WithMany()
            .HasForeignKey(k => k.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(k => k.PerformanceReview)
            .WithMany(pr => pr.KPIs)
            .HasForeignKey(k => k.PerformanceReviewId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
