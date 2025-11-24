using VolcanionHRM.Domain.Common;

namespace VolcanionHRM.Domain.Events;

public class ShiftAssignedEvent : IDomainEvent
{
    public Guid EmployeeId { get; }
    public Guid ShiftId { get; }
    public DateTime AssignmentDate { get; }
    public Guid AssignedBy { get; }
    public DateTime OccurredOn { get; }

    public ShiftAssignedEvent(Guid employeeId, Guid shiftId, DateTime assignmentDate, Guid assignedBy)
    {
        EmployeeId = employeeId;
        ShiftId = shiftId;
        AssignmentDate = assignmentDate;
        AssignedBy = assignedBy;
        OccurredOn = DateTime.UtcNow;
    }
}

public class OvertimeApprovedEvent : IDomainEvent
{
    public Guid OvertimeId { get; }
    public Guid EmployeeId { get; }
    public decimal Hours { get; }
    public decimal Multiplier { get; }
    public Guid ApprovedBy { get; }
    public DateTime OccurredOn { get; }

    public OvertimeApprovedEvent(Guid overtimeId, Guid employeeId, decimal hours, decimal multiplier, Guid approvedBy)
    {
        OvertimeId = overtimeId;
        EmployeeId = employeeId;
        Hours = hours;
        Multiplier = multiplier;
        ApprovedBy = approvedBy;
        OccurredOn = DateTime.UtcNow;
    }
}

public class PayrollCalculatedEvent : IDomainEvent
{
    public Guid PayrollId { get; }
    public Guid EmployeeId { get; }
    public decimal NetSalary { get; }
    public DateTime PayPeriodStart { get; }
    public DateTime PayPeriodEnd { get; }
    public DateTime OccurredOn { get; }

    public PayrollCalculatedEvent(
        Guid payrollId,
        Guid employeeId,
        decimal netSalary,
        DateTime payPeriodStart,
        DateTime payPeriodEnd)
    {
        PayrollId = payrollId;
        EmployeeId = employeeId;
        NetSalary = netSalary;
        PayPeriodStart = payPeriodStart;
        PayPeriodEnd = payPeriodEnd;
        OccurredOn = DateTime.UtcNow;
    }
}

public class InterviewScheduledEvent : IDomainEvent
{
    public Guid InterviewId { get; }
    public Guid CandidateId { get; }
    public DateTime ScheduledDate { get; }
    public Guid[] InterviewerIds { get; }
    public DateTime OccurredOn { get; }

    public InterviewScheduledEvent(
        Guid interviewId,
        Guid candidateId,
        DateTime scheduledDate,
        Guid[] interviewerIds)
    {
        InterviewId = interviewId;
        CandidateId = candidateId;
        ScheduledDate = scheduledDate;
        InterviewerIds = interviewerIds;
        OccurredOn = DateTime.UtcNow;
    }
}

public class CandidateHiredEvent : IDomainEvent
{
    public Guid CandidateId { get; }
    public Guid EmployeeId { get; }
    public string Position { get; }
    public DateTime HiredDate { get; }
    public DateTime OccurredOn { get; }

    public CandidateHiredEvent(Guid candidateId, Guid employeeId, string position, DateTime hiredDate)
    {
        CandidateId = candidateId;
        EmployeeId = employeeId;
        Position = position;
        HiredDate = hiredDate;
        OccurredOn = DateTime.UtcNow;
    }
}

public class PerformanceReviewCompletedEvent : IDomainEvent
{
    public Guid ReviewId { get; }
    public Guid EmployeeId { get; }
    public decimal OverallScore { get; }
    public int Year { get; }
    public DateTime OccurredOn { get; }

    public PerformanceReviewCompletedEvent(Guid reviewId, Guid employeeId, decimal overallScore, int year)
    {
        ReviewId = reviewId;
        EmployeeId = employeeId;
        OverallScore = overallScore;
        Year = year;
        OccurredOn = DateTime.UtcNow;
    }
}

public class ContractSignedEvent : IDomainEvent
{
    public Guid ContractId { get; }
    public Guid EmployeeId { get; }
    public DateTime SignedDate { get; }
    public DateTime OccurredOn { get; }

    public ContractSignedEvent(Guid contractId, Guid employeeId, DateTime signedDate)
    {
        ContractId = contractId;
        EmployeeId = employeeId;
        SignedDate = signedDate;
        OccurredOn = DateTime.UtcNow;
    }
}

public class EmployeeTransferredEvent : IDomainEvent
{
    public Guid EmployeeId { get; }
    public Guid OldDepartmentId { get; }
    public Guid NewDepartmentId { get; }
    public DateTime EffectiveDate { get; }
    public DateTime OccurredOn { get; }

    public EmployeeTransferredEvent(
        Guid employeeId,
        Guid oldDepartmentId,
        Guid newDepartmentId,
        DateTime effectiveDate)
    {
        EmployeeId = employeeId;
        OldDepartmentId = oldDepartmentId;
        NewDepartmentId = newDepartmentId;
        EffectiveDate = effectiveDate;
        OccurredOn = DateTime.UtcNow;
    }
}
