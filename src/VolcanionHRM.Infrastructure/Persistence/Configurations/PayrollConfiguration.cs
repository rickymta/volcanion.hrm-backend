using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class PayrollConfiguration : IEntityTypeConfiguration<Payroll>
{
    public void Configure(EntityTypeBuilder<Payroll> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.BasicSalary)
            .HasPrecision(18, 2);

        builder.Property(p => p.Allowances)
            .HasPrecision(18, 2);

        builder.Property(p => p.Deductions)
            .HasPrecision(18, 2);

        builder.Property(p => p.GrossSalary)
            .HasPrecision(18, 2);

        builder.Property(p => p.NetSalary)
            .HasPrecision(18, 2);

        builder.Property(p => p.PaymentReference)
            .HasMaxLength(100);

        builder.HasIndex(p => new { p.EmployeeId, p.Month, p.Year })
            .IsUnique();

        builder.Ignore(p => p.DomainEvents);
    }
}
