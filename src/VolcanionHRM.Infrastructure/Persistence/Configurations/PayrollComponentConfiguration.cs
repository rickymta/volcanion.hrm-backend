using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class PayrollComponentConfiguration : IEntityTypeConfiguration<PayrollComponent>
{
    public void Configure(EntityTypeBuilder<PayrollComponent> builder)
    {
        builder.ToTable("payroll_components");

        builder.HasKey(pc => pc.Id);

        builder.Property(pc => pc.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(pc => pc.Code)
            .HasColumnName("code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(pc => pc.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(pc => pc.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(pc => pc.CalculationType)
            .HasColumnName("calculation_type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(pc => pc.Value)
            .HasColumnName("value")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(pc => pc.Formula)
            .HasColumnName("formula")
            .HasMaxLength(500);

        builder.Property(pc => pc.IsTaxable)
            .HasColumnName("is_taxable")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(pc => pc.IsStatutory)
            .HasColumnName("is_statutory")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(pc => pc.IsActive)
            .HasColumnName("is_active")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(pc => pc.Condition)
            .HasColumnName("condition")
            .HasMaxLength(500);

        builder.Property(pc => pc.Description)
            .HasColumnName("description")
            .HasMaxLength(500);

        builder.Property(pc => pc.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(pc => pc.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(pc => pc.Code)
            .IsUnique()
            .HasDatabaseName("ix_payroll_components_code");

        builder.HasIndex(pc => pc.Type)
            .HasDatabaseName("ix_payroll_components_type");

        builder.HasIndex(pc => pc.CalculationType)
            .HasDatabaseName("ix_payroll_components_calculation_type");

        builder.HasIndex(pc => pc.IsActive)
            .HasDatabaseName("ix_payroll_components_is_active");
    }
}
