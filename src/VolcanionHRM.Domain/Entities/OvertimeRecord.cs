using VolcanionHRM.Domain.Common;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Domain.Entities;

public class OvertimeRecord : BaseEntity
{
    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;
    
    public DateTime Date { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public decimal Hours { get; private set; }
    public OvertimeType Type { get; private set; }
    public decimal Multiplier { get; private set; } // 1.5x, 2x, 3x
    public string? Reason { get; private set; }
    public OvertimeStatus Status { get; private set; }
    public Guid? ApprovedBy { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public string? RejectionReason { get; private set; }

    private OvertimeRecord() { } // EF Core

    public OvertimeRecord(
        Guid employeeId,
        DateTime date,
        TimeSpan startTime,
        TimeSpan endTime,
        OvertimeType type)
    {
        EmployeeId = employeeId;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        Type = type;
        Hours = CalculateHours(startTime, endTime);
        Multiplier = GetMultiplier(type);
        Status = OvertimeStatus.Pending;
    }

    private decimal CalculateHours(TimeSpan start, TimeSpan end)
    {
        var duration = end - start;
        return (decimal)duration.TotalHours;
    }

    private decimal GetMultiplier(OvertimeType type)
    {
        return type switch
        {
            OvertimeType.Weekday => 1.5m,
            OvertimeType.Weekend => 2.0m,
            OvertimeType.Holiday => 3.0m,
            OvertimeType.Night => 1.3m,
            _ => 1.0m
        };
    }

    public void Approve(Guid approvedBy)
    {
        Status = OvertimeStatus.Approved;
        ApprovedBy = approvedBy;
        ApprovedAt = DateTime.UtcNow;
    }

    public void Reject(Guid rejectedBy, string reason)
    {
        Status = OvertimeStatus.Rejected;
        ApprovedBy = rejectedBy;
        ApprovedAt = DateTime.UtcNow;
        RejectionReason = reason;
    }
}
