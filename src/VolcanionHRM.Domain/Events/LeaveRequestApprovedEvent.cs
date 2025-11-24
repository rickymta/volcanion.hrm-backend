using VolcanionHRM.Domain.Common;

namespace VolcanionHRM.Domain.Events;

public class LeaveRequestApprovedEvent : IDomainEvent
{
    public Guid LeaveRequestId { get; }
    public Guid EmployeeId { get; }
    public DateTime FromDate { get; }
    public DateTime ToDate { get; }
    public DateTime OccurredOn { get; }

    public LeaveRequestApprovedEvent(Guid leaveRequestId, Guid employeeId, DateTime fromDate, DateTime toDate)
    {
        LeaveRequestId = leaveRequestId;
        EmployeeId = employeeId;
        FromDate = fromDate;
        ToDate = toDate;
        OccurredOn = DateTime.UtcNow;
    }
}
