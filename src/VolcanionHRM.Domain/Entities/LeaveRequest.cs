using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Domain.Events;

namespace VolcanionHRM.Domain.Entities;

/// <summary>
/// Leave request aggregate root
/// </summary>
public class LeaveRequest : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public DateTime FromDate { get; private set; }
    public DateTime ToDate { get; private set; }
    public LeaveType LeaveType { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public LeaveStatus Status { get; private set; }
    public Guid? ApprovedBy { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public string? RejectionReason { get; private set; }
    public int TotalDays { get; private set; }
    
    // Navigation
    public Employee Employee { get; private set; } = null!;
    public User? Approver { get; private set; }

    private LeaveRequest() { } // For EF Core

    public LeaveRequest(
        Guid employeeId,
        DateTime fromDate,
        DateTime toDate,
        LeaveType leaveType,
        string reason)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        FromDate = fromDate;
        ToDate = toDate;
        LeaveType = leaveType;
        Reason = reason;
        Status = LeaveStatus.Pending;
        TotalDays = CalculateDays(fromDate, toDate);
        CreatedAt = DateTime.UtcNow;
    }

    public void Approve(Guid approvedBy)
    {
        if (Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be approved");

        Status = LeaveStatus.Approved;
        ApprovedBy = approvedBy;
        ApprovedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new LeaveRequestApprovedEvent(Id, EmployeeId, FromDate, ToDate));
    }

    public void Reject(Guid rejectedBy, string rejectionReason)
    {
        if (Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be rejected");

        Status = LeaveStatus.Rejected;
        ApprovedBy = rejectedBy;
        ApprovedAt = DateTime.UtcNow;
        RejectionReason = rejectionReason;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new LeaveRequestRejectedEvent(Id, EmployeeId, rejectionReason));
    }

    public void Cancel()
    {
        if (Status == LeaveStatus.Rejected)
            throw new InvalidOperationException("Cannot cancel a rejected leave request");

        Status = LeaveStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    private static int CalculateDays(DateTime from, DateTime to)
    {
        return (to.Date - from.Date).Days + 1;
    }
}
