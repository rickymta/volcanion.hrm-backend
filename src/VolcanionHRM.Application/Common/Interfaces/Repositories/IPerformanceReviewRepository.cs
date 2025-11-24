using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;

namespace VolcanionHRM.Application.Common.Interfaces.Repositories;

public interface IPerformanceReviewRepository : IRepository<PerformanceReview>
{
    Task<IEnumerable<PerformanceReview>> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PerformanceReview>> GetByReviewerIdAsync(Guid reviewerId, CancellationToken cancellationToken = default);
    Task<PerformanceReview?> GetByEmployeeAndPeriodAsync(Guid employeeId, int year, ReviewPeriod period, CancellationToken cancellationToken = default);
    Task<IEnumerable<PerformanceReview>> GetByStatusAsync(ReviewStatus status, CancellationToken cancellationToken = default);
    Task<IEnumerable<PerformanceReview>> GetPendingReviewsAsync(CancellationToken cancellationToken = default);
}
