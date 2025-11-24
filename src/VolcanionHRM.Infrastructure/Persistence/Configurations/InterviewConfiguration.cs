using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.ToTable("interviews");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(i => i.CandidateId)
            .HasColumnName("candidate_id")
            .IsRequired();

        builder.Property(i => i.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.ScheduledDate)
            .HasColumnName("scheduled_date")
            .IsRequired();

        builder.Property(i => i.StartTime)
            .HasColumnName("start_time")
            .IsRequired();

        builder.Property(i => i.EndTime)
            .HasColumnName("end_time")
            .IsRequired();

        builder.Property(i => i.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.Location)
            .HasColumnName("location")
            .HasMaxLength(500);

        builder.Property(i => i.MeetingLink)
            .HasColumnName("meeting_link")
            .HasMaxLength(500);

        builder.Property(i => i.InterviewerIds)
            .HasColumnName("interviewer_ids")
            .HasColumnType("nvarchar(max)")
            .HasConversion(
                v => string.Join(',', v.Select(id => id.ToString())),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToArray()
            );

        builder.Property(i => i.Notes)
            .HasColumnName("notes")
            .HasMaxLength(1000);

        builder.Property(i => i.Feedback)
            .HasColumnName("feedback")
            .HasMaxLength(2000);

        builder.Property(i => i.TechnicalScore)
            .HasColumnName("technical_score");

        builder.Property(i => i.CommunicationScore)
            .HasColumnName("communication_score");

        builder.Property(i => i.CulturalFitScore)
            .HasColumnName("cultural_fit_score");

        builder.Property(i => i.OverallScore)
            .HasColumnName("overall_score");

        builder.Property(i => i.Result)
            .HasColumnName("result")
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(i => i.CompletedAt)
            .HasColumnName("completed_at");

        builder.Property(i => i.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(i => i.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(i => i.CandidateId)
            .HasDatabaseName("ix_interviews_candidate_id");

        builder.HasIndex(i => i.Type)
            .HasDatabaseName("ix_interviews_type");

        builder.HasIndex(i => i.Status)
            .HasDatabaseName("ix_interviews_status");

        builder.HasIndex(i => i.ScheduledDate)
            .HasDatabaseName("ix_interviews_scheduled_date");

        builder.HasIndex(i => new { i.CandidateId, i.ScheduledDate })
            .HasDatabaseName("ix_interviews_candidate_scheduled");

        // Relationships
        builder.HasOne(i => i.Candidate)
            .WithMany(c => c.Interviews)
            .HasForeignKey(i => i.CandidateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
