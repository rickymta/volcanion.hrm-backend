using VolcanionHRM.Domain.Common;

namespace VolcanionHRM.Domain.Entities;

/// <summary>
/// Department aggregate root
/// </summary>
public class Department : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    
    // Navigation properties
    public ICollection<Employee> Employees { get; private set; } = new List<Employee>();

    private Department() { } // For EF Core

    public Department(string name, string code, string? description = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Code = code;
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
