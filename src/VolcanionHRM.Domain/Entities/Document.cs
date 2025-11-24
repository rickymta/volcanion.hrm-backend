using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class Document : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;
    
    public DocumentType Type { get; private set; }
    public string Title { get; private set; }
    public string FilePath { get; private set; }
    public string FileName { get; private set; }
    public long FileSize { get; private set; }
    public string? Description { get; private set; }
    public DateTime? ExpiryDate { get; private set; }
    public Guid UploadedBy { get; private set; }
    public bool IsVerified { get; private set; }
    public Guid? VerifiedBy { get; private set; }
    public DateTime? VerifiedAt { get; private set; }

    private Document() { } // EF Core

    public Document(
        Guid employeeId,
        DocumentType type,
        string title,
        string filePath,
        string fileName,
        long fileSize,
        Guid uploadedBy)
    {
        EmployeeId = employeeId;
        Type = type;
        Title = title;
        FilePath = filePath;
        FileName = fileName;
        FileSize = fileSize;
        UploadedBy = uploadedBy;
        IsVerified = false;
    }

    public void Verify(Guid verifiedBy)
    {
        IsVerified = true;
        VerifiedBy = verifiedBy;
        VerifiedAt = DateTime.UtcNow;
    }

    public void SetExpiry(DateTime expiryDate)
    {
        ExpiryDate = expiryDate;
    }

    public bool IsExpired()
    {
        return ExpiryDate.HasValue && ExpiryDate.Value < DateTime.UtcNow;
    }
}
