using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(d => d.EmployeeId)
            .HasColumnName("employee_id")
            .IsRequired();

        builder.Property(d => d.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(d => d.FilePath)
            .HasColumnName("file_path")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(d => d.FileName)
            .HasColumnName("file_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(d => d.FileSize)
            .HasColumnName("file_size")
            .IsRequired();

        builder.Property(d => d.Description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        builder.Property(d => d.ExpiryDate)
            .HasColumnName("expiry_date");

        builder.Property(d => d.UploadedBy)
            .HasColumnName("uploaded_by")
            .IsRequired();

        builder.Property(d => d.IsVerified)
            .HasColumnName("is_verified")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.VerifiedBy)
            .HasColumnName("verified_by");

        builder.Property(d => d.VerifiedAt)
            .HasColumnName("verified_at");

        builder.Property(d => d.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(d => d.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(d => d.EmployeeId)
            .HasDatabaseName("ix_documents_employee_id");

        builder.HasIndex(d => d.Type)
            .HasDatabaseName("ix_documents_type");

        builder.HasIndex(d => d.ExpiryDate)
            .HasDatabaseName("ix_documents_expiry_date");

        builder.HasIndex(d => d.IsVerified)
            .HasDatabaseName("ix_documents_is_verified");

        // Relationships
        builder.HasOne(d => d.Employee)
            .WithMany()
            .HasForeignKey(d => d.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
