using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(a => a.Source)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(a => a.Notes)
            .HasMaxLength(500);

        builder.HasIndex(a => new { a.EmployeeId, a.CheckInAt });

        builder.Ignore(a => a.DomainEvents);
    }
}
