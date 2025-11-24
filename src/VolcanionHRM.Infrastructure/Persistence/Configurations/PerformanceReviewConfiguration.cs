using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class PerformanceReviewConfiguration : IEntityTypeConfiguration<PerformanceReview>
{
    public void Configure(EntityTypeBuilder<PerformanceReview> builder)
    {
        builder.ToTable("performance_reviews");

        builder.HasKey(pr => pr.Id);

        builder.Property(pr => pr.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(pr => pr.EmployeeId)
            .HasColumnName("employee_id")
            .IsRequired();

        builder.Property(pr => pr.ReviewerId)
            .HasColumnName("reviewer_id")
            .IsRequired();

        builder.Property(pr => pr.Period)
            .HasColumnName("period")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(pr => pr.Year)
            .HasColumnName("year")
            .IsRequired();

        builder.Property(pr => pr.Quarter)
            .HasColumnName("quarter");

        builder.Property(pr => pr.Month)
            .HasColumnName("month");

        builder.Property(pr => pr.ReviewDate)
            .HasColumnName("review_date")
            .IsRequired();

        builder.Property(pr => pr.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(pr => pr.ProductivityScore)
            .HasColumnName("productivity_score");

        builder.Property(pr => pr.QualityScore)
            .HasColumnName("quality_score");

        builder.Property(pr => pr.TeamworkScore)
            .HasColumnName("teamwork_score");

        builder.Property(pr => pr.LeadershipScore)
            .HasColumnName("leadership_score");

        builder.Property(pr => pr.InitiativeScore)
            .HasColumnName("initiative_score");

        builder.Property(pr => pr.OverallScore)
            .HasColumnName("overall_score")
            .HasColumnType("decimal(3,2)");

        builder.Property(pr => pr.Strengths)
            .HasColumnName("strengths")
            .HasMaxLength(2000);

        builder.Property(pr => pr.Weaknesses)
            .HasColumnName("weaknesses")
            .HasMaxLength(2000);

        builder.Property(pr => pr.Goals)
            .HasColumnName("goals")
            .HasMaxLength(2000);

        builder.Property(pr => pr.Comments)
            .HasColumnName("comments")
            .HasMaxLength(2000);

        builder.Property(pr => pr.EmployeeFeedback)
            .HasColumnName("employee_feedback")
            .HasMaxLength(2000);

        builder.Property(pr => pr.EmployeeAcknowledgedAt)
            .HasColumnName("employee_acknowledged_at");

        builder.Property(pr => pr.KpiAchievementPercentage)
            .HasColumnName("kpi_achievement_percentage")
            .HasColumnType("decimal(5,2)");

        builder.Property(pr => pr.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(pr => pr.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(pr => pr.EmployeeId)
            .HasDatabaseName("ix_performance_reviews_employee_id");

        builder.HasIndex(pr => pr.ReviewerId)
            .HasDatabaseName("ix_performance_reviews_reviewer_id");

        builder.HasIndex(pr => pr.Period)
            .HasDatabaseName("ix_performance_reviews_period");

        builder.HasIndex(pr => pr.Status)
            .HasDatabaseName("ix_performance_reviews_status");

        builder.HasIndex(pr => new { pr.EmployeeId, pr.Year, pr.Period })
            .HasDatabaseName("ix_performance_reviews_employee_year_period");

        // Relationships
        builder.HasOne(pr => pr.Employee)
            .WithMany()
            .HasForeignKey(pr => pr.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(pr => pr.KPIs)
            .WithOne(k => k.PerformanceReview)
            .HasForeignKey(k => k.PerformanceReviewId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
