using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.ToTable("contracts");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(c => c.EmployeeId)
            .HasColumnName("employee_id")
            .IsRequired();

        builder.Property(c => c.ContractNumber)
            .HasColumnName("contract_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.StartDate)
            .HasColumnName("start_date")
            .IsRequired();

        builder.Property(c => c.EndDate)
            .HasColumnName("end_date");

        builder.Property(c => c.BaseSalary)
            .HasColumnName("base_salary")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(c => c.SignedDate)
            .HasColumnName("signed_date");

        builder.Property(c => c.Terms)
            .HasColumnName("terms")
            .HasMaxLength(2000);

        builder.Property(c => c.FilePath)
            .HasColumnName("file_path")
            .HasMaxLength(500);

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(c => c.EmployeeId)
            .HasDatabaseName("ix_contracts_employee_id");

        builder.HasIndex(c => c.ContractNumber)
            .IsUnique()
            .HasDatabaseName("ix_contracts_contract_number");

        builder.HasIndex(c => c.Type)
            .HasDatabaseName("ix_contracts_type");

        builder.HasIndex(c => c.Status)
            .HasDatabaseName("ix_contracts_status");

        builder.HasIndex(c => new { c.StartDate, c.EndDate })
            .HasDatabaseName("ix_contracts_date_range");

        // Relationships
        builder.HasOne(c => c.Employee)
            .WithMany()
            .HasForeignKey(c => c.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
