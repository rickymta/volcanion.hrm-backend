using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");

        builder.HasKey(al => al.Id);

        builder.Property(al => al.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(al => al.UserId)
            .HasColumnName("user_id");

        builder.Property(al => al.UserName)
            .HasColumnName("user_name")
            .HasMaxLength(200);

        builder.Property(al => al.Action)
            .HasColumnName("action")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(al => al.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(al => al.EntityName)
            .HasColumnName("entity_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(al => al.EntityId)
            .HasColumnName("entity_id");

        builder.Property(al => al.OldValues)
            .HasColumnName("old_values")
            .HasColumnType("nvarchar(max)");

        builder.Property(al => al.NewValues)
            .HasColumnName("new_values")
            .HasColumnType("nvarchar(max)");

        builder.Property(al => al.IpAddress)
            .HasColumnName("ip_address")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(al => al.UserAgent)
            .HasColumnName("user_agent")
            .HasMaxLength(500);

        builder.Property(al => al.Timestamp)
            .HasColumnName("timestamp")
            .IsRequired();

        builder.Property(al => al.IsSuccessful)
            .HasColumnName("is_successful")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(al => al.ErrorMessage)
            .HasColumnName("error_message")
            .HasMaxLength(1000);

        builder.Property(al => al.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(al => al.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(al => al.UserId)
            .HasDatabaseName("ix_audit_logs_user_id");

        builder.HasIndex(al => al.Type)
            .HasDatabaseName("ix_audit_logs_type");

        builder.HasIndex(al => al.EntityName)
            .HasDatabaseName("ix_audit_logs_entity_name");

        builder.HasIndex(al => al.EntityId)
            .HasDatabaseName("ix_audit_logs_entity_id");

        builder.HasIndex(al => al.Timestamp)
            .HasDatabaseName("ix_audit_logs_timestamp");

        builder.HasIndex(al => new { al.EntityName, al.EntityId })
            .HasDatabaseName("ix_audit_logs_entity");

        builder.HasIndex(al => new { al.UserId, al.Timestamp })
            .HasDatabaseName("ix_audit_logs_user_timestamp");
    }
}
