using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class EmployeeHistory : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;
    
    public HistoryType Type { get; private set; }
    public DateTime EffectiveDate { get; private set; }
    public string Description { get; private set; }
    
    // For transfers
    public Guid? OldDepartmentId { get; private set; }
    public Guid? NewDepartmentId { get; private set; }
    
    // For promotions
    public string? OldPosition { get; private set; }
    public string? NewPosition { get; private set; }
    public decimal? OldSalary { get; private set; }
    public decimal? NewSalary { get; private set; }
    
    public string? Reason { get; private set; }
    public Guid? ApprovedBy { get; private set; }
    public string? DocumentPath { get; private set; }

    private EmployeeHistory() { } // EF Core

    public EmployeeHistory(
        Guid employeeId,
        HistoryType type,
        DateTime effectiveDate,
        string description)
    {
        EmployeeId = employeeId;
        Type = type;
        EffectiveDate = effectiveDate;
        Description = description;
    }

    public static EmployeeHistory CreateTransfer(
        Guid employeeId,
        Guid oldDepartmentId,
        Guid newDepartmentId,
        DateTime effectiveDate,
        string reason)
    {
        var history = new EmployeeHistory(employeeId, HistoryType.Transfer, effectiveDate, $"Transferred from department");
        history.OldDepartmentId = oldDepartmentId;
        history.NewDepartmentId = newDepartmentId;
        history.Reason = reason;
        return history;
    }

    public static EmployeeHistory CreatePromotion(
        Guid employeeId,
        string oldPosition,
        string newPosition,
        decimal oldSalary,
        decimal newSalary,
        DateTime effectiveDate)
    {
        var history = new EmployeeHistory(employeeId, HistoryType.Promotion, effectiveDate, $"Promoted to {newPosition}");
        history.OldPosition = oldPosition;
        history.NewPosition = newPosition;
        history.OldSalary = oldSalary;
        history.NewSalary = newSalary;
        return history;
    }
}
