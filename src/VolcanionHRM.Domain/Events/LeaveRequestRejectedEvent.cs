using VolcanionHRM.Domain.Common;

namespace VolcanionHRM.Domain.Events;

public class LeaveRequestRejectedEvent : IDomainEvent
{
    public Guid LeaveRequestId { get; }
    public Guid EmployeeId { get; }
    public string Reason { get; }
    public DateTime OccurredOn { get; }

    public LeaveRequestRejectedEvent(Guid leaveRequestId, Guid employeeId, string reason)
    {
        LeaveRequestId = leaveRequestId;
        EmployeeId = employeeId;
        Reason = reason;
        OccurredOn = DateTime.UtcNow;
    }
}
