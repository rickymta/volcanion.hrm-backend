using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class CandidateConfiguration : IEntityTypeConfiguration<Candidate>
{
    public void Configure(EntityTypeBuilder<Candidate> builder)
    {
        builder.ToTable("candidates");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(c => c.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasColumnName("email")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(20);

        builder.Property(c => c.Address)
            .HasColumnName("address")
            .HasMaxLength(500);

        builder.Property(c => c.DateOfBirth)
            .HasColumnName("date_of_birth");

        builder.Property(c => c.JobPositionId)
            .HasColumnName("job_position_id");

        builder.Property(c => c.AppliedPosition)
            .HasColumnName("applied_position")
            .HasMaxLength(200);

        builder.Property(c => c.Source)
            .HasColumnName("source")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.CurrentStage)
            .HasColumnName("current_stage")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(c => c.ResumePath)
            .HasColumnName("resume_path")
            .HasMaxLength(500);

        builder.Property(c => c.CoverLetter)
            .HasColumnName("cover_letter")
            .HasMaxLength(2000);

        builder.Property(c => c.ExpectedSalary)
            .HasColumnName("expected_salary")
            .HasColumnType("decimal(18,2)");

        builder.Property(c => c.YearsOfExperience)
            .HasColumnName("years_of_experience");

        builder.Property(c => c.Skills)
            .HasColumnName("skills")
            .HasMaxLength(1000);

        builder.Property(c => c.Education)
            .HasColumnName("education")
            .HasMaxLength(1000);

        builder.Property(c => c.ApplicationDate)
            .HasColumnName("application_date");

        builder.Property(c => c.AssignedRecruiter)
            .HasColumnName("assigned_recruiter");

        builder.Property(c => c.Notes)
            .HasColumnName("notes")
            .HasMaxLength(2000);

        builder.Property(c => c.OverallRating)
            .HasColumnName("overall_rating");

        builder.Property(c => c.EvaluationNotes)
            .HasColumnName("evaluation_notes")
            .HasMaxLength(2000);

        builder.Property(c => c.ConvertedToEmployeeId)
            .HasColumnName("converted_to_employee_id");

        builder.Property(c => c.HiredDate)
            .HasColumnName("hired_date");

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(c => c.Email)
            .HasDatabaseName("ix_candidates_email");

        builder.HasIndex(c => c.PhoneNumber)
            .HasDatabaseName("ix_candidates_phone_number");

        builder.HasIndex(c => c.JobPositionId)
            .HasDatabaseName("ix_candidates_job_position_id");

        builder.HasIndex(c => c.Source)
            .HasDatabaseName("ix_candidates_source");

        builder.HasIndex(c => c.Status)
            .HasDatabaseName("ix_candidates_status");

        builder.HasIndex(c => c.AssignedRecruiter)
            .HasDatabaseName("ix_candidates_assigned_recruiter");

        builder.HasIndex(c => c.ConvertedToEmployeeId)
            .HasDatabaseName("ix_candidates_converted_to_employee_id");

        // Relationships
        builder.HasMany(c => c.Interviews)
            .WithOne(i => i.Candidate)
            .HasForeignKey(i => i.CandidateId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
