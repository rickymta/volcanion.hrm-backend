using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.HasKey(lr => lr.Id);

        builder.Property(lr => lr.Reason)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(lr => lr.LeaveType)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(lr => lr.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(lr => lr.RejectionReason)
            .HasMaxLength(500);

        builder.HasOne(lr => lr.Approver)
            .WithMany()
            .HasForeignKey(lr => lr.ApprovedBy)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(lr => new { lr.EmployeeId, lr.Status });

        builder.Ignore(lr => lr.DomainEvents);
    }
}
